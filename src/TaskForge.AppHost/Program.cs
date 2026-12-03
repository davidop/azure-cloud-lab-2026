var builder = DistributedApplication.CreateBuilder(args);
var protocols = builder.AddDotnetProject("taskforge-protocols", "../TaskForge.Protocols/TaskForge.Protocols.csproj",
        options => options.LaunchProfileName = "http")
    .WithHttpHealthCheck("/health");
builder.AddDotnetProject("taskforge-api", "../TaskForge.Api/TaskForge.Api.csproj",
        options => options.LaunchProfileName = "http")
    .WithReference(protocols).WaitFor(protocols)
    .WithEnvironment("TASKFORGE_PROTOCOLS_URL", protocols.GetEndpoint("http"));
builder.Build().Run();
