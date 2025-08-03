using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PortfolioSite.Filters
{
    /// <summary>
    /// Custom anti-forgery token validation attribute with enhanced error handling and logging
    /// </summary>
    public class ValidateAntiForgeryTokenAttribute : Attribute, IAsyncActionFilter
    {
        private readonly ILogger<ValidateAntiForgeryTokenAttribute> _logger;
        private readonly IAntiforgery _antiforgery;

        public ValidateAntiForgeryTokenAttribute(ILogger<ValidateAntiForgeryTokenAttribute> logger, IAntiforgery antiforgery)
        {
            _logger = logger;
            _antiforgery = antiforgery;
        }

        /// <summary>
        /// Whether to skip validation for AJAX requests (default: false)
        /// </summary>
        public bool SkipForAjax { get; set; } = false;

        /// <summary>
        /// Whether to log validation failures (default: true)
        /// </summary>
        public bool LogFailures { get; set; } = true;

        /// <summary>
        /// Custom error message for validation failures
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Whether to return JSON error for AJAX requests (default: true)
        /// </summary>
        public bool ReturnJsonForAjax { get; set; } = true;

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Skip validation for GET, HEAD, OPTIONS, and TRACE requests
            if (IsReadOnlyRequest(context.HttpContext.Request.Method))
            {
                await next();
                return;
            }

            // Skip validation for AJAX requests if configured
            if (SkipForAjax && IsAjaxRequest(context.HttpContext.Request))
            {
                await next();
                return;
            }

            try
            {
                // Validate the anti-forgery token
                await _antiforgery.ValidateRequestAsync(context.HttpContext);

                // Token is valid, continue with action execution
                await next();
            }
            catch (AntiforgeryValidationException ex)
            {
                // Handle validation failure
                await HandleValidationFailure(context, ex);
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                if (LogFailures)
                {
                    _logger.LogError(ex, "Unexpected error during anti-forgery token validation for {Path}",
                        context.HttpContext.Request.Path);
                }

                // Treat as validation failure
                await HandleValidationFailure(context, ex);
            }
        }

        /// <summary>
        /// Handles anti-forgery token validation failures
        /// </summary>
        private async Task HandleValidationFailure(ActionExecutingContext context, Exception exception)
        {
            var request = context.HttpContext.Request;
            var clientIp = GetClientIpAddress(context.HttpContext);

            if (LogFailures)
            {
                _logger.LogWarning("Anti-forgery token validation failed for {Method} {Path} from IP {ClientIP}. Error: {Error}",
                    request.Method, request.Path, clientIp, exception.Message);
            }

            // Check if this is an AJAX request
            if (IsAjaxRequest(request) && ReturnJsonForAjax)
            {
                // Return JSON error response for AJAX requests
                context.Result = new JsonResult(new
                {
                    success = false,
                    error = "CSRF_TOKEN_INVALID",
                    message = ErrorMessage ?? "The request could not be validated. Please refresh the page and try again.",
                    requiresRefresh = true
                })
                {
                    StatusCode = 400
                };
            }
            else
            {
                // Return appropriate error page for regular requests
                if (request.Path.StartsWithSegments("/api"))
                {
                    // API endpoint - return JSON response
                    context.Result = new JsonResult(new
                    {
                        error = "Invalid or missing anti-forgery token",
                        message = ErrorMessage ?? "The request could not be validated."
                    })
                    {
                        StatusCode = 400
                    };
                }
                else
                {
                    // Regular page request - redirect to error page or return bad request
                    var errorMessage = ErrorMessage ?? "The form submission could not be validated. Please refresh the page and try again.";

                    context.Result = new ViewResult
                    {
                        ViewName = "Error",
                        ViewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary(
                            new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(),
                            new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary())
                        {
                            ["ErrorMessage"] = errorMessage,
                            ["ErrorCode"] = "CSRF_VALIDATION_FAILED"
                        },
                        StatusCode = 400
                    };
                }
            }

            // Set response headers
            context.HttpContext.Response.Headers.Add("X-CSRF-Protection", "validation-failed");
        }

        /// <summary>
        /// Checks if the request method is read-only (doesn't require CSRF protection)
        /// </summary>
        private static bool IsReadOnlyRequest(string method)
        {
            return method.Equals("GET", StringComparison.OrdinalIgnoreCase) ||
                   method.Equals("HEAD", StringComparison.OrdinalIgnoreCase) ||
                   method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase) ||
                   method.Equals("TRACE", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Checks if the request is an AJAX request
        /// </summary>
        private static bool IsAjaxRequest(HttpRequest request)
        {
            return request.Headers.ContainsKey("X-Requested-With") &&
                   request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                   request.Headers.Accept.Any(h => h?.Contains("application/json") == true) ||
                   request.ContentType?.Contains("application/json") == true;
        }

        /// <summary>
        /// Gets the client IP address from the request
        /// </summary>
        private static string GetClientIpAddress(HttpContext context)
        {
            // Check for forwarded IP first (in case of reverse proxy)
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',')[0].Trim();
            }

            // Check for real IP header
            var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp))
            {
                return realIp;
            }

            // Fall back to remote IP address
            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }

    /// <summary>
    /// Attribute to skip anti-forgery token validation for specific actions
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SkipAntiForgeryValidationAttribute : Attribute
    {
        /// <summary>
        /// Reason for skipping validation (for documentation purposes)
        /// </summary>
        public string? Reason { get; set; }

        public SkipAntiForgeryValidationAttribute(string? reason = null)
        {
            Reason = reason;
        }
    }

    /// <summary>
    /// Enhanced anti-forgery token validation with rate limiting
    /// </summary>
    public class RateLimitedAntiForgeryAttribute : ValidateAntiForgeryTokenAttribute
    {
        private static readonly Dictionary<string, List<DateTime>> _requestTracker = new();
        private static readonly object _lock = new object();

        /// <summary>
        /// Maximum number of validation failures allowed per IP within the time window
        /// </summary>
        public int MaxFailuresPerWindow { get; set; } = 10;

        /// <summary>
        /// Time window in minutes for rate limiting (default: 15 minutes)
        /// </summary>
        public int WindowMinutes { get; set; } = 15;

        /// <summary>
        /// Whether to apply rate limiting (default: true)
        /// </summary>
        public bool EnableRateLimit { get; set; } = true;

        public RateLimitedAntiForgeryAttribute(ILogger<ValidateAntiForgeryTokenAttribute> logger, IAntiforgery antiforgery)
            : base(logger, antiforgery)
        {
        }

        public new async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var clientIp = GetClientIpAddress(context.HttpContext);

            // Check rate limit before validation
            if (EnableRateLimit && IsRateLimited(clientIp))
            {
                context.Result = new JsonResult(new
                {
                    success = false,
                    error = "RATE_LIMITED",
                    message = "Too many failed requests. Please try again later.",
                    retryAfter = WindowMinutes * 60 // seconds
                })
                {
                    StatusCode = 429
                };

                context.HttpContext.Response.Headers.Add("Retry-After", (WindowMinutes * 60).ToString());
                return;
            }

            try
            {
                // Call base validation
                await base.OnActionExecutionAsync(context, next);
            }
            catch
            {
                // Track failed validation if rate limiting is enabled
                if (EnableRateLimit)
                {
                    TrackFailedRequest(clientIp);
                }
                throw;
            }
        }

        /// <summary>
        /// Checks if the IP address is rate limited
        /// </summary>
        private bool IsRateLimited(string ipAddress)
        {
            lock (_lock)
            {
                if (!_requestTracker.TryGetValue(ipAddress, out var requests))
                {
                    return false;
                }

                var cutoffTime = DateTime.UtcNow.AddMinutes(-WindowMinutes);
                requests.RemoveAll(r => r < cutoffTime);

                return requests.Count >= MaxFailuresPerWindow;
            }
        }

        /// <summary>
        /// Tracks a failed request for rate limiting
        /// </summary>
        private void TrackFailedRequest(string ipAddress)
        {
            lock (_lock)
            {
                if (!_requestTracker.TryGetValue(ipAddress, out var requests))
                {
                    requests = new List<DateTime>();
                    _requestTracker[ipAddress] = requests;
                }

                requests.Add(DateTime.UtcNow);

                // Clean up old entries
                var cutoffTime = DateTime.UtcNow.AddMinutes(-WindowMinutes);
                requests.RemoveAll(r => r < cutoffTime);

                // Clean up empty entries
                if (!requests.Any())
                {
                    _requestTracker.Remove(ipAddress);
                }
            }
        }

        /// <summary>
        /// Gets the client IP address from the request
        /// </summary>
        private static string GetClientIpAddress(HttpContext context)
        {
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',')[0].Trim();
            }

            var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp))
            {
                return realIp;
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }
}