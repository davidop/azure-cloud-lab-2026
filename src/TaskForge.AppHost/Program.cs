var builder = DistributedApplication.CreateBuilder(args);
builder.AddProject<Projects.TaskForge_Api>("taskforge-api", "http");
builder.Build().Run();
