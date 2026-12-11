using System.Diagnostics;

namespace API.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                int statusCode = context.Response.StatusCode;
                double elapsedMilliseconds = stopwatch.Elapsed.TotalMilliseconds;

                if (statusCode >= 400 && statusCode < 500)
                {
                    _logger.LogWarning(
                        "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds} ms | TraceId: {TraceId}",
                        context.Request.Method,
                        context.Request.Path,
                        statusCode,
                        elapsedMilliseconds,
                        context.TraceIdentifier);
                }
                else
                {
                    _logger.LogInformation(
                        "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds} ms | TraceId: {TraceId}",
                        context.Request.Method,
                        context.Request.Path,
                        statusCode,
                        elapsedMilliseconds,
                        context.TraceIdentifier);
                }
            }
        }
    }
}
