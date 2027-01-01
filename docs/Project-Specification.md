# DI-322 Reusable Web API Framework

## 1. Purpose
A reusable ASP.NET Core framework that reduces repeated API development work by providing centralized infrastructure and consistent API behaviour.

## 2. Intended Users
.NET developers and development teams building RESTful APIs with ASP.NET Core.

## 3. Scope
The framework provides:
- Centralized service registration and middleware activation.
- Standard success response envelopes.
- Global exception handling.
- Field-level model validation.
- Reusable pagination, filtering and sorting.
- API-key authentication.
- Configurable rate limiting.
- Request logging and health checks.
- Swagger API documentation.
- NuGet package distribution.

## 4. Demo Application
The DemoApi application manages Categories and Products.
It supports CRUD operations using SQLite and Entity Framework Core.
Products belong to categories.
Both list endpoints use the reusable framework query engine.

## 5. Configuration and Module Matrix

| Module | Feature | Configuration |
|---|---|---|
| M1 | Framework registration and activation | Framework |
| M2 | Standard response envelope | Framework |
| M3 | Global exception handling | Framework |
| M4 | Field-level validation | Framework |
| M5 | Pagination, filtering and sorting | Framework query component |
| M6 | API-key authentication | Authentication |
| M7 | Rate limiting | RateLimiting |
| M8 | Logging and health checks | Framework |
| M9 | Swagger documentation | Framework |
| M10 | NuGet packaging | Package metadata |

Settings are supplied through appsettings.json and bound through the framework options system.

## 6. Architecture and Request Pipeline

Request
-> Global Exception Middleware
-> Request Logging
-> Rate Limiter
-> Authentication
-> Authorization
-> Controller
-> Model Validation
-> Response Filter
-> HTTP Response

Exception handling is placed early to catch downstream failures.
Logging observes request execution.
Rate limiting controls incoming traffic before authentication and controller execution.
Authentication and authorization protect restricted endpoints.
Validation and response filters provide consistent API output.

## 7. Versioning Strategy

Current framework package version: 1.0.1.

The project follows semantic versioning:
- Patch: backward-compatible fixes.
- Minor: backward-compatible features.
- Major: breaking changes.

Future breaking changes will be introduced through a new major version.

## 8. Out of Scope
- Frontend development.
- Payment processing.
- Production cloud hosting.
- Enterprise identity-provider integration.
- Distributed tracing infrastructure.

## 9. Assumptions
- The demo uses SQLite and Entity Framework Core.
- Framework settings are supplied through configuration.
- API keys must be securely configured before production deployment.
- The application is hosted using ASP.NET Core.

## 10. Escape Hatches and Extensibility
Individual controllers can retain endpoint-specific business logic and return appropriate IActionResult responses.
The framework's reusable components can be extended or overridden when an endpoint requires different behaviour.

## 11. Verification and Known Limitations

Verified:
- Successful response envelope.
- Global error response format.
- Field-level validation.
- Product and Category CRUD.
- Reusable query operations on both list endpoints.
- API-key authentication.
- Rate limiting.
- Swagger documentation.
- NuGet package integration.
- Six automated tests passing.

Not yet completed:
- Controlled performance benchmark against a plain ASP.NET Core API.
- Quantitative comparison of equivalent API implementations.
- Full measurement of framework overhead under load.

These items remain future validation work and are not claimed as completed results.

## 12. Exit and Adoption
Applications can stop using the framework by removing its NuGet package, framework registration and middleware activation, then implementing any required infrastructure directly in ASP.NET Core.

