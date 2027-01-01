# Reusable Web API Framework on ASP.NET Core

Course: DI-322 Web Technologies

## 1. Project Overview

The Reusable Web API Framework is a modular framework built on ASP.NET Core. It provides reusable infrastructure for developing standardized, secure and maintainable Web APIs.

The framework reduces repeated implementation work through centralized registration, middleware and reusable components.

## 2. Framework Modules

| Module | Description |
|---|---|
| M1 | Centralized framework setup |
| M2 | Standard response envelope |
| M3 | Global exception handling |
| M4 | Field-level validation |
| M5 | Reusable pagination, filtering and sorting |
| M6 | API-key authentication |
| M7 | Configurable rate limiting |
| M8 | Request logging and health checks |
| M9 | Swagger/OpenAPI integration |
| M10 | NuGet packaging |

## 3. Technology Stack

- C#
- ASP.NET Core
- .NET 11
- Entity Framework Core
- SQLite
- NuGet
- Swagger/OpenAPI
- xUnit
- Git and GitHub

## 4. Solution Structure

```text
Web-API-Framework/
|
|-- DemoApi/
|   |-- Controllers/
|   |-- Data/
|   |-- Extensions/
|   |-- Models/
|   |-- Program.cs
|   |-- appsettings.json
|
|-- PlainApi/
|   |-- Controllers/
|   |-- Program.cs
|   |-- appsettings.json
|
|-- src/
|   |-- WebApiFramework/
|       |-- Authentication/
|       |-- Configuration/
|       |-- Documentation/
|       |-- Extensions/
|       |-- Filters/
|       |-- Middleware/
|       |-- Models/
|       |-- Observability/
|       |-- Query/
|
|-- tests/
|   |-- WebApiFramework.Tests/
|
|-- docs/
|-- packages/
|-- README.md
```

## 5. Project Architecture

The project architecture and request-processing pipeline are illustrated below.

### Overall Framework Architecture

![Reusable Web API Framework Architecture](docs/Architecture.svg)

### Request Processing Pipeline

![Framework Request Pipeline](docs/Request-Pipeline.svg)

The solution contains three main applications/projects:

- WebApiFramework: reusable framework distributed as a NuGet package.
- DemoApi: demonstration application managing Products and Categories using SQLite and Entity Framework Core.
- PlainApi: standalone ASP.NET Core application used for an initial performance comparison.

### Framework Integration

Service registration:

```csharp
builder.Services.AddFramework(builder.Configuration);
```

Middleware activation:

```csharp
app.UseFramework();
```

The framework provides response handling, exception handling, validation, query functionality, security and observability.

## 6. Security

### API-Key Authentication

The framework supports configurable API-key authentication.

- Authentication header: X-API-Key
- Authentication scheme: ApiKey
- API keys should be stored securely.
- Protected endpoints require a valid API key.

Configure the key locally using User Secrets:

```powershell
dotnet user-secrets set "Authentication:ApiKey" "<your-api-key>" --project ".\DemoApi"
```

Never commit real API keys to GitHub.

### Rate Limiting

The framework implements fixed-window rate limiting.

Demo configuration:
- Permit limit: 5 requests.
- Window: 60 seconds.
- Queue limit: 0.
- Excess requests receive HTTP 429.

## 7. Observability

The framework provides:
- HTTP request method and path logging.
- Response status logging.
- Request duration logging.
- Health checks.

Health endpoint:

```text
GET /health
```

## 8. Swagger Documentation

After starting DemoApi, access:

```text
http://localhost:5041/swagger
```

OpenAPI JSON:

```text
http://localhost:5041/swagger/v1/swagger.json
```

## 9. NuGet Packaging

Package information:

| Property | Value |
|---|---|
| Package ID | DI322.WebApiFramework |
| Version | 1.0.1 |
| Target Framework | net11.0 |

Package file:

```text
packages/DI322.WebApiFramework.1.0.1.nupkg
```

### Configure the local NuGet source

From the repository root:

```powershell
$repo = (Get-Location).Path
dotnet nuget add source "$repo\packages" --name LocalFrameworkPackages
```

If the source already exists, do not add it again.

DemoApi consumes the framework through:

```xml
<PackageReference Include="DI322.WebApiFramework" Version="1.0.1" />
```

The local packages directory must be available when restoring this project on another machine.

## 10. Installation and Execution

### Prerequisites

- .NET 11 SDK
- Git
- PowerShell

### Clone

```powershell
git clone https://github.com/MUHAMMAD-SHAKIR533/Web-API-Framework.git
cd Web-API-Framework
```

### Configure local NuGet source

```powershell
$repo = (Get-Location).Path
dotnet nuget add source "$repo\packages" --name LocalFrameworkPackages
```

### Restore, build and test

```powershell
dotnet restore
dotnet build
dotnet test
```

### Run DemoApi

```powershell
dotnet run --project .\DemoApi\DemoApi.csproj --launch-profile http
```

### Run PlainApi

In another terminal:

```powershell
dotnet run --project .\PlainApi\PlainApi.csproj --launch-profile http
```

### Access the services

| Service | Address |
|---|---|
| DemoApi | http://localhost:5041 |
| DemoApi Swagger | http://localhost:5041/swagger |
| DemoApi Health | http://localhost:5041/health |
| PlainApi | http://localhost:5133 |
| PlainApi Benchmark | http://localhost:5133/api/Benchmark |
| DemoApi Benchmark | http://localhost:5041/api/Benchmark |

The SQLite database is created automatically by the DemoApi startup extension when it does not already exist.

## 11. Testing and Performance Evaluation

The automated test project is:

```text
tests/WebApiFramework.Tests
```

Run:

```powershell
dotnet test
```

The latest recorded test run passed all six tests.

An initial local benchmark compared the framework-enabled DemoApi with PlainApi:

| Measurement | Plain API | Framework API |
|---|---:|---:|
| Average response time | 1.729 ms | 3.139 ms |
| Median response time | 1.548 ms | 2.783 ms |
| Minimum response time | 0.908 ms | 1.727 ms |
| Maximum response time | 28.182 ms | 36.017 ms |
| Requests | 500 | 500 |

Average additional latency was 1.410 ms, approximately 81.55% relative to the plain API.

This was an initial sequential PowerShell benchmark, not a dedicated concurrent load test. Different response payload sizes and client overhead may affect the results. These figures are indicative rather than a definitive measurement of framework-only overhead.

See `docs/Testing-and-Verification.md` for the verification details.

## 12. Documentation

Additional project documentation is available in the `docs` directory, including:
- Project specification.
- Module feature matrix.
- API reference.
- Testing and verification.
- Team contribution statement.

## 13. Team Contributions

Individual responsibilities are documented in:

```text
docs/Contribution-Statement.md
```

## 14. Repository

GitHub:

https://github.com/MUHAMMAD-SHAKIR533/Web-API-Framework

Project: Reusable Web API Framework on ASP.NET Core.

