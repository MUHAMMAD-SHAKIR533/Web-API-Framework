using System.Text.Json.Serialization;

namespace WebApiFramework.Models;

/// <summary>Standard error body returned by the framework.</summary>
public sealed class ApiErrorResponse
{
    public bool Success { get; init; } // stays false (bool default) for errors
    public required string ErrorCode { get; init; }
    public required string Message { get; init; }
    public required string CorrelationId { get; init; }

    // Field name -> reasons. Left out of the JSON when there are no field errors.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string[]>? Errors { get; init; }
}