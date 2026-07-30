using Azure.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

var appConfigEndpoint = Environment.GetEnvironmentVariable("AZURE_APP_CONFIGURATION_ENDPOINT") ?? string.Empty;

var configuration = builder.Configuration;
var services = builder.Services;
var environment = builder.Environment;

IConfigurationRefresher? refresher = null;

configuration.AddAzureAppConfiguration(options =>
{
    var credentials = new DefaultAzureCredential();
    options
        .Connect(new Uri(appConfigEndpoint), credentials)
        .Select($"{environment.ApplicationName}:*", environment.EnvironmentName)
        .TrimKeyPrefix($"{environment.ApplicationName}:")
        .ConfigureKeyVault(kv =>
        {
            kv.SetCredential(credentials);
        })
        .ConfigureRefresh(refresh =>
        {
            refresh
                .Register("Sentinel", refreshAll: true)
                .SetRefreshInterval(TimeSpan.FromSeconds(30));
        });

    refresher = options.GetRefresher();
});

builder.Services.AddSingleton(refresher!);

services.AddAzureAppConfiguration();

services.AddOptions();
services.Configure<AladdinSettings>(builder.Configuration.GetSection("Aladdin"));
services.Configure<SomeSectionSettings>(builder.Configuration.GetSection("SomeSection"));

services.AddHostedService<Refresher>();

var app = builder.Build();

app.UseAzureAppConfiguration();

var api = app.MapGroup("/api");

api.MapGet("/environment", () =>
{
    var applicationName = Environment.GetEnvironmentVariable("ASPNETCORE_APPLICATIONNAME") ?? string.Empty;
    var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? string.Empty;
    return new EnvironmentDto(applicationName, environmentName);
});

api.MapGet("/connection-strings", (IConfiguration config) =>
{
    var appDb = config.GetConnectionString("AppDb") ?? string.Empty;
    var dataLake = config.GetConnectionString("DataLake") ?? string.Empty;
    return new ConnectionStringsDto(appDb, dataLake);
});

api.MapGet("/options", (IOptions<AladdinSettings> aladdinOptions, IOptions<SomeSectionSettings> someSectionOptions) =>
{
    var aladdinSettings = aladdinOptions.Value;
    var someSectionSettings = someSectionOptions.Value;
    return new SettingsDto(aladdinSettings, someSectionSettings);
});

api.MapGet("/options-snapshot", (IOptionsSnapshot<AladdinSettings> aladdinOptions, IOptionsSnapshot<SomeSectionSettings> someSectionOptions) =>
{
    var aladdinSettings = aladdinOptions.Value;
    var someSectionSettings = someSectionOptions.Value;
    return new SettingsDto(aladdinSettings, someSectionSettings);
});

api.MapGet("/options-monitor", async (IOptionsMonitor<AladdinSettings> aladdinOptions, IOptionsMonitor<SomeSectionSettings> someSectionOptions) =>
{
    var channel = Channel.CreateUnbounded<SettingsDto>();

    await channel.Writer.WriteAsync(new SettingsDto(aladdinOptions.CurrentValue, someSectionOptions.CurrentValue));

    aladdinOptions.OnChange(async (updatedAladdinSettings) =>
    {
        await channel.Writer.WriteAsync(new SettingsDto(updatedAladdinSettings, someSectionOptions.CurrentValue));
    });
    someSectionOptions.OnChange(async (updatedSomeSectionSettings) =>
    {
        await channel.Writer.WriteAsync(new SettingsDto(aladdinOptions.CurrentValue, updatedSomeSectionSettings));
    });

    return Results.ServerSentEvents(channel.Reader.ReadAllAsync(), eventType: "settings-changed");
});

app.Run();

public class AladdinSettings
{
    public string Host { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

public class SomeSectionSettings
{
    public string SomeValue { get; set; } = string.Empty;
    public string OtherValue { get; set; } = string.Empty;
    public string YetAnotherValue { get; set; } = string.Empty;
}

public record EnvironmentDto(string ApplicationName, string EnvironmentName);

public record ConnectionStringsDto(string AppDb, string DataLake);

public record SettingsDto(AladdinSettings Aladdin, SomeSectionSettings SomeSection);

public class Refresher : BackgroundService
{
    private readonly IConfigurationRefresher _refresher;

    public Refresher(IConfigurationRefresher refresher)
    {
        _refresher = refresher;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(45));
        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            await _refresher.TryRefreshAsync(stoppingToken);
        }
    }
}
