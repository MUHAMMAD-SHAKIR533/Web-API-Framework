# Demonstration and Viva Guide

## Suggested 5–10 minute demonstration

1. Introduce the problem: repeated infrastructure code in Web APIs.
2. Show Program.cs and explain AddFramework and UseFramework.
3. Open Swagger UI.
4. Demonstrate category and product CRUD.
5. Show the success response envelope and correlation ID.
6. Explain validation and the consistent error response.
7. Demonstrate API key authentication on Students.
8. Explain rate limiting and the HTTP 429 response.
9. Show request logging and the health endpoint.
10. Explain NuGet packaging and configuration.

## Important viva concepts

### What is middleware?
A component in the ASP.NET Core request-response pipeline.

### Why use a response envelope?
To provide a consistent structure for successful API responses.

### What is a correlation ID?
An identifier used to associate a request with its logs and errors.

### Why use API key authentication?
It allows a client to prove possession of a configured API key.

### What is rate limiting?
A mechanism that restricts how frequently a client can make requests.

### What is pagination?
Dividing a large result set into smaller pages.

### Why use Entity Framework Core?
It provides object-relational mapping between C# entities and database tables.

### Why use SQLite?
It provides a lightweight relational database suitable for the local demonstration.

### What is NuGet?
The .NET package distribution system used to share reusable libraries.

### What is a limitation of the current implementation?
The product query logic is implemented in the demo controller rather than as a reusable framework-level query component.
