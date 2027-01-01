# DI-322 Reusable Web API Framework

## 1. Purpose
A reusable ASP.NET Core framework that reduces repeated API development work through common infrastructure.

## 2. Users
.NET developers and development teams building REST APIs.

## 3. Scope
- Centralized framework registration and activation.
- Standard success response envelope.
- Centralized exception handling.
- Request validation and consistent validation errors.
- Pagination, filtering and sorting.
- API-key authentication.
- Rate limiting.
- Request logging and health checks.
- Swagger documentation.
- NuGet packaging.

## 4. Demo Application
The DemoApi application manages Categories and Products.
It supports CRUD operations using SQLite and Entity Framework Core.
Products belong to categories.

## 5. Configuration
Framework settings are configured through appsettings.json.
Authentication and rate-limiting settings can be changed through configuration.

## 6. Pipeline
Request -> Exception Middleware -> Request Logging -> Rate Limiting
-> Authentication -> Authorization -> Routing/Controller
-> Validation and Response Filter -> HTTP Response.

## 7. Versioning
The initial framework package is version 1.0.0.
Future breaking changes should use a new major version.

## 8. Out of Scope
Frontend development, payment processing, production cloud hosting,
and enterprise identity-provider integration.

## 9. Assumptions
The demo uses SQLite and local development configuration.
API keys must be securely configured before production deployment.

## 10. Known limitations and future improvements
Reusable query handling should be moved out of the demo controller
into a framework-level component.
Performance overhead benchmarking and a comparison against an
equivalent standalone API remain future validation work.
Validation field-level response behaviour requires final verification.
