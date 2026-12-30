using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebApiFramework.Extensions;

namespace WebApiFramework.Tests;

public class RateLimitingIntegrationTests
{
    [Fact]
    public async Task ExceedingRateLimit_ShouldReturnHttp429()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Framework:EnableFramework"] = "true",
            ["RateLimiting:EnableRateLimiting"] = "true",
            ["RateLimiting:PermitLimit"] = "2",
            ["RateLimiting:WindowInSeconds"] = "60",
            ["RateLimiting:QueueLimit"] = "0"
        };

        var builder = WebApplication.CreateBuilder();

        builder.WebHost.UseTestServer();

        builder.Configuration.AddInMemoryCollection(settings);

        builder.Services.AddRouting();
        builder.Services.AddFramework(builder.Configuration);

        await using var app = builder.Build();

        app.UseRouting();
        app.UseRateLimiter();

        app.Run(async context =>
        {
            await context.Response.WriteAsync("OK");
        });

        await app.StartAsync();

        using var client = app.GetTestClient();

        using var first = await client.GetAsync("/");
        using var second = await client.GetAsync("/");
        using var third = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);

        Assert.Equal(
            HttpStatusCode.TooManyRequests,
            third.StatusCode);

        Assert.True(
            third.Headers.Contains("Retry-After"),
            "Retry-After header was not returned.");
    }
}