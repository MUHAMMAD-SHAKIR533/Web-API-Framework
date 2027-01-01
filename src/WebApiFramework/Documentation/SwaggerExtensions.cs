
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using WebApiFramework.Models;

namespace WebApiFramework.Documentation;

public static class SwaggerExtensions
{
    public static IServiceCollection AddFrameworkSwagger(
        this IServiceCollection services,
        string apiKeyHeaderName = "X-API-Key")
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(c =>
        {
            // API information
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "WebApiFramework API",
                Version = "v1"
            });

            // API Key authentication
            c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
            {
                Description = $"API Key authentication via '{apiKeyHeaderName}' header.",
                Name = apiKeyHeaderName,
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

            // Correct standard error response schema
            c.MapType<ApiErrorResponse>(() => new OpenApiSchema
            {
                Type = "object",
                Properties = new Dictionary<string, OpenApiSchema>
                {
                    ["success"] = new()
                    {
                        Type = "boolean"
                    },
                    ["errorCode"] = new()
                    {
                        Type = "string"
                    },
                    ["message"] = new()
                    {
                        Type = "string"
                    },
                    ["correlationId"] = new()
                    {
                        Type = "string"
                    },
                    ["errors"] = new()
                    {
                        Type = "object",
                        Nullable = true,
                        AdditionalProperties = new OpenApiSchema
                        {
                            Type = "array",
                            Items = new OpenApiSchema
                            {
                                Type = "string"
                            }
                        }
                    }
                }
            });
        });

        return services;
    }

    public static WebApplication UseFrameworkSwagger(
        this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint(
                "/swagger/v1/swagger.json",
                "WebApiFramework API v1");
        });

        return app;
    }
}
