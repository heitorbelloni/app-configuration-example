using Azure.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Channels;

var builder = WebApplication.CreateBuilder(args);

var appConfigEndpoint = Environment.GetEnvironmentVariable("AZURE_APP_CONFIGURATION_ENDPOINT") ?? string.Empty;

var configuration = builder.Configuration;
var services = builder.Services;
var environment = builder.Environment;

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
});

services.AddAzureAppConfiguration();
services.AddOptions();
services.Configure<AladdinSettings>(builder.Configuration.GetSection("Aladdin"));
services.Configure<SomeSectionSettings>(builder.Configuration.GetSection("SomeSection"));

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
    return new ConnectionStringsDto(appDb);
});

api.MapGet("/options", (IOptions<AladdinSettings> aladdinOptions, IOptions<SomeSectionSettings> someSectionOptions) =>
{
    var aladdinSettings = aladdinOptions.Value;
    var someSectionsettings = someSectionOptions.Value;
    return new SettingsDto(aladdinSettings, someSectionsettings);
});

api.MapGet("/options-snapshot", (IOptionsSnapshot<AladdinSettings> aladdinOptions, IOptionsSnapshot<SomeSectionSettings> someSectionOptions) =>
{
    var aladdinSettings = aladdinOptions.Value;
    var someSectionsettings = someSectionOptions.Value;
    return new SettingsDto(aladdinSettings, someSectionsettings);
});

api.MapGet("/options-monitor", (HttpContext httpContext, IOptionsMonitor<AladdinSettings> aladdinOptions, IOptionsMonitor<SomeSectionSettings> someSectionOptions) =>
{
    var channel = Channel.CreateUnbounded<SettingsDto>();

    aladdinOptions.OnChange((_, _) => channel.Writer.TryWrite(new SettingsDto(aladdinOptions.CurrentValue, someSectionOptions.CurrentValue)));
    someSectionOptions.OnChange((_, _) => channel.Writer.TryWrite(new SettingsDto(aladdinOptions.CurrentValue, someSectionOptions.CurrentValue)));

    channel.Writer.TryWrite(new SettingsDto(aladdinOptions.CurrentValue, someSectionOptions.CurrentValue));

    httpContext.Response.Headers.ContentType = "text/event-stream";
    httpContext.Response.Headers.CacheControl = "no-cache";
    httpContext.Response.Headers["X-Accel-Buffering"] = "no";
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

public record ConnectionStringsDto(string AppDb);

public record SettingsDto(AladdinSettings Aladdin, SomeSectionSettings SomeSection);
