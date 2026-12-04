var builder = DistributedApplication.CreateBuilder(args);
var root = Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "../.."));
var protocols = builder.AddDotnetProject("taskforge-protocols", "../TaskForge.Protocols/TaskForge.Protocols.csproj",
        options => options.LaunchProfileName = "http")
    .WithHttpHealthCheck("/health");
var api = builder.AddDotnetProject("taskforge-api", "../TaskForge.Api/TaskForge.Api.csproj",
        options => options.LaunchProfileName = "http")
    .WithReference(protocols).WaitFor(protocols)
    .WithEnvironment("TASKFORGE_PROTOCOLS_URL", protocols.GetEndpoint("http"))
    .WithEnvironment("TASKFORGE_MODE", builder.Configuration["ACL_ENABLE_LIVE"] == "true" ? "live" : "offline")
    .WithHttpHealthCheck("/health");

// Only local development resources. Install dependencies before launching; no automatic inference.
var gsd = builder.AddExecutable("taskforge-gsd", "node", root, "scripts/start-demo-resource.mjs", "gsd")
    .WithHttpEndpoint(port: 5174, targetPort: 5174, isProxied: false).WithHttpHealthCheck("/");
var spec = builder.AddExecutable("taskforge-speckit", "node", root, "scripts/start-demo-resource.mjs", "speckit")
    .WithHttpEndpoint(port: 5175, targetPort: 5175, isProxied: false).WithHttpHealthCheck("/");
var slides = builder.AddExecutable("presentation-slidev", "node", root, "scripts/start-demo-resource.mjs", "slides")
    .WithHttpEndpoint(port: 3030, targetPort: 3030, isProxied: false).WithHttpHealthCheck("/");
builder.AddExternalService("omniroute", "http://localhost:20128");
builder.AddExternalService("ollama", "http://localhost:11434").WithHttpHealthCheck("/api/tags");
builder.AddExecutable("acceptance-tests", "node", root, "scripts/compare-sdd.mjs")
    .WithExplicitStart().WaitFor(gsd).WaitFor(spec);
builder.AddExecutable("demo-control-center", "node", root, "scripts/command-center.mjs")
    .WithHttpEndpoint(port: 5090, targetPort: 5090, isProxied: false)
    .WithEnvironment("TASKFORGE_API_URL", api.GetEndpoint("http"))
    .WithEnvironment("TASKFORGE_PROTOCOLS_URL", protocols.GetEndpoint("http"))
    .WithHttpHealthCheck("/health");
builder.Build().Run();
