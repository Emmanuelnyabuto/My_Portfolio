using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PortfolioSite.Configuration;
using System.Collections.Concurrent;

namespace PortfolioSite.Filters
{
    /// <summary>
    /// Rate limiting filter to prevent abuse and ensure fair usage
    /// </summary>
    public class RateLimitingFilter : IAsyncActionFilter
    {
        private readonly IMemoryCache _cache;
        private readonly SecurityConfig _securityConfig;
        private readonly ILogger<RateLimitingFilter> _logger;
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _semaphores = new();

        public RateLimitingFilter(IMemoryCache cache, IOptions<SecurityConfig> securityConfig, ILogger<RateLimitingFilter> logger)
        {
            _cache = cache;
            _securityConfig = securityConfig.Value;
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (_securityConfig.RateLimit?.Enabled != true)
            {
                await next();
                return;
            }

            var clientId = GetClientIdentifier(context.HttpContext);
            var endpoint = GetEndpointIdentifier(context.HttpContext);
            var rateLimitKey = $"rate_limit_{clientId}_{endpoint}";

            // Check if client is whitelisted
            if (IsWhitelisted(clientId))
            {
                await next();
                return;
            }

            // Check if client is blacklisted
            if (IsBlacklisted(clientId))
            {
                await HandleRateLimitExceeded(context, "IP address is blocked", TimeSpan.FromHours(24));
                return;
            }

            // Get or create semaphore for this client to prevent race conditions
            var semaphore = _semaphores.GetOrAdd(rateLimitKey, _ => new SemaphoreSlim(1, 1));

            await semaphore.WaitAsync(TimeSpan.FromSeconds(5));
            try
            {
                // Check rate limits
                var rateLimitResult = await CheckRateLimitAsync(rateLimitKey, clientId);

                if (!rateLimitResult.IsAllowed)
                {
                    await HandleRateLimitExceeded(context, rateLimitResult.Message, rateLimitResult.RetryAfter);
                    return;
                }

                // Execute the action
                await next();

                // Log successful request
                LogRequest(context.HttpContext, clientId, true);
            }
            finally
            {
                semaphore.Release();
            }
        }

        /// <summary>
        /// Checks if the current request exceeds rate limits
        /// </summary>
        private async Task<RateLimitResult> CheckRateLimitAsync(string rateLimitKey, string clientId)
        {
            var config = _securityConfig.RateLimit!;
            var now = DateTime.UtcNow;

            // Check per-minute limit
            var minuteKey = $"{rateLimitKey}_minute_{now:yyyyMMddHHmm}";
            var minuteCount = _cache.GetOrCreate(minuteKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                return 0;
            });

            if (minuteCount >= config.RequestsPerMinute)
            {
                return new RateLimitResult
                {
                    IsAllowed = false,
                    Message = "Too many requests per minute",
                    RetryAfter = TimeSpan.FromSeconds(60 - now.Second)
                };
            }

            // Check per-hour limit
            var hourKey = $"{rateLimitKey}_hour_{now:yyyyMMddHH}";
            var hourCount = _cache.GetOrCreate(hourKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return 0;
            });

            if (hourCount >= config.RequestsPerHour)
            {
                return new RateLimitResult
                {
                    IsAllowed = false,
                    Message = "Too many requests per hour",
                    RetryAfter = TimeSpan.FromMinutes(60 - now.Minute)
                };
            }

            // Check per-day limit
            var dayKey = $"{rateLimitKey}_day_{now:yyyyMMdd}";
            var dayCount = _cache.GetOrCreate(dayKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1);
                return 0;
            });

            if (dayCount >= config.RequestsPerDay)
            {
                return new RateLimitResult
                {
                    IsAllowed = false,
                    Message = "Too many requests per day",
                    RetryAfter = TimeSpan.FromHours(24 - now.Hour)
                };
            }

            // Increment counters
            _cache.Set(minuteKey, minuteCount + 1, TimeSpan.FromMinutes(1));
            _cache.Set(hourKey, hourCount + 1, TimeSpan.FromHours(1));
            _cache.Set(dayKey, dayCount + 1, TimeSpan.FromDays(1));

            return new RateLimitResult { IsAllowed = true };
        }

        /// <summary>
        /// Handles rate limit exceeded scenarios
        /// </summary>
        private async Task HandleRateLimitExceeded(ActionExecutingContext context, string message, TimeSpan retryAfter)
        {
            var clientId = GetClientIdentifier(context.HttpContext);
            var endpoint = GetEndpointIdentifier(context.HttpContext);

            _logger.LogWarning("Rate limit exceeded for client {ClientId} on endpoint {Endpoint}: {Message}",
                clientId, endpoint, message);

            // Add rate limit headers
            var response = context.HttpContext.Response;
            response.Headers.Add("X-RateLimit-Limit", _securityConfig.RateLimit!.RequestsPerMinute.ToString());
            response.Headers.Add("X-RateLimit-Remaining", "0");
            response.Headers.Add("X-RateLimit-Reset", DateTimeOffset.UtcNow.Add(retryAfter).ToUnixTimeSeconds().ToString());
            response.Headers.Add("Retry-After", ((int)retryAfter.TotalSeconds).ToString());

            // Determine response format
            if (IsApiRequest(context.HttpContext.Request))
            {
                context.Result = new JsonResult(new
                {
                    error = "RATE_LIMIT_EXCEEDED",
                    message = message,
                    retryAfter = (int)retryAfter.TotalSeconds,
                    timestamp = DateTimeOffset.UtcNow
                })
                {
                    StatusCode = 429
                };
            }
            else
            {
                context.Result = new ViewResult
                {
                    ViewName = "RateLimitExceeded",
                    StatusCode = 429,
                    ViewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary(
                        new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(),
                        new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary())
                    {
                        ["Message"] = message,
                        ["RetryAfter"] = retryAfter
                    }
                };
            }

            await Task.CompletedTask;
        }

        /// <summary>
        /// Gets a unique identifier for the client (IP-based with fallbacks)
        /// </summary>
        private string GetClientIdentifier(HttpContext context)
        {
            // Try to get the real IP address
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

            // Fall back to connection IP
            var remoteIp = context.Connection.RemoteIpAddress?.ToString();
            if (!string.IsNullOrEmpty(remoteIp))
            {
                return remoteIp;
            }

            // Last resort - use a combination of headers (less reliable)
            var userAgent = context.Request.Headers.UserAgent.FirstOrDefault() ?? "unknown";
            var accept = context.Request.Headers.Accept.FirstOrDefault() ?? "unknown";
            return $"fallback_{userAgent.GetHashCode()}_{accept.GetHashCode()}";
        }

        /// <summary>
        /// Gets an identifier for the endpoint being accessed
        /// </summary>
        private string GetEndpointIdentifier(HttpContext context)
        {
            var path = context.Request.Path.Value ?? "/";
            var method = context.Request.Method;

            // Group similar endpoints together (e.g., different project IDs)
            path = System.Text.RegularExpressions.Regex.Replace(path, @"/\d+(/|$)", "/{id}$1");

            return $"{method}:{path}";
        }

        /// <summary>
        /// Checks if the client is whitelisted
        /// </summary>
        private bool IsWhitelisted(string clientId)
        {
            return _securityConfig.RateLimit?.WhitelistIPs?.Contains(clientId, StringComparer.OrdinalIgnoreCase) == true;
        }

        /// <summary>
        /// Checks if the client is blacklisted
        /// </summary>
        private bool IsBlacklisted(string clientId)
        {
            return _securityConfig.RateLimit?.BlacklistIPs?.Contains(clientId, StringComparer.OrdinalIgnoreCase) == true;
        }

        /// <summary>
        /// Checks if the request is an API request
        /// </summary>
        private static bool IsApiRequest(HttpRequest request)
        {
            return request.Path.StartsWithSegments("/api") ||
                   request.Headers.Accept.Any(h => h?.Contains("application/json") == true);
        }

        /// <summary>
        /// Logs request information for monitoring
        /// </summary>
        private void LogRequest(HttpContext context, string clientId, bool allowed)
        {
            var endpoint = GetEndpointIdentifier(context);
            var logLevel = allowed ? LogLevel.Debug : LogLevel.Warning;

            _logger.Log(logLevel, "Request from {ClientId} to {Endpoint} - {Status}",
                clientId, endpoint, allowed ? "Allowed" : "Blocked");
        }
    }

    /// <summary>
    /// Result of rate limit check
    /// </summary>
    public class RateLimitResult
    {
        public bool IsAllowed { get; set; }
        public string Message { get; set; } = string.Empty;
        public TimeSpan RetryAfter { get; set; }
    }

    /// <summary>
    /// Attribute to apply rate limiting to controllers or actions
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RateLimitAttribute : ServiceFilterAttribute
    {
        public RateLimitAttribute() : base(typeof(RateLimitingFilter))
        {
        }
    }

    /// <summary>
    /// Specialized rate limiting for contact form submissions
    /// </summary>
    public class ContactFormRateLimitFilter : IAsyncActionFilter
    {
        private readonly IMemoryCache _cache;
        private readonly ContactConfig _contactConfig;
        private readonly ILogger<ContactFormRateLimitFilter> _logger;

        public ContactFormRateLimitFilter(
            IMemoryCache cache,
            IOptions<ContactConfig> contactConfig,
            ILogger<ContactFormRateLimitFilter> logger)
        {
            _cache = cache;
            _contactConfig = contactConfig.Value;
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var clientId = GetClientIdentifier(context.HttpContext);
            var rateLimitKey = $"contact_form_{clientId}";

            // Check contact form specific rate limit
            var hourlyCount = _cache.GetOrCreate($"{rateLimitKey}_hour_{DateTime.UtcNow:yyyyMMddHH}", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return 0;
            });

            var maxSubmissions = _contactConfig.RateLimitPerHour;
            if (hourlyCount >= maxSubmissions)
            {
                _logger.LogWarning("Contact form rate limit exceeded for client {ClientId}", clientId);

                context.Result = new JsonResult(new
                {
                    success = false,
                    error = "RATE_LIMIT_EXCEEDED",
                    message = $"You have exceeded the maximum number of contact form submissions ({maxSubmissions}) per hour. Please try again later.",
                    retryAfter = 3600 - DateTime.UtcNow.Minute * 60 - DateTime.UtcNow.Second
                })
                {
                    StatusCode = 429
                };

                context.HttpContext.Response.Headers.Add("Retry-After", "3600");
                return;
            }

            // Execute the action
            await next();

            // If the action was successful, increment the counter
            if (context.Result is JsonResult jsonResult)
            {
                var resultValue = jsonResult.Value;
                if (resultValue != null)
                {
                    var successProperty = resultValue.GetType().GetProperty("success");
                    if (successProperty?.GetValue(resultValue) is true)
                    {
                        _cache.Set($"{rateLimitKey}_hour_{DateTime.UtcNow:yyyyMMddHH}",
                                  hourlyCount + 1, TimeSpan.FromHours(1));
                    }
                }
            }
        }

        private string GetClientIdentifier(HttpContext context)
        {
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',')[0].Trim();
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
    }
}