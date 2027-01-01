
using System;
using System.Globalization;
using System.Linq;
using System.Threading.RateLimiting;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WebApiFramework.Authentication;
using WebApiFramework.Configuration;
using WebApiFramework.Documentation;
using WebApiFramework.Filters;
using WebApiFramework.Middleware;
using WebApiFramework.Models;
using WebApiFramework.Observability;

namespace WebApiFramework.Extensions;

public static class FrameworkExtensions
{
    private const string SectionName = "Framework";

    public static IServiceCollection AddFramework(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(SectionName);
        services.Configure<FrameworkOptions>(section);

        var authSection = configuration.GetSection("Authentication");
        services.Configure<ApiKeyAuthenticationOptions>(authSection);

        var rateLimitSection = configuration.GetSection("RateLimiting");
        services.Configure<RateLimitOptions>(rateLimitSection);

        services.AddAuthentication("ApiKey")
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
                "ApiKey", options => { });

        services.AddAuthorization();

        var rateLimit = rateLimitSection.Get<RateLimitOptions>()
            ?? new RateLimitOptions();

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

        var options = section.Get<FrameworkOptions>()
            ?? new FrameworkOptions();

        if (!options.EnableFramework)
            return services;

        // M8: Observability (logging + health checks)
        services.AddFrameworkObservability();

        // M9: Swagger (aligned with Authentication header config)
        var authenticationOptions =
            authSection.Get<ApiKeyAuthenticationOptions>()
            ?? new ApiKeyAuthenticationOptions();

        services.AddFrameworkSwagger(authenticationOptions.HeaderName);

        services.Configure<MvcOptions>(mvcOptions =>
        {
            mvcOptions.Filters.Add<ApiResponseFilter>();
        });

        services.Configure<JsonOptions>(
            o => o.AllowInputFormatterExceptionMessages = false);

        services.PostConfigure<ApiBehaviorOptions>(
            o => o.InvalidModelStateResponseFactory =
                CreateValidationResponse);

        return services;
    }

    public static WebApplication UseFramework(
        this WebApplication app)
    {
        var options = app.Services
            .GetRequiredService<IOptions<FrameworkOptions>>().Value;

        if (!options.EnableFramework)
            return app;

        app.UseMiddleware<GlobalExceptionMiddleware>();

        app.UseFrameworkObservability();

        app.UseRateLimiter();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseFrameworkSwagger();

        return app;
    }

    private static IActionResult CreateValidationResponse(
        ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(e => string.IsNullOrEmpty(e.ErrorMessage)
                        ? "The value is invalid."
                        : e.ErrorMessage)
                    .ToArray());

        return new BadRequestObjectResult(new ApiErrorResponse
        {
            ErrorCode = "VALIDATION_ERROR",
            Message = "One or more validation errors occurred.",
            CorrelationId = context.HttpContext.TraceIdentifier,
            Errors = errors
        });
    }
}
