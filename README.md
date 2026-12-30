# Web-API-Framework

## Security Features

### M6 — API Key Authentication

The framework supports API key authentication through a configurable HTTP header.

- Default authentication scheme: `ApiKey`
- Default header name: `X-API-Key`
- The header name can be configured through the `Authentication` configuration section.
- The API key must be stored securely and must not be committed to source control.
- API key comparison uses a constant-time comparison for matching-length keys.

#### Configuration

The following example shows the non-secret configuration in `DemoApi/appsettings.json`:

```json
{
  "Authentication": {
    "HeaderName": "X-API-Key"
  }
}
```

For local development, configure the API key using .NET User Secrets:

```powershell
dotnet user-secrets set "Authentication:ApiKey" "<your-api-key>" --project "DemoApi"
```

Replace the placeholder locally with your own key. Do not commit or share the actual key.

### M7 — Rate Limiting

The framework uses a fixed-window rate limiter.

- Requests are partitioned by client IP address using `HttpContext.Connection.RemoteIpAddress`.
- Each IP address receives a separate rate-limit partition.
- The Demo API configuration allows 5 requests per 60 seconds.
- The configured queue limit is 0.
- Requests exceeding the configured limit receive HTTP `429 Too Many Requests`.
- The `Retry-After` response header is included when retry metadata is available.
- If the client IP address is unavailable, the implementation uses a shared `unknown` partition.

#### Configuration

```json
{
  "RateLimiting": {
    "EnableRateLimiting": true,
    "PermitLimit": 5,
    "WindowInSeconds": 60,
    "QueueLimit": 0
  }
}
```

These values can be adjusted through application configuration.

### Security Tests

The test suite covers:

- Missing API key authentication.
- Invalid API key authentication.
- Valid API key authentication.
- Rate-limit rejection.
- Separate rate-limit partitions for different client IP addresses.
- HTTP 429 integration testing, including the `Retry-After` header.

Run the tests from the repository root:

```powershell
dotnet test
```