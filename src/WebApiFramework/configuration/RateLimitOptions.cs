namespace WebApiFramework.Configuration;

public class RateLimitOptions
{
    public bool EnableRateLimiting { get; set; } = true;

    public int PermitLimit { get; set; } = 10;

    public int WindowInSeconds { get; set; } = 60;

    public int QueueLimit { get; set; } = 0;
}