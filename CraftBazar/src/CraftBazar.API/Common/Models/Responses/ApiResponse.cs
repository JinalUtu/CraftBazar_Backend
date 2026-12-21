namespace CraftBazar.API.Common.Models.Responses;

public sealed class ApiResponse<T>
{
    public bool Success { get; init; } = true;

    public string Message { get; init; } = string.Empty;

    public T? Data { get; init; }

    public static ApiResponse<T> SuccessResponse(
        T? data,
        string message)
    {
        return new ApiResponse<T>
        {
            Message = message,
            Data = data
        };
    }
}