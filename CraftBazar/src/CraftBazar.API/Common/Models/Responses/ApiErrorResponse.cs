namespace CraftBazar.API.Common.Models.Responses;

public sealed class ApiErrorResponse
{
    public bool Success { get; init; } = false;

    public int StatusCode { get; init; }

    public string Message { get; init; } = string.Empty;

    public IReadOnlyDictionary<string, string[]>? Errors { get; init; }

    public string? TraceId { get; init; }
}