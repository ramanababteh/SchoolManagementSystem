using Core.Common.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                if (context.Response.HasStarted)
                {
                    _logger.LogError(exception, "An error occurred after the response started on {Method} {Path} | TraceId: {TraceId}", context.Request.Method, context.Request.Path, context.TraceIdentifier);
                    throw;
                }

                context.Response.Clear();

                int statusCode;
                string title;
                string detail;

                if (exception is UnauthorizedException)
                {
                    statusCode = StatusCodes.Status401Unauthorized;
                    title = "Unauthorized";
                    detail = "Invalid username or password.";
                }
                else if(exception is NotFoundException)
                {
                    statusCode = StatusCodes.Status404NotFound;
                    title = "Not Found";
                    detail = exception.Message;
                }
                else if (exception is ConflictException)
                {
                    statusCode = StatusCodes.Status409Conflict;
                    title = "Conflict";
                    detail = exception.Message;
                }
                else if (exception is BadRequestException)
                {
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Bad Request";
                    detail = exception.Message;
                }
                else
                {
                    statusCode = StatusCodes.Status500InternalServerError;
                    title = "Internal Server Error";
                    detail = "An unexpected error occurred.";
                }

                if (statusCode >= 500)
                {
                    _logger.LogError(exception, "Unhandled exception on {Method} {Path} | Status: {StatusCode} | TraceId: {TraceId}", context.Request.Method, context.Request.Path, statusCode, context.TraceIdentifier);
                }
                else
                {
                    _logger.LogWarning("Handled request exception on {Method} {Path} | Status: {StatusCode} | ExceptionType: {ExceptionType} | TraceId: {TraceId}", context.Request.Method, context.Request.Path, statusCode, exception.GetType().Name, context.TraceIdentifier);
                }

                ProblemDetails problemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = title,
                    Detail = detail,
                    Instance = context.Request.Path
                };

                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsJsonAsync(problemDetails, cancellationToken: context.RequestAborted);
            }
        }
    }
}
