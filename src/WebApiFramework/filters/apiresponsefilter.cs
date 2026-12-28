
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApiFramework.Models;

namespace WebApiFramework.Filters;

public class ApiResponseFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(
        ResultExecutingContext context,
        ResultExecutionDelegate next)
    {
        // Check whether the action returned a successful object response.
        if (context.Result is ObjectResult objectResult &&
            objectResult.StatusCode is null or >= 200 and < 300 &&
            objectResult.Value is not ApiResponse<object>)
        {
            var correlationId = context.HttpContext.TraceIdentifier;

            // Wrap the original data in our standard response format.
            context.Result = new ObjectResult(
                new ApiResponse<object>
                {
                    Success = true,
                    Data = objectResult.Value,
                    CorrelationId = correlationId
                })
            {
                StatusCode = objectResult.StatusCode
            };
        }

        await next();
    }
}
