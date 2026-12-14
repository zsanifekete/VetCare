
using System.Net;
using Microsoft.AspNetCore.Mvc;
using VetCare.Application.Exceptions;

namespace VetCare.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(
                exception,
                "An unexpected error occurred while processing the request.");

            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {


        var (statusCode, message) = exception switch
        {
            ForbiddenException =>
                (HttpStatusCode.Forbidden,
                    exception.Message),

            UnauthorizedAccessException =>
                (HttpStatusCode.Unauthorized,
                    "Authentication failed."),

            ApplicationValidationException =>
                (HttpStatusCode.BadRequest,
                    exception.Message),

            ConflictException =>
                (HttpStatusCode.Conflict,
                    exception.Message),

            KeyNotFoundException =>
                (HttpStatusCode.NotFound,
                    "The requested resource was not found."),

            _ =>
                (HttpStatusCode.InternalServerError,
                    "An unexpected server error occurred.")
        };


        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = message
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
