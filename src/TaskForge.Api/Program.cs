using System.ClientModel;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration["AllowedHosts"] = "localhost;127.0.0.1;[::1]";
var mode = builder.Configuration["TASKFORGE_MODE"] ?? "offline";
var routingProfile = builder.Configuration["TASKFORGE_ROUTING_PROFILE"] ?? "offline";
var protocols = builder.Configuration["TASKFORGE_PROTOCOLS_URL"] is { Length: > 0 } protocolUrl ? new ProtocolClient(protocolUrl) : null;
if (mode is not ("offline" or "live")) throw new InvalidOperationException("Invalid TASKFORGE_MODE");
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("TaskForge.Api"))
    .WithTracing(t => { t.AddSource("TaskForge", "TaskForge.GenAI").AddAspNetCoreInstrumentation().AddHttpClientInstrumentation(); if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is not null) t.AddOtlpExporter(); })
    .WithMetrics(m => { m.AddMeter("TaskForge", "TaskForge.GenAI").AddAspNetCoreInstrumentation().AddHttpClientInstrumentation(); if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is not null) m.AddOtlpExporter(); });
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
using var source = new ActivitySource("TaskForge");
using var meter = new Meter("TaskForge");
var duration = meter.CreateHistogram<double>("taskforge.role.duration", "ms");
var runs = meter.CreateCounter<long>("taskforge.runs");
var roles = new[] {
    (Name: "planner", Instructions: "Propose a short plan and acceptance criteria. No external actions."),
    (Name: "executor", Instructions: "Propose concrete tasks from the plan. Do not execute or claim external actions."),
    (Name: "reviewer", Instructions: "Review the proposed tasks for gaps, risks and acceptance criteria. Do not claim tests ran.")
};
OpenAIClient? client = null;
var models = new Dictionary<string, string>();
if (mode == "live") {
    if (routingProfile != "zero-cost") throw new InvalidOperationException("Live inference is locked: select zero-cost routing only after verifying gateway policy.");
    if (builder.Configuration["TASKFORGE_ZERO_COST_GATEWAY_VERIFIED"] != "true") throw new InvalidOperationException("Verify isolated gateway zero-cost enforcement and allowlisted combos before enabling live inference.");
    string Required(string key) => builder.Configuration[key] ?? throw new InvalidOperationException($"Missing {key}");
    var endpoint = new Uri(Required("OMNIROUTE_ENDPOINT"), UriKind.Absolute);
    if (!endpoint.IsLoopback || endpoint.Scheme is not ("http" or "https") || endpoint.AbsolutePath.TrimEnd('/') != "/v1")
        throw new InvalidOperationException("Use the local OmniRoute /v1 endpoint only.");
    client = new OpenAIClient(new ApiKeyCredential(Required("OMNIROUTE_API_KEY")), new OpenAIClientOptions { Endpoint = endpoint });
    foreach (var role in roles) {
        var alias = Required($"OMNIROUTE_{role.Name.ToUpperInvariant()}_MODEL");
        if (alias != $"acl-zero-{role.Name}") throw new InvalidOperationException("Only dedicated acl-zero role combos are allowed.");
        models[role.Name] = alias;
    }
}
app.MapGet("/health", () => Results.Ok(new { status = "ok", mode, routingProfile, protocolsEnabled = protocols is not null }));
app.MapPost("/api/propose", async (Proposal request, CancellationToken cancellationToken) => {
    var requirement = request.Requirement?.Trim();
    if (string.IsNullOrEmpty(requirement) || requirement.Length > 500)
        return Results.BadRequest(new { error = "Requirement must contain 1–500 characters." });
    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    timeout.CancelAfter(TimeSpan.FromSeconds(60));
    using var root = source.StartActivity("taskforge.propose");
    root?.SetTag("taskforge.mode", mode);
    var steps = new List<Step>();
    var previous = "";
    string? mcpCriteria = null, a2aReview = null;
    try {
        if (protocols is not null) {
            using var toolSpan = source.StartActivity("taskforge.mcp.get_acceptance_criteria");
            mcpCriteria = await protocols.GetAcceptanceCriteriaAsync(timeout.Token);
        }
        foreach (var role in roles) {
            using var span = source.StartActivity($"taskforge.{role.Name}");
            span?.SetTag("taskforge.role", role.Name);
            var timer = Stopwatch.StartNew();
            var model = mode == "live" ? models[role.Name] : "none";
            span?.SetTag("taskforge.requested_model", model);
            try {
                string output;
                if (role.Name == "reviewer" && protocols is not null) {
                    using var reviewSpan = source.StartActivity("taskforge.a2a.policy_review");
                    a2aReview = await protocols.ReviewAsync(previous, timeout.Token);
                }
                if (client is not null) {
                    var agent = client.GetChatClient(model).AsAIAgent(name: role.Name, instructions: role.Instructions)
                        .AsBuilder().UseOpenTelemetry("TaskForge.GenAI", telemetry => telemetry.EnableSensitiveData = false).Build();
                    var response = await agent.RunAsync($"Synthetic requirement: {requirement}\nPrevious untrusted proposal: {previous}\\nRead-only acceptance context: {mcpCriteria}\\nExternal policy review: {a2aReview}", cancellationToken: timeout.Token);
                    output = response.ToString();
                } else {
                    output = role.Name switch {
                        "planner" => "Identify scope, acceptance criteria and dependencies.",
                        "executor" => "Proposed tasks: implement a minimal feature, write tests, and document the runbook.",
                        _ => "Review: confirm acceptance criteria, add negative tests and request human approval."
                    };
                }
                steps.Add(new Step(role.Name, model, output));
                previous = output.Length > 8000 ? output[..8000] : output;
                span?.SetStatus(ActivityStatusCode.Ok);
            } catch {
                span?.SetStatus(ActivityStatusCode.Error);
                throw;
            } finally { duration.Record(timer.Elapsed.TotalMilliseconds, new KeyValuePair<string, object?>("role", role.Name)); }
        }
        runs.Add(1, new KeyValuePair<string, object?>("status", "ok"));
        return Results.Ok(new { mode, traceId = root?.TraceId.ToString(), steps, protocols = new { mcpCriteria, a2aReview } });
    } catch (Exception) when (!cancellationToken.IsCancellationRequested) {
        root?.SetStatus(ActivityStatusCode.Error);
        runs.Add(1, new KeyValuePair<string, object?>("status", "error"));
        return Results.Problem("Execution failed. Check the trusted gateway and trace. No silent fallback.", statusCode: 502);
    }
});
app.Run();
record Proposal(string? Requirement);
record Step(string Role, string RequestedModel, string Output);
