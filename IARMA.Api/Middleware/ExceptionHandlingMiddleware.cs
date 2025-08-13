
using IARMA.Application.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace IARMA.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger, RequestDelegate next)
    {
        _logger = logger;
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BadRequestException ex)
        {
            _logger.LogWarning(ex, "Bad request exception");
            if (!context.Response.HasStarted)
            {
                await HandleExceptionAsync(context, ex.Message, StatusCodes.Status400BadRequest);
            }
        }
        catch (ForbiddenOperationException ex)
        {
            _logger.LogWarning(ex, "Forbidden operation");
            if (!context.Response.HasStarted)
            {
                await HandleExceptionAsync(context, ex.Message, StatusCodes.Status403Forbidden);
            }
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Not found");
            if (!context.Response.HasStarted)
            {
                await HandleExceptionAsync(context, ex.Message, StatusCodes.Status404NotFound);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Unhandled exception");
            if(!context.Response.HasStarted)
            {
                await HandleExceptionAsync(context, "An unexpected error occurred.", StatusCodes.Status500InternalServerError);
            }
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, string title, int statusCode, object? details = null)
    {
        if(context.Response.HasStarted)
        {
            return;
        }

        var problemDetails = new ProblemDetails
        {
            Title = title,
            Status = statusCode,
            Detail = details?.ToString(),
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.com/{statusCode}"
        };
        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
