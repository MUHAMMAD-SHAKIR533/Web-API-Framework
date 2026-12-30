using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using WebApiFramework.Models;

namespace WebApiFramework.Middleware;

/// <summary>Turns any unhandled exception into a safe HTTP 500 JSON response.</summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation("Request cancelled by client. CorrelationId: {CorrelationId}",
                context.TraceIdentifier);
        }
        catch (Exception ex)
        {
            var correlationId = context.TraceIdentifier;

            // Full details, including the stack trace, go to the log only.
            _logger.LogError(ex, "Unhandled exception. CorrelationId: {CorrelationId}", correlationId);

            if (context.Response.HasStarted)
                throw;

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(new ApiErrorResponse
            {
                ErrorCode = "INTERNAL_SERVER_ERROR",
                Message = "An unexpected error occurred.",
                CorrelationId = correlationId
            });
        }
    }
}