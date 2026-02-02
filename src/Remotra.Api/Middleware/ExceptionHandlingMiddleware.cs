using System.Text.Json;
using Remotra.Core.Exceptions;

namespace Remotra.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unhandled exception occurred");
            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            NotFoundException ex => new ErrorResponse(StatusCodes.Status404NotFound, ex.Code, ex.Message),
            ValidationException ex => new ValidationErrorResponse(StatusCodes.Status400BadRequest, ex.Code, ex.Message, ex.Errors),
            UnauthorizedException ex => new ErrorResponse(StatusCodes.Status401Unauthorized, ex.Code, ex.Message),
            ForbiddenException ex => new ErrorResponse(StatusCodes.Status403Forbidden, ex.Code, ex.Message),
            ConflictException ex => new ErrorResponse(StatusCodes.Status409Conflict, ex.Code, ex.Message),
            PaymentException ex => new ErrorResponse(StatusCodes.Status402PaymentRequired, ex.Code, ex.Message),
            InsufficientBalanceException ex => new ErrorResponse(StatusCodes.Status400BadRequest, ex.Code, ex.Message),
            RateLimitException ex => new ErrorResponse(StatusCodes.Status429TooManyRequests, ex.Code, ex.Message),
            DomainException ex => new ErrorResponse(StatusCodes.Status400BadRequest, ex.Code, ex.Message),
            _ => new ErrorResponse(StatusCodes.Status500InternalServerError, "INTERNAL_ERROR", "An unexpected error occurred")
        };

        context.Response.StatusCode = response.StatusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}

public class ErrorResponse
{
    public int StatusCode { get; }
    public string Code { get; }
    public string Message { get; }
    public DateTime Timestamp { get; } = DateTime.UtcNow;

    public ErrorResponse(int statusCode, string code, string message)
    {
        StatusCode = statusCode;
        Code = code;
        Message = message;
    }
}

public class ValidationErrorResponse : ErrorResponse
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationErrorResponse(int statusCode, string code, string message, IDictionary<string, string[]> errors)
        : base(statusCode, code, message)
    {
        Errors = errors;
    }
}
