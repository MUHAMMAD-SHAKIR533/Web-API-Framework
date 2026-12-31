using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace WebApiFramework.Observability;

public static class ObservabilityExtensions
{
    public static IServiceCollection AddFrameworkObservability(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("OK"));

        return services;
    }

    public static WebApplication UseFrameworkObservability(this WebApplication app)
    {
        app.UseMiddleware<RequestLoggingMiddleware>();

        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";
                var payload = new
                {
                    success = report.Status == HealthStatus.Healthy,
                    data = new { status = report.Status.ToString() },
                    correlationId = context.TraceIdentifier
                };
                await context.Response.WriteAsJsonAsync(payload);
            }
        });

        return app;
    }
}