using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WebApiFramework.Configuration;
using WebApiFramework.Filters;
using WebApiFramework.Middleware;
using WebApiFramework.Models;

namespace WebApiFramework.Extensions;

public static class FrameworkExtensions
{
    // Matches Member 1's appsettings.json section name.
    private const string SectionName = "Framework";

    public static IServiceCollection AddFramework(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(SectionName);
        services.Configure<FrameworkOptions>(section);

        var options = section.Get<FrameworkOptions>() ?? new FrameworkOptions();
        if (!options.EnableFramework)
            return services;

        // M2 (Member 1): Response Envelope filter
        services.Configure<MvcOptions>(mvcOptions =>
        {
            mvcOptions.Filters.Add<ApiResponseFilter>();
        });

        // M4 (Member 2): Hide internal .NET type names in malformed-JSON errors.
        services.Configure<JsonOptions>(o => o.AllowInputFormatterExceptionMessages = false);

        // M4 (Member 2): Consistent HTTP 400 validation error shape before handler runs.
        services.PostConfigure<ApiBehaviorOptions>(o =>
            o.InvalidModelStateResponseFactory = CreateValidationResponse);

        return services;
    }

    public static WebApplication UseFramework(
        this WebApplication app)
    {
        var options = app.Services.GetRequiredService<IOptions<FrameworkOptions>>().Value;

        // M3 (Member 2): Global exception handling middleware
        if (options.EnableFramework)
            app.UseMiddleware<GlobalExceptionMiddleware>();

        return app;
    }

    private static IActionResult CreateValidationResponse(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "The value is invalid." : e.ErrorMessage)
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