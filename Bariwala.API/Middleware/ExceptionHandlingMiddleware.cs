using Bariwala.Common.Exceptions;

namespace Bariwala.API.Middleware
{
    // Turns exceptions into JSON responses:
    //   AppException (thrown by the BLL)  -> its status code and message
    //   anything else                     -> logged, then a generic 500 (never ex.Message)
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
            catch (AppException ex)
            {
                await Write(context, ex.StatusCode, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
                await Write(context, 500, "An unexpected error occurred.");
            }
        }

        private static async Task Write(HttpContext context, int statusCode, string message)
        {
            if (context.Response.HasStarted) return;
            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new { statusCode, message });
        }
    }
}
