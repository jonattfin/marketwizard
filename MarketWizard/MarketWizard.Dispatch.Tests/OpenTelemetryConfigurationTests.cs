using MarketWizard.Server.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Xunit;

namespace MarketWizard.Dispatch.Tests;

public class OpenTelemetryConfigurationTests
{
    [Fact]
    public void Service_defaults_build_without_seq_connection()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] = "http://localhost:4317";
        builder.AddServiceDefaults();
        builder.AddSeqEndpointIfConfigured();

        using var host = builder.Build();

        AssertOpenTelemetryProvidersRegistered(host.Services);
    }

    [Fact]
    public void Service_defaults_build_with_seq_and_dashboard_exporters()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] = "http://localhost:4317";
        builder.Configuration["ConnectionStrings:seq"] = "http://localhost:5341";
        builder.AddServiceDefaults();
        builder.AddSeqEndpointIfConfigured();

        using var host = builder.Build();

        AssertOpenTelemetryProvidersRegistered(host.Services);
    }

    private static void AssertOpenTelemetryProvidersRegistered(IServiceProvider services)
    {
        Assert.Contains(services.GetServices<ILoggerProvider>(), provider => provider is OpenTelemetryLoggerProvider);
        Assert.NotNull(services.GetRequiredService<MeterProvider>());
        Assert.NotNull(services.GetRequiredService<TracerProvider>());
    }
}