using System.ComponentModel;
using A2A;
using A2A.AspNetCore;
using ModelContextProtocol.AspNetCore;
using ModelContextProtocol.Server;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration["AllowedHosts"] = "localhost;127.0.0.1;[::1]";
builder.Services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly();
builder.Services.AddA2AAgent<PolicyReviewer>(PolicyReviewer.GetAgentCard("http://localhost:5081/a2a"));
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService("TaskForge.Protocols"))
    .WithTracing(t => { t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation(); if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is not null) t.AddOtlpExporter(); })
    .WithMetrics(m => { m.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation(); if (builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] is not null) m.AddOtlpExporter(); });
var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapMcp("/mcp");
app.MapA2A("/a2a");
app.MapWellKnownAgentCard(app.Services.GetRequiredService<AgentCard>());
app.Run();

[McpServerToolType]
public static class SpecificationTools
{
    [McpServerTool(Name = "get_acceptance_criteria"), Description("Returns immutable synthetic acceptance criteria. No external writes or access to personal data.")]
    public static string Criteria() => "AI-02: ordered planner/executor/reviewer; AI-05: observe trace and outcomes; AI-09: test acceptance criteria and request human approval before external writes.";
}

public sealed class PolicyReviewer : IAgentHandler
{
    public async Task ExecuteAsync(RequestContext context, AgentEventQueue eventQueue, CancellationToken cancellationToken)
    {
        var responder = new MessageResponder(eventQueue, context.ContextId);
        var text = context.UserText ?? "";
        var verdict = string.IsNullOrWhiteSpace(text) || text.Length > 8000
            ? "A2A policy review: invalid or oversized proposal."
            : "A2A policy review: require acceptance tests, explicit human approval for writes, and trace evidence. This deterministic policy is not proof of test execution.";
        await responder.ReplyAsync(verdict, cancellationToken: cancellationToken);
    }
    public static AgentCard GetAgentCard(string url) => new()
    {
        Name = "TaskForge Policy Reviewer",
        Description = "Deterministic, read-only policy review of synthetic proposals",
        Version = "0.1.0",
        SupportedInterfaces = [new AgentInterface { Url = url, ProtocolBinding = "JSONRPC", ProtocolVersion = "1.0" }],
        DefaultInputModes = ["text/plain"],
        DefaultOutputModes = ["text/plain"],
        Capabilities = new AgentCapabilities { Streaming = false },
        Skills = [new AgentSkill { Id = "policy-review", Name = "Policy review", Description = "Read-only policy review", Tags = ["review", "policy"] }]
    };
}
