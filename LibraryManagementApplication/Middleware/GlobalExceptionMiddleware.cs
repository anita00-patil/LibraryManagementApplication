using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApplication.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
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
                _logger.LogError(ex, "An unexpected error occurred.");

                context.Response.ContentType = "application/problem+json";

                var (statusCode, title) = ex switch
                {
                    KeyNotFoundException =>
                        (StatusCodes.Status404NotFound, "Resource not found"),

                    InvalidOperationException =>
                        (StatusCodes.Status409Conflict, "Conflict"),

                    _ =>
                        (StatusCodes.Status500InternalServerError, "Internal server error")
                };

                context.Response.StatusCode = statusCode;

                var problem = new ProblemDetails
                {
                    Status = statusCode,
                    Title = title,
                    Detail = statusCode == 500
                        ? "An unexpected error occurred. Please try again later."
                        : ex.Message
                };

                await context.Response.WriteAsJsonAsync(problem);
            }
        }
    }
}
