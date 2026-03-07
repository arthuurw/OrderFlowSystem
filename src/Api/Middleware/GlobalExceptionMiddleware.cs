using Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger = logger;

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

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var traceId = context.TraceIdentifier;

        var (status, title, detail, logLevel) = ex switch
        {
            ValidationException ve => (StatusCodes.Status400BadRequest, "Validation Error", ve.Message, LogLevel.Information),
            NotFoundException nfe => (StatusCodes.Status404NotFound, "Not Found", nfe.Message, LogLevel.Information),
            ConflictException ce => (StatusCodes.Status409Conflict, "Conflict", ce.Message, LogLevel.Information),

            _ => (StatusCodes.Status500InternalServerError, "Unexpected Error", "An unexpected error occurred.", LogLevel.Error)
        };

        if (_logger.IsEnabled(logLevel))
        {
            if (logLevel == LogLevel.Error)
                _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", traceId);
            else
                _logger.Log(logLevel, ex, "Handled exception. TraceId: {TraceId}", traceId);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = traceId;

        context.Response.StatusCode = status;

        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }
}