
using System.Net;
using System.Text.Json;
using LibraryManagementSystem.API.DTOs.Common;

namespace LibraryManagementSystem.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        private readonly JsonSerializerOptions _jsonOptions =
            new(JsonSerializerDefaults.Web);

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
                _logger.LogError(
                    ex,
                    "An unexpected error occurred while processing {Method} {Path}.",
                    context.Request.Method,
                    context.Request.Path);

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            if (context.Response.HasStarted)
            {
                throw exception;
            }

            var (statusCode, message) = exception switch
            {
                KeyNotFoundException =>
                    (HttpStatusCode.NotFound, exception.Message),

                InvalidOperationException =>
                    (HttpStatusCode.Conflict, exception.Message),

                UnauthorizedAccessException =>
                    (HttpStatusCode.Unauthorized, exception.Message),

                ArgumentException =>
                    (HttpStatusCode.BadRequest, exception.Message),

                _ =>
                    (HttpStatusCode.InternalServerError,
                     "An unexpected server error occurred.")
            };

            var response = new ApiErrorResponseDto
            {
                Message = message,
                StatusCode = (int)statusCode
            };

            context.Response.Clear();

            context.Response.StatusCode = (int)statusCode;

            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response, _jsonOptions));
        }
    }
}
