using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace WebApiFramework.Observability;

public static class ObservabilityExtensions
{
    public static IServiceCollection AddFrameworkObservability(this IServiceCollection services)
    {
        services.AddHealthChecks();
        return services;
    }

    public static WebApplication UseFrameworkObservability(
        this WebApplication app,
        string healthCheckPath = "/health")
    {
        app.UseMiddleware<RequestLoggingMiddleware>();
        app.MapHealthChecks(healthCheckPath);
        return app;
    }
}