using System;
using System.Globalization;
using System.Threading.RateLimiting;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebApiFramework.Configuration;
using WebApiFramework.Filters;
using WebApiFramework.Authentication;

namespace WebApiFramework.Extensions;

public static class FrameworkExtensions
{
    public static IServiceCollection AddFramework(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<FrameworkOptions>(
            configuration.GetSection("Framework"));

        services.Configure<ApiKeyAuthenticationOptions>(
            configuration.GetSection("Authentication"));

        services.Configure<RateLimitOptions>(
            configuration.GetSection("RateLimiting"));

        services.AddAuthentication("ApiKey")
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
                "ApiKey", options => { });

        services.AddAuthorization();

        var rateLimit = configuration
            .GetSection("RateLimiting")
            .Get<RateLimitOptions>() ?? new RateLimitOptions();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            options.OnRejected = (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(
                    MetadataName.RetryAfter,
                    out var retryAfter))
                {
                    context.HttpContext.Response.Headers["Retry-After"] =
                        Math.Ceiling(retryAfter.TotalSeconds)
                            .ToString(CultureInfo.InvariantCulture);
                }

                return ValueTask.CompletedTask;
            };

            if (rateLimit.EnableRateLimiting)
            {
                options.GlobalLimiter =
                    PartitionedRateLimiter.Create<HttpContext, string>(
                        httpContext =>
                            RateLimitPartition.GetFixedWindowLimiter(
                                partitionKey:
                                    httpContext.Connection.RemoteIpAddress?.ToString()
                                    ?? "unknown",
                                factory: _ => new FixedWindowRateLimiterOptions
                                {
                                    PermitLimit = rateLimit.PermitLimit,
                                    Window = TimeSpan.FromSeconds(
                                        rateLimit.WindowInSeconds),
                                    QueueLimit = rateLimit.QueueLimit,
                                    QueueProcessingOrder =
                                        QueueProcessingOrder.OldestFirst,
                                    AutoReplenishment = true
                                }));
            }
        });

        services.Configure<MvcOptions>(options =>
        {
            options.Filters.Add<ApiResponseFilter>();
        });

        return services;
    }

    public static WebApplication UseFramework(
        this WebApplication app)
    {
        app.UseRateLimiter();
        app.UseAuthentication();

        return app;
    }
}
