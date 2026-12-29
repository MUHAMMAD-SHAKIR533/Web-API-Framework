namespace WebApiFramework.Configuration;

public class ApiKeyAuthenticationOptions
{
    public string HeaderName { get; set; } = "X-API-Key";

    public string ApiKey { get; set; } = string.Empty;
}