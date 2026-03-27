var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.vsdemo1_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.vsdemo1_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
