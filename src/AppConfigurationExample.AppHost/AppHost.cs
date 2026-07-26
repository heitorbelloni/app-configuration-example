using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

const string AzureTenantId = "";
const string AzureClientId = "";
const string AzureClientSecret = "";
const string AzureAppConfigurationEndpoint = "";

// DEV
// APP_1
var dev_api_1 = builder.AddProject<Projects.AppConfigurationExample_Api>("dev-api-1")
    .WithEnvironment("ASPNETCORE_APPLICATIONNAME", "App1")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "DEV")
    .WithEnvironment("AZURE_TENANT_ID", AzureTenantId)
    .WithEnvironment("AZURE_CLIENT_ID", AzureClientId)
    .WithEnvironment("AZURE_CLIENT_SECRET", AzureClientSecret)
    .WithEnvironment("AZURE_APP_CONFIGURATION_ENDPOINT", AzureAppConfigurationEndpoint)
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("dev-spa-1", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", dev_api_1.GetEndpoint("https"))
    .WithReference(dev_api_1)
    .WaitFor(dev_api_1);

// APP_2
var dev_api_2 = builder.AddProject<Projects.AppConfigurationExample_Api>("dev-api-2")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "DEV")
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("dev-spa-2", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", dev_api_2.GetEndpoint("https"))
    .WithReference(dev_api_2)
    .WaitFor(dev_api_2);

// APP_3
var dev_api_3 = builder.AddProject<Projects.AppConfigurationExample_Api>("dev-api-3")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "DEV")
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("dev-spa-3", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", dev_api_3.GetEndpoint("https"))
    .WithReference(dev_api_3)
    .WaitFor(dev_api_3);


// TST
// APP_1
var tst_api_1 = builder.AddProject<Projects.AppConfigurationExample_Api>("tst-api-1")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "TST")
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("tst-spa-1", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", tst_api_1.GetEndpoint("https"))
    .WithReference(tst_api_1)
    .WaitFor(tst_api_1);

// APP_2
var tst_api_2 = builder.AddProject<Projects.AppConfigurationExample_Api>("tst-api-2")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "TST")
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("tst-spa-2", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", tst_api_2.GetEndpoint("https"))
    .WithReference(tst_api_2)
    .WaitFor(tst_api_2);

// APP_3
var tst_api_3 = builder.AddProject<Projects.AppConfigurationExample_Api>("tst-api-3")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "TST")
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("tst-spa-3", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", tst_api_3.GetEndpoint("https"))
    .WithReference(tst_api_3)
    .WaitFor(tst_api_3);


// PRDO
// APP_1
var prod_api_1 = builder.AddProject<Projects.AppConfigurationExample_Api>("prod-api-1")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "PROD")
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("prod-spa-1", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", prod_api_1.GetEndpoint("https"))
    .WithReference(prod_api_1)
    .WaitFor(prod_api_1);

// APP_2
var prod_api_2 = builder.AddProject<Projects.AppConfigurationExample_Api>("prod-api-2")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "PROD")
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("prod-spa-2", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", prod_api_2.GetEndpoint("https"))
    .WithReference(prod_api_2)
    .WaitFor(prod_api_2);

// APP_3
var prod_api_3 = builder.AddProject<Projects.AppConfigurationExample_Api>("prod-api-3")
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "PROD")
    .WithHttpsEndpoint()
    .WithExternalHttpEndpoints();

builder.AddViteApp("prod-spa-3", "../AppConfigurationExample.Spa")
    .WithNpm(install: false)
    .WithEnvironment("API_ENDPOINT", prod_api_3.GetEndpoint("https"))
    .WithReference(prod_api_3)
    .WaitFor(prod_api_3);


builder.Build().Run();
