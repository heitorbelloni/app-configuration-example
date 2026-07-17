using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.AppConfigurationExample_Api>("api")
    .WithExternalHttpEndpoints();

builder.Build().Run();
