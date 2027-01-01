using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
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
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "WebApiFramework API",
                Version = "v1"
            });

            c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
            {
                Description = $"API Key authentication via '{apiKeyHeaderName}' header.",
                Name = apiKeyHeaderName,
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey
            });

            // Add API-key security only to endpoints with [Authorize].
            c.OperationFilter<AuthorizeOperationFilter>();

            // Standard successful response envelope.
            c.MapType<ApiResponse<object>>(() => new OpenApiSchema
            {
                Type = "object",
                Properties = new Dictionary<string, OpenApiSchema>
                {
                    ["success"] = new() { Type = "boolean" },
                    ["data"] = new() { Type = "object", Nullable = true },
                    ["correlationId"] = new() { Type = "string" }
                }
            });

            // Standard error response envelope.
            c.MapType<ApiErrorResponse>(() => new OpenApiSchema
            {
                Type = "object",
                Properties = new Dictionary<string, OpenApiSchema>
                {
                    ["success"] = new() { Type = "boolean" },
                    ["errorCode"] = new() { Type = "string" },
                    ["message"] = new() { Type = "string" },
                    ["correlationId"] = new() { Type = "string" },
                    ["errors"] = new()
                    {
                        Type = "object",
                        Nullable = true,
                        AdditionalProperties = new OpenApiSchema
                        {
                            Type = "array",
                            Items = new OpenApiSchema { Type = "string" }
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

public sealed class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        var action = context.ApiDescription.ActionDescriptor
            as Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor;

        if (action == null)
            return;

        var controllerAttributes =
            action.ControllerTypeInfo.GetCustomAttributes(true);

        var methodAttributes =
            action.MethodInfo.GetCustomAttributes(true);

        var requiresAuthorization =
            controllerAttributes.OfType<IAuthorizeData>().Any() ||
            methodAttributes.OfType<IAuthorizeData>().Any();

        var allowsAnonymous =
            controllerAttributes.OfType<IAllowAnonymous>().Any() ||
            methodAttributes.OfType<IAllowAnonymous>().Any();

        if (!requiresAuthorization || allowsAnonymous)
            return;

        operation.Security ??= new List<OpenApiSecurityRequirement>();

        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "ApiKey"
                    }
                }
            ] = Array.Empty<string>()
        });
    }
}
