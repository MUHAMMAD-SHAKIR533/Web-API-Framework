using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebApiFramework.Authentication;
using WebApiFramework.Configuration;
using System.Threading.RateLimiting;

namespace WebApiFramework.Tests;

public class ApiKeyAuthenticationTests
{
    [Fact]
    public async Task MissingApiKey_ShouldNotAuthenticate()
    {
        var result = await RunAuthenticationAsync(null, "test-secret");

        Assert.False(result.Succeeded);
        Assert.Null(result.Failure);
    }

    [Fact]
    public async Task InvalidApiKey_ShouldFailAuthentication()
    {
        var result = await RunAuthenticationAsync("wrong-key", "test-secret");

        Assert.False(result.Succeeded);
        Assert.NotNull(result.Failure);
    }

    [Fact]
    public async Task ValidApiKey_ShouldAuthenticate()
    {
        var result = await RunAuthenticationAsync("test-secret", "test-secret");

        Assert.True(result.Succeeded);
        Assert.Equal("ApiKeyClient", result.Principal?.Identity?.Name);
    }

    private static async Task<AuthenticateResult> RunAuthenticationAsync(
        string? providedKey,
        string configuredKey)
    {
        var options = new TestOptionsMonitor<AuthenticationSchemeOptions>(
            new AuthenticationSchemeOptions());

        var apiKeyOptions = new TestOptionsMonitor<ApiKeyAuthenticationOptions>(
            new ApiKeyAuthenticationOptions
            {
                HeaderName = "X-API-Key",
                ApiKey = configuredKey
            });

        using var loggerFactory = LoggerFactory.Create(builder => { });

        var handler = new TestHandler(
            options,
            loggerFactory,
            UrlEncoder.Default,
            apiKeyOptions);

        var context = new DefaultHttpContext();

        if (providedKey != null)
        {
            context.Request.Headers["X-API-Key"] = providedKey;
        }

        var scheme = new AuthenticationScheme(
            "ApiKey",
            "ApiKey",
            typeof(TestHandler));

        await handler.InitializeAsync(scheme, context);

        return await handler.RunAuthenticateAsync();
    }

    private sealed class TestHandler : ApiKeyAuthenticationHandler
    {
        public TestHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IOptionsMonitor<ApiKeyAuthenticationOptions> apiKeyOptions)
            : base(options, logger, encoder, apiKeyOptions)
        {
        }

        public Task<AuthenticateResult> RunAuthenticateAsync()
        {
            return HandleAuthenticateAsync();
        }
    }

    private sealed class TestOptionsMonitor<T> : IOptionsMonitor<T>
        where T : class
    {
        private readonly T _value;

        public TestOptionsMonitor(T value)
        {
            _value = value;
        }

        public T CurrentValue => _value;

        public T Get(string? name) => _value;

        public IDisposable? OnChange(Action<T, string?> listener) => null;
    }
}
public class RateLimitingTests
{
    private static PartitionedRateLimiter<HttpContext> CreateLimiter()
    {
        return PartitionedRateLimiter.Create<HttpContext, string>(
            context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 2,
                        Window = TimeSpan.FromSeconds(60),
                        QueueLimit = 0,
                        AutoReplenishment = false
                    }));
    }

    [Fact]
    public async Task SameClient_ExceedingLimit_ShouldBeRejected()
    {
        using var limiter = CreateLimiter();
        var client = CreateContext("192.168.1.10");

        using var first = await limiter.AcquireAsync(client, 1);
        using var second = await limiter.AcquireAsync(client, 1);
        using var third = await limiter.AcquireAsync(client, 1);

        Assert.True(first.IsAcquired);
        Assert.True(second.IsAcquired);
        Assert.False(third.IsAcquired);
    }

    [Fact]
    public async Task DifferentClients_ShouldHaveSeparateLimits()
    {
        using var limiter = CreateLimiter();

        var clientA = CreateContext("192.168.1.10");
        var clientB = CreateContext("192.168.1.20");

        using var firstA = await limiter.AcquireAsync(clientA, 1);
        using var secondA = await limiter.AcquireAsync(clientA, 1);
        using var thirdA = await limiter.AcquireAsync(clientA, 1);
        using var firstB = await limiter.AcquireAsync(clientB, 1);

        Assert.True(firstA.IsAcquired);
        Assert.True(secondA.IsAcquired);
        Assert.False(thirdA.IsAcquired);
        Assert.True(firstB.IsAcquired);
    }

    private static HttpContext CreateContext(string ipAddress)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress =
            System.Net.IPAddress.Parse(ipAddress);

        return context;
    }
}