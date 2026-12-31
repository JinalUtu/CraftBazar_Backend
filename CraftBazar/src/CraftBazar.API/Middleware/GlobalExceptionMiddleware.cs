
using CraftBazar.API.Common.Models.Responses;
using CraftBazar.Application.Common.Exceptions;
using FluentValidation;

namespace CraftBazar.API.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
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
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An exception occurred while processing the request.");

            if (context.Response.HasStarted)
            {
                throw;
            }

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception ex)
    {
        int statusCode;
        string message;
        IReadOnlyDictionary<string, string[]>? errors = null;

        switch (ex)
        {
            case NotFoundException:
                statusCode = StatusCodes.Status404NotFound;
                message = ex.Message;
                break;

            case ConflictException:
                statusCode = StatusCodes.Status409Conflict;
                message = ex.Message;
                break;

            case BadRequestException:
                statusCode = StatusCodes.Status400BadRequest;
                message = ex.Message;
                break;

            case ForbiddenException:
                statusCode = StatusCodes.Status403Forbidden;
                message = ex.Message;
                break;

            case UnauthorizedException:
                statusCode = StatusCodes.Status401Unauthorized;
                message = ex.Message;
                break;

            case ValidationException validationException:
                statusCode = StatusCodes.Status400BadRequest;
                message = "Validation failed.";

                errors = validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group
                            .Select(error => error.ErrorMessage)
                            .ToArray()
                    );
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                message = "An unexpected error occurred.";
                break;
        }

        var response = new ApiErrorResponse
        {
            Success = false,
            StatusCode = statusCode,
            Message = message,
            Errors = errors,
            TraceId = context.TraceIdentifier
        };

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsJsonAsync(
            response,
            cancellationToken: context.RequestAborted
        );
    }
}
