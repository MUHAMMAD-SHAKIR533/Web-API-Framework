# Framework Module Feature Matrix

| Module | Responsibility | Implementation / Evidence |
|---|---|---|
| M1 Setup | Central registration and activation | AddFramework and UseFramework |
| M2 Response Envelope | Consistent successful responses | ApiResponse<T>, ApiResponseFilter |
| M3 Error Handling | Centralized exception responses | GlobalExceptionMiddleware |
| M4 Validation | Validate request input | ProductRequest and validation response factory |
| M5 Query Features | Pagination, filtering and sorting | Products GET endpoint; reusable framework-level abstraction remains a limitation |
| M6 Authentication | API key authentication | ApiKeyAuthenticationHandler and Authorize |
| M7 Rate Limiting | Limit client request frequency | Fixed-window rate limiter; 429 test |
| M8 Observability | Logging and health checks | RequestLoggingMiddleware and /health |
| M9 Documentation | API documentation | Swagger and OpenAPI |
| M10 Packaging | Reusable NuGet distribution | DI322.WebApiFramework 1.0.0 |

## Configuration
Framework settings are configured through appsettings.json and the relevant options sections.

## Important implementation limitation
M5 query logic currently resides in the DemoApi Products controller. It should be refactored into a reusable framework-level component to fully satisfy the reusable-query requirement.
