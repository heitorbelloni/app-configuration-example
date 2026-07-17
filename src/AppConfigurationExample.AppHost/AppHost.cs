using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.AppConfigurationExample_Api>("api")
    .WithExternalHttpEndpoints();

var spa = builder.AddViteApp("spa", "../AppConfigurationExample.Spa")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
