var builder = DistributedApplication.CreateBuilder(args);
var protocols = builder.AddProject<Projects.TaskForge_Protocols>("taskforge-protocols", "http").WithHttpHealthCheck("/health");
builder.AddProject<Projects.TaskForge_Api>("taskforge-api", "http")
    .WithReference(protocols).WaitFor(protocols)
    .WithEnvironment("TASKFORGE_PROTOCOLS_URL", protocols.GetEndpoint("http"));
builder.Build().Run();
