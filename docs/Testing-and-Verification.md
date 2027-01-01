# Testing and Verification Report

Project: DI-322 Reusable Web API Framework

## Automated tests
The recorded automated test run reported:
- Total: 6
- Passed: 6
- Failed: 0
- Skipped: 0

## Manual verification evidence

| Feature | Recorded result |
|---|---|
| SQLite database startup | Database tables created |
| Create category | Successful |
| Create product | Successful |
| Retrieve product | Successful |
| Update product | Successful |
| Delete product | Successful; subsequent lookup returned 404 |
| Response envelope | Success, data and correlationId observed |
| Missing API key | 401 Unauthorized |
| Incorrect API key | 401 Unauthorized |
| Rate limiting | 429 observed in automated test |
| Swagger UI | Loaded successfully |

## Validation limitation
An HTTP 400 response was observed for invalid JSON input. Field-specific validation output still needs final verification.

## Performance evaluation
A controlled comparison between the framework-enabled API and an equivalent standalone API has not yet been performed. No performance figures are claimed in this report.

## Reproducibility
Run:
dotnet restore
dotnet build
dotnet test

Start the demo:
dotnet run --project ./DemoApi
