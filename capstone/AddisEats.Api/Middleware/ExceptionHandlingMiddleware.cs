using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Middleware;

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
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception on {Method} {Path}. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier
            );

            if (context.Response.HasStarted)
            {
                throw;
            }

            var (status, code, title) = ex switch
            {
                ArgumentException =>
                    (400, "BAD_ARGUMENT", ex.Message),

                UnauthorizedAccessException =>
                    (403, "FORBIDDEN", "Not permitted."),

                _ =>
                    (500, "INTERNAL_ERROR",
                    "An unexpected error occurred.")
            };

            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";

            var problemDetails = new ProblemDetails
            {
                Title = title,
                Status = status
            };

            problemDetails.Extensions["code"] = code;
            problemDetails.Extensions["traceId"] =
                context.TraceIdentifier;

            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}