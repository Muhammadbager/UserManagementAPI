using System.Security.Claims;
using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;
        private readonly IConfiguration _configuration;

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip authentication for certain paths
            if (ShouldSkipAuthentication(context.Request.Path))
            {
                await _next(context);
                return;
            }

            try
            {
                var token = ExtractTokenFromRequest(context.Request);
                
                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogWarning("No authentication token provided for {Path}", context.Request.Path);
                    await WriteUnauthorizedResponse(context, "Authentication token is required");
                    return;
                }

                if (!ValidateToken(token))
                {
                    _logger.LogWarning("Invalid authentication token for {Path}", context.Request.Path);
                    await WriteUnauthorizedResponse(context, "Invalid authentication token");
                    return;
                }

                // Set user context
                SetUserContext(context, token);
                
                _logger.LogInformation("User authenticated successfully for {Path}", context.Request.Path);
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during authentication for {Path}", context.Request.Path);
                await WriteUnauthorizedResponse(context, "Authentication failed");
            }
        }

        private static bool ShouldSkipAuthentication(PathString path)
        {
            var skipPaths = new[]
            {
                "/swagger",
                "/swagger-ui",
                "/health",
                "/api/users/paged" // Allow pagination without auth for demo
            };

            return skipPaths.Any(skipPath => path.StartsWithSegments(skipPath));
        }

        private static string? ExtractTokenFromRequest(HttpRequest request)
        {
            // Check Authorization header
            if (request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                var authValue = authHeader.FirstOrDefault();
                if (!string.IsNullOrEmpty(authValue) && authValue.StartsWith("Bearer "))
                {
                    return authValue.Substring(7);
                }
            }

            // Check query parameter (for demo purposes)
            if (request.Query.TryGetValue("token", out var tokenValue))
            {
                return tokenValue.FirstOrDefault();
            }

            return null;
        }

        private bool ValidateToken(string token)
        {
            try
            {
                // For demo purposes, we'll use a simple token validation
                // In production, you would validate JWT tokens or check against a database
                var validTokens = _configuration.GetSection("ValidTokens").Get<string[]>() ?? 
                    new[] { "demo-token-123", "admin-token-456", "user-token-789" };

                if (validTokens.Contains(token))
                {
                    return true;
                }

                // Check if it's a valid JWT format (basic check)
                if (token.Contains('.') && token.Split('.').Length == 3)
                {
                    // In production, you would validate the JWT signature and claims
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating token");
                return false;
            }
        }

        private static void SetUserContext(HttpContext context, string token)
        {
            // For demo purposes, set basic user claims
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, "user-123"),
                new(ClaimTypes.Name, "Demo User"),
                new(ClaimTypes.Email, "demo@techhive.com"),
                new("token", token)
            };

            var identity = new ClaimsIdentity(claims, "Bearer");
            context.User = new ClaimsPrincipal(identity);
        }

        private static async Task WriteUnauthorizedResponse(HttpContext context, string message)
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var response = new
            {
                error = "Unauthorized",
                message = message,
                statusCode = 401,
                timestamp = DateTime.UtcNow
            };

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
