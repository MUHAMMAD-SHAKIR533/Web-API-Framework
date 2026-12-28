
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebApiFramework.Configuration;
using WebApiFramework.Filters;

namespace WebApiFramework.Extensions;

public static class FrameworkExtensions
{
    public static IServiceCollection AddFramework(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<FrameworkOptions>(
            configuration.GetSection("Framework"));

        services.Configure<MvcOptions>(options =>
        {
            options.Filters.Add<ApiResponseFilter>();
        });

        return services;
    }

    public static WebApplication UseFramework(
        this WebApplication app)
    {
        return app;
    }
}
