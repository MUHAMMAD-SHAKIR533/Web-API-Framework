using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using WebApiFramework.Configuration;
using WebApiFramework.Models;

namespace WebApiFramework.Documentation;

public static class SwaggerExtensions
{
    public static IServiceCollection AddFrameworkSwagger(
        this IServiceCollection services,
        FrameworkOptions options)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "WebApiFramework API",
                Version = "v1"
            });

            c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
            {
                Description = $"API Key authentication via '{options.ApiKeyHeaderName}' header.",
                Name = options.ApiKeyHeaderName,
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "ApiKey"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            c.MapType<ApiErrorResponse>(() => new OpenApiSchema
            {
                Type = "object",
                Properties = new Dictionary<string, OpenApiSchema>
                {
                    ["message"] = new() { Type = "string" },
                    ["statusCode"] = new() { Type = "integer", Format = "int32" }
                }
            });
        });

        return services;
    }

    public static WebApplication UseFrameworkSwagger(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApiFramework API v1");
        });

        return app;
    }
}