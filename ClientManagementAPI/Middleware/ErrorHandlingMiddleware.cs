using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ClientManagementAPI.Middleware
{       public class ErrorHandlingMiddleware
        {
            private readonly RequestDelegate _next;
            private readonly ILogger<ErrorHandlingMiddleware> _logger;

            public ErrorHandlingMiddleware(
                RequestDelegate next,
                ILogger<ErrorHandlingMiddleware> logger)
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
                        "Unhandled exception occurred while processing request.");

                    await HandleExceptionAsync(context, ex);
                }
            }

            private static async Task HandleExceptionAsync(
                HttpContext context,
                Exception exception)
            {
                context.Response.Clear();

                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;

                context.Response.ContentType = "application/problem+json";

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred.",
                    Instance = context.Request.Path
                };

                problem.Extensions["traceId"] =
                    context.TraceIdentifier;

                var json = JsonSerializer.Serialize(problem);

                await context.Response.WriteAsync(json);
            }
        }
}
