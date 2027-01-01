# Reusable Web API Framework on ASP.NET Core

## 1. Project Overview

The **Reusable Web API Framework** is a modular framework built on ASP.NET Core. Its purpose is to provide reusable services and middleware that simplify the development of secure, maintainable and standardized Web APIs.

The framework provides a centralized registration and activation mechanism so developers can integrate its functionality into an ASP.NET Core application with minimal configuration.

### Main Objectives

- Provide a reusable architecture for ASP.NET Core Web APIs.
- Standardize API responses and error handling.
- Support validation and query operations.
- Provide configurable authentication and rate limiting.
- Include request logging and health monitoring.
- Integrate Swagger/OpenAPI documentation.
- Distribute the framework as a NuGet package.

## 2. Framework Modules

The project is organized around the following ten modules:

| Module | Description |
|---|---|
| M1 – Framework Setup | Centralized framework registration and activation. |
| M2 – Response Envelope | Standardized API response structure. |
| M3 – Global Error Handling | Centralized exception handling and consistent error responses. |
| M4 – Validation | Standardized validation error responses. |
| M5 – Query Features | Pagination, filtering and sorting. |
| M6 – Authentication | Configurable API key authentication. |
| M7 – Rate Limiting | Configurable request limits and HTTP 429 responses. |
| M8 – Observability | Request logging and health checks. |
| M9 – API Documentation | Automatic Swagger/OpenAPI integration. |
| M10 – NuGet Packaging | Distribution and consumption of the framework through a NuGet package. |

## 3. Technology Stack

- C#
- ASP.NET Core
- .NET 11
- NuGet
- Swagger / OpenAPI
- xUnit
- Git and GitHub

## 4. Project Architecture

The solution contains three main projects:

```text
Web-API-Framework
│
├── DemoApi
│   ├── Controllers
│   ├── Properties
│   ├── appsettings.json
│   ├── Program.cs
│   └── DemoApi.csproj
│
├── src
│   └── WebApiFramework
│       ├── Authentication
│       ├── Configuration
│       ├── Documentation
│       ├── Extensions
│       ├── Filters
│       ├── Middleware
│       ├── Models
│       ├── Observability
│       └── WebApiFramework.csproj
│
├── tests
│   └── WebApiFramework.Tests
│
├── packages
│   └── DI322.WebApiFramework.1.0.0.nupkg
│
└── README.md
```

### Architecture Flow

1. The Demo API registers the framework using `AddFramework()`.
2. Framework services and configuration are registered.
3. The application activates the framework using `UseFramework()`.
4. Framework middleware processes incoming API requests.
5. The framework provides standardized responses, security and observability features.

## 5. Framework Integration

The framework is integrated into an ASP.NET Core application through two main extension methods.

### Service Registration

```csharp
builder.Services.AddFramework(builder.Configuration);
```

### Middleware Activation

```csharp
app.UseFramework();
```

### Example Program.cs

```csharp
using WebApiFramework.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddFramework(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseFramework();

app.MapControllers();

app.Run();
```

## 6. Security Features

### M6 – API Key Authentication

The framework supports API key authentication through a configurable HTTP header.

- Default authentication scheme: `ApiKey`
- Default header name: `X-API-Key`
- The header name can be configured through the `Authentication` configuration section.
- The API key must be stored securely and must not be committed to source control.
- API key comparison uses a constant-time comparison for matching-length keys.

#### Configuration

Example non-secret configuration in `DemoApi/appsettings.json`:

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

### M7 – Rate Limiting

The framework uses a fixed-window rate limiter.

- Requests are partitioned by client IP address.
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

## 7. Observability – M8

The framework includes observability functionality:

- HTTP request logging.
- Request method and path logging.
- HTTP response status logging.
- Request duration logging.
- Health-check endpoint.

The health endpoint is:

```text
GET /health
```

A healthy application returns a successful health status.

## 8. Swagger Documentation – M9

The framework automatically integrates Swagger/OpenAPI documentation.

After running the Demo API, open:

```text
http://localhost:5041/swagger
```

The Swagger interface provides API documentation and supports API key authorization configuration.

The OpenAPI JSON document is available at:

```text
http://localhost:5041/swagger/v1/swagger.json
```

## 9. NuGet Packaging – M10

The framework is distributed through a local NuGet package.

### Package Information

| Property | Value |
|---|---|
| Package ID | DI322.WebApiFramework |
| Version | 1.0.0 |
| Target Framework | net11.0 |
| Package Type | NuGet |

### Generate the Package

From the repository root:

```powershell
dotnet pack .\src\WebApiFramework\WebApiFramework.csproj -c Release -o .\packages
```

The generated package is:

```text
packages/DI322.WebApiFramework.1.0.0.nupkg
```

### Configure the Local NuGet Source

```powershell
$repo = (Get-Location).Path
dotnet nuget add source "$repo\packages" --name LocalFrameworkPackages
```

### Consume the Package in DemoApi

The Demo API uses a NuGet package reference:

```xml
<PackageReference Include="DI322.WebApiFramework" Version="1.0.0" />
```

Restore dependencies:

```powershell
dotnet restore
```

This allows DemoApi to consume the compiled framework package without a direct project-to-project reference.

**Note:** On another computer, the local NuGet source must be configured to point to the repository's `packages` directory before restoring the Demo API.

## 10. Installation and Execution

### Prerequisites

- .NET 11 SDK
- Git
- Visual Studio Code or Visual Studio
- PowerShell

### Clone the Repository

```powershell
git clone https://github.com/MUHAMMAD-SHAKIR533/Web-API-Framework.git
```

Move into the project directory:

```powershell
cd Web-API-Framework
```

### Configure Local NuGet Source

```powershell
$repo = (Get-Location).Path
dotnet nuget add source "$repo\packages" --name LocalFrameworkPackages
```

### Restore Dependencies

```powershell
dotnet restore
```

### Build the Solution

```powershell
dotnet build
```

### Run Tests

```powershell
dotnet test
```

### Run Demo API

```powershell
dotnet run --project .\DemoApi\DemoApi.csproj --urls http://localhost:5041
```

### Access the Application

- Swagger: http://localhost:5041/swagger
- Health Check: http://localhost:5041/health

## 11. Testing

The project includes an automated test project:

```text
tests/WebApiFramework.Tests
```

Execute the tests using:

```powershell
dotnet test
```

The test suite includes security and rate-limiting tests covering:

- Missing API key authentication.
- Invalid API key authentication.
- Valid API key authentication.
- Rate-limit rejection.
- Separate rate-limit partitions for different client IP addresses.
- HTTP 429 integration testing, including the `Retry-After` header.

## 12. Team Contributions

The project was developed collaboratively, with responsibilities divided among team members for framework setup, middleware, query functionality, security, observability, documentation and packaging.

Individual contributions should be documented in the accompanying team contribution statement.

## 13. Repository

GitHub Repository:

https://github.com/MUHAMMAD-SHAKIR533/Web-API-Framework

**Project:** Reusable Web API Framework on ASP.NET Core  
**Course:** Web Technologies (DI-322)