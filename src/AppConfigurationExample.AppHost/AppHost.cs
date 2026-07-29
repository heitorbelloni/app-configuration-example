using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

const string AzureTenantId = "";
const string AzureClientId = "";
const string AzureClientSecret = "";
const string AzureAppConfigurationEndpoint = "";

foreach (var environment in new[] { "DEV", "TST", "PROD" })
{
    for (var index = 1; index <= 3; index++)
    {
        var api = builder.AddProject<Projects.AppConfigurationExample_Api>($"{environment}-api-{index}")
            .WithEnvironment("ASPNETCORE_APPLICATIONNAME", (string)$"App{index}")
            .WithEnvironment("ASPNETCORE_ENVIRONMENT", environment)
            .WithEnvironment("AZURE_TENANT_ID", AzureTenantId)
            .WithEnvironment("AZURE_CLIENT_ID", AzureClientId)
            .WithEnvironment("AZURE_CLIENT_SECRET", AzureClientSecret)
            .WithEnvironment("AZURE_APP_CONFIGURATION_ENDPOINT", AzureAppConfigurationEndpoint)
            .WithHttpsEndpoint()
            .WithExternalHttpEndpoints();

        builder.AddViteApp($"{environment}-spa-{index}", "../AppConfigurationExample.Spa")
            .WithNpm(install: false)
            .WithEnvironment("API_ENDPOINT", api.GetEndpoint("https"))
            .WithReference(api)
            .WaitFor(api);
    }
}

builder.Build().Run();
