using System.Diagnostics;
using System.Text;

namespace UserManagementAPI.Middleware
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
            var stopwatch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString("N")[..8];
            
            // Log incoming request
            await LogRequestAsync(context, requestId);
            
            // Capture response details
            var originalResponseBody = context.Response.Body;
            using var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                
                // Log outgoing response
                await LogResponseAsync(context, requestId, stopwatch.ElapsedMilliseconds);
                
                // Restore original response body
                await responseBodyStream.CopyToAsync(originalResponseBody);
                context.Response.Body = originalResponseBody;
            }
        }

        private async Task LogRequestAsync(HttpContext context, string requestId)
        {
            var request = context.Request;
            var requestBody = await ReadRequestBodyAsync(request);
            
            _logger.LogInformation(
                "Request {RequestId}: {Method} {Path} {QueryString} | " +
                "Content-Type: {ContentType} | " +
                "Content-Length: {ContentLength} | " +
                "User-Agent: {UserAgent} | " +
                "RemoteIP: {RemoteIP} | " +
                "Body: {RequestBody}",
                requestId,
                request.Method,
                request.Path,
                request.QueryString,
                request.ContentType,
                request.ContentLength,
                request.Headers.UserAgent,
                context.Connection.RemoteIpAddress,
                requestBody
            );
        }

        private async Task LogResponseAsync(HttpContext context, string requestId, long elapsedMs)
        {
            var response = context.Response;
            var responseBody = await ReadResponseBodyAsync(response);
            
            _logger.LogInformation(
                "Response {RequestId}: {StatusCode} | " +
                "Content-Type: {ContentType} | " +
                "Content-Length: {ContentLength} | " +
                "Elapsed: {ElapsedMs}ms | " +
                "Body: {ResponseBody}",
                requestId,
                response.StatusCode,
                response.ContentType,
                response.ContentLength,
                elapsedMs,
                responseBody
            );
        }

        private async Task<string> ReadRequestBodyAsync(HttpRequest request)
        {
            if (request.ContentLength == 0 || request.ContentLength > 1024 * 1024) // Skip if empty or > 1MB
                return "[Body too large or empty]";

            request.EnableBuffering();
            request.Body.Position = 0;
            
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            request.Body.Position = 0;
            
            return string.IsNullOrEmpty(body) ? "[Empty body]" : body;
        }

        private async Task<string> ReadResponseBodyAsync(HttpResponse response)
        {
            if (response.ContentLength == 0 || response.ContentLength > 1024 * 1024) // Skip if empty or > 1MB
                return "[Body too large or empty]";

            response.Body.Position = 0;
            
            using var reader = new StreamReader(response.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            response.Body.Position = 0;
            
            return string.IsNullOrEmpty(body) ? "[Empty body]" : body;
        }
    }
}
