using FluentValidation;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text.Json;

namespace RealEstate.API.Middleware;

[ExcludeFromCodeCoverage]
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An unhandled exception occurred");

        var statusCode = exception switch
        {
            ValidationException => HttpStatusCode.BadRequest,
            UnauthorizedAccessException => HttpStatusCode.Unauthorized,
            KeyNotFoundException => HttpStatusCode.NotFound,
            _ => HttpStatusCode.InternalServerError
        };

        var problemDetails = new
        {
            type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            title = GetTitle(exception),
            status = (int)statusCode,
            detail = GetDetail(exception),
            instance = context.Request.Path,
            traceId = context.TraceIdentifier,
            errors = GetErrors(exception)
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, options));
    }

    private string GetTitle(Exception exception)
    {
        return exception switch
        {
            ValidationException => "Validation Error",
            UnauthorizedAccessException => "Unauthorized",
            KeyNotFoundException => "Resource Not Found",
            _ => "Internal Server Error"
        };
    }

    private string GetDetail(Exception exception)
    {
        if (_environment.IsDevelopment())
        {
            return exception.Message;
        }

        return exception switch
        {
            ValidationException => "One or more validation errors occurred",
            UnauthorizedAccessException => "You are not authorized to perform this action",
            KeyNotFoundException => "The requested resource was not found",
            _ => "An error occurred while processing your request"
        };
    }

    private object? GetErrors(Exception exception)
    {
        if (exception is ValidationException validationException)
        {
            return validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );
        }

        return null;
    }
}
