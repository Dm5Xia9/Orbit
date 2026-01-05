
using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var localTmpDir = $"/Users/d5/Orbit/examples/TwoMicroservices/AppHost1/{Guid.NewGuid()}";

var host = builder.AddProject<Host_Api>("host")
    .WithHttpHealthCheck("/healthz", 200)
    .WithEnvironment("LOCAL_BUFFER_DIRECTORY", localTmpDir);

var one = builder.AddProject<One_Api>("one")
    .WithHttpHealthCheck("/healthz", 200)
    .WithEnvironment("LOCAL_BUFFER_DIRECTORY", localTmpDir)
    .WaitFor(host);

builder.Build().Run();