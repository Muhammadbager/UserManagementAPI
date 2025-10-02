using System.Net;
using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var response = new ErrorResponse();

            switch (exception)
            {
                case ArgumentNullException nullEx:
                    response.Error = "Required parameter is missing";
                    response.Message = nullEx.Message;
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    break;

                case ArgumentException argEx:
                    response.Error = "Invalid argument";
                    response.Message = argEx.Message;
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    break;

                case UnauthorizedAccessException:
                    response.Error = "Unauthorized access";
                    response.Message = "You do not have permission to access this resource";
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    break;

                case KeyNotFoundException:
                    response.Error = "Resource not found";
                    response.Message = "The requested resource was not found";
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    break;

                case InvalidOperationException invalidOpEx:
                    response.Error = "Invalid operation";
                    response.Message = invalidOpEx.Message;
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    break;

                case TimeoutException:
                    response.Error = "Request timeout";
                    response.Message = "The request timed out";
                    response.StatusCode = (int)HttpStatusCode.RequestTimeout;
                    break;

                default:
                    response.Error = "Internal server error";
                    response.Message = "An unexpected error occurred";
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    break;
            }

            context.Response.StatusCode = response.StatusCode;

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);
        }
    }

    public class ErrorResponse
    {
        public string Error { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? TraceId { get; set; }
    }
}
