# Testing and Verification Report

Project: Reusable Web API Framework on Top of ASP.NET Core

## 1. Automated tests

Latest verified test run:
- Total: 6
- Passed: 6
- Failed: 0
- Skipped: 0

## 2. Manual verification

| Feature | Verified result |
|---|---|
| SQLite database startup | Successful |
| Category CRUD | Working |
| Product CRUD | Working |
| Product pagination | Working |
| Product filtering | Working |
| Product sorting | Working |
| Category pagination | Working |
| Category filtering | Working |
| Category sorting | Working |
| Success response envelope | Verified |
| Error response envelope | Verified |
| Field-level validation | Verified |
| Missing API key | 401 Unauthorized |
| Incorrect API key | 401 Unauthorized |
| Protected Students endpoint in Swagger | Verified |
| Public Categories and Products in Swagger | Verified |
| Rate limiting | 429 observed |
| Health and observability | Implemented |
| Swagger UI | Working |

## 3. Validation test evidence

A valid product request returned HTTP 201 Created.

An invalid product request returned HTTP 400 Bad Request with:
- Name: minimum length validation error.
- Price: range validation error.
- CategoryId: range validation error.

The error response included:
- success
- errorCode
- message
- correlationId
- errors

No stack trace was exposed.

## 4. Query engine verification

Both Products and Categories use the reusable framework query engine.

Verified query features:
- Pagination
- Filtering
- Sorting
- Ascending and descending ordering
- Total record and page metadata

## 5. Performance Evaluation

An initial local benchmark compared the framework-enabled DemoApi
with a plain ASP.NET Core API.

Test setup:
- 30 warm-up requests per API.
- 500 measured sequential requests per API.
- Same machine and HTTP protocol.
- Same business data, with different response envelopes.

| Measurement | Plain API | Framework API |
|---|---:|---:|
| Average response time | 1.729 ms | 3.139 ms |
| Median response time | 1.548 ms | 2.783 ms |
| Minimum response time | 0.908 ms | 1.727 ms |
| Maximum response time | 28.182 ms | 36.017 ms |
| Requests | 500 | 500 |

Average additional latency: 1.410 ms.
Relative average latency overhead: approximately 81.55%.

Calculation:
((3.139 - 1.729) / 1.729) * 100 = 81.55%

Limitations:
This was an initial sequential PowerShell HTTP benchmark, not a
dedicated concurrent load test. Client overhead and different
response payload sizes may affect the results. These figures are
indicative and are not a definitive measurement of framework-only
overhead. A controlled concurrent load test remains future work.
## 6. Reproducibility

Run:

dotnet restore
dotnet build
dotnet test

Start the demo:

dotnet run --project ./DemoApi



