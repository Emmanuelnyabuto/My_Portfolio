using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using PortfolioSite.Configuration;

namespace PortfolioSite.Filters
{
    /// <summary>
    /// Filter to add security headers to responses
    /// </summary>
    public class SecurityHeadersFilter : IResultFilter
    {
        private readonly SecurityConfig _securityConfig;
        private readonly ILogger<SecurityHeadersFilter> _logger;

        public SecurityHeadersFilter(IOptions<SecurityConfig> securityConfig, ILogger<SecurityHeadersFilter> logger)
        {
            _securityConfig = securityConfig.Value;
            _logger = logger;
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            var response = context.HttpContext.Response;

            try
            {
                // Content Security Policy
                if (_securityConfig.ContentSecurityPolicy?.Enabled == true)
                {
                    AddContentSecurityPolicyHeaders(response);
                }

                // X-Frame-Options
                if (!response.Headers.ContainsKey("X-Frame-Options"))
                {
                    response.Headers.Add("X-Frame-Options", "DENY");
                }

                // X-Content-Type-Options
                if (!response.Headers.ContainsKey("X-Content-Type-Options"))
                {
                    response.Headers.Add("X-Content-Type-Options", "nosniff");
                }

                // X-XSS-Protection
                if (!response.Headers.ContainsKey("X-XSS-Protection"))
                {
                    response.Headers.Add("X-XSS-Protection", "1; mode=block");
                }

                // Referrer Policy
                if (!response.Headers.ContainsKey("Referrer-Policy"))
                {
                    response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
                }

                // Permissions Policy (formerly Feature Policy)
                if (!response.Headers.ContainsKey("Permissions-Policy"))
                {
                    var permissionsPolicy = "geolocation=(), microphone=(), camera=(), payment=(), usb=()";
                    response.Headers.Add("Permissions-Policy", permissionsPolicy);
                }

                // Cross-Origin Embedder Policy
                if (!response.Headers.ContainsKey("Cross-Origin-Embedder-Policy"))
                {
                    response.Headers.Add("Cross-Origin-Embedder-Policy", "require-corp");
                }

                // Cross-Origin Opener Policy
                if (!response.Headers.ContainsKey("Cross-Origin-Opener-Policy"))
                {
                    response.Headers.Add("Cross-Origin-Opener-Policy", "same-origin");
                }

                // Cross-Origin Resource Policy
                if (!response.Headers.ContainsKey("Cross-Origin-Resource-Policy"))
                {
                    response.Headers.Add("Cross-Origin-Resource-Policy", "same-origin");
                }

                // Remove server information
                response.Headers.Remove("Server");
                response.Headers.Remove("X-Powered-By");
                response.Headers.Remove("X-AspNet-Version");
                response.Headers.Remove("X-AspNetMvc-Version");

                // Add custom security headers
                if (!response.Headers.ContainsKey("X-Security-Headers"))
                {
                    response.Headers.Add("X-Security-Headers", "applied");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to apply security headers");
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            // No action needed after result execution
        }

        /// <summary>
        /// Adds Content Security Policy headers based on configuration
        /// </summary>
        private void AddContentSecurityPolicyHeaders(HttpResponse response)
        {
            var csp = _securityConfig.ContentSecurityPolicy;
            if (csp == null) return;

            var policies = new List<string>();

            if (!string.IsNullOrEmpty(csp.DefaultSrc))
                policies.Add($"default-src {csp.DefaultSrc}");

            if (!string.IsNullOrEmpty(csp.ScriptSrc))
                policies.Add($"script-src {csp.ScriptSrc}");

            if (!string.IsNullOrEmpty(csp.StyleSrc))
                policies.Add($"style-src {csp.StyleSrc}");

            if (!string.IsNullOrEmpty(csp.ImgSrc))
                policies.Add($"img-src {csp.ImgSrc}");

            if (!string.IsNullOrEmpty(csp.FontSrc))
                policies.Add($"font-src {csp.FontSrc}");

            if (!string.IsNullOrEmpty(csp.ConnectSrc))
                policies.Add($"connect-src {csp.ConnectSrc}");

            if (!string.IsNullOrEmpty(csp.FrameSrc))
                policies.Add($"frame-src {csp.FrameSrc}");

            if (!string.IsNullOrEmpty(csp.ObjectSrc))
                policies.Add($"object-src {csp.ObjectSrc}");

            if (!string.IsNullOrEmpty(csp.BaseUri))
                policies.Add($"base-uri {csp.BaseUri}");

            if (!string.IsNullOrEmpty(csp.FormAction))
                policies.Add($"form-action {csp.FormAction}");

            if (csp.UpgradeInsecureRequests)
                policies.Add("upgrade-insecure-requests");

            if (policies.Any())
            {
                var cspHeader = string.Join("; ", policies);

                if (!response.Headers.ContainsKey("Content-Security-Policy"))
                {
                    response.Headers.Add("Content-Security-Policy", cspHeader);
                }

                // Also add report-only header for testing
                if (!response.Headers.ContainsKey("Content-Security-Policy-Report-Only"))
                {
                    response.Headers.Add("Content-Security-Policy-Report-Only", cspHeader);
                }
            }
        }
    }

    /// <summary>
    /// Attribute to apply security headers filter
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SecurityHeadersAttribute : ServiceFilterAttribute
    {
        public SecurityHeadersAttribute() : base(typeof(SecurityHeadersFilter))
        {
        }
    }

    /// <summary>
    /// Filter for API-specific security headers
    /// </summary>
    public class ApiSecurityHeadersFilter : IResultFilter
    {
        private readonly ILogger<ApiSecurityHeadersFilter> _logger;

        public ApiSecurityHeadersFilter(ILogger<ApiSecurityHeadersFilter> logger)
        {
            _logger = logger;
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            var response = context.HttpContext.Response;

            try
            {
                // API-specific headers
                if (!response.Headers.ContainsKey("X-Content-Type-Options"))
                {
                    response.Headers.Add("X-Content-Type-Options", "nosniff");
                }

                if (!response.Headers.ContainsKey("X-Frame-Options"))
                {
                    response.Headers.Add("X-Frame-Options", "DENY");
                }

                if (!response.Headers.ContainsKey("Cache-Control"))
                {
                    response.Headers.Add("Cache-Control", "no-cache, no-store, must-revalidate");
                }

                if (!response.Headers.ContainsKey("Pragma"))
                {
                    response.Headers.Add("Pragma", "no-cache");
                }

                if (!response.Headers.ContainsKey("Expires"))
                {
                    response.Headers.Add("Expires", "0");
                }

                // Remove sensitive headers
                response.Headers.Remove("Server");
                response.Headers.Remove("X-Powered-By");
                response.Headers.Remove("X-AspNet-Version");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to apply API security headers");
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            // No action needed
        }
    }

    /// <summary>
    /// Filter to add CORS headers for API endpoints
    /// </summary>
    public class CorsHeadersFilter : IResultFilter
    {
        private readonly SecurityConfig _securityConfig;
        private readonly ILogger<CorsHeadersFilter> _logger;

        public CorsHeadersFilter(IOptions<SecurityConfig> securityConfig, ILogger<CorsHeadersFilter> logger)
        {
            _securityConfig = securityConfig.Value;
            _logger = logger;
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            var response = context.HttpContext.Response;
            var request = context.HttpContext.Request;

            if (_securityConfig.Cors?.Enabled != true)
                return;

            try
            {
                var corsConfig = _securityConfig.Cors;

                // Handle preflight requests
                if (request.Method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
                {
                    response.Headers.Add("Access-Control-Allow-Methods",
                        string.Join(", ", corsConfig.AllowedMethods ?? new List<string> { "GET", "POST" }));

                    response.Headers.Add("Access-Control-Allow-Headers",
                        string.Join(", ", corsConfig.AllowedHeaders ?? new List<string> { "Content-Type", "Authorization" }));

                    response.Headers.Add("Access-Control-Max-Age", "86400"); // 24 hours
                }

                // Add CORS headers for actual requests
                var origin = request.Headers["Origin"].FirstOrDefault();
                if (!string.IsNullOrEmpty(origin) && IsOriginAllowed(origin, corsConfig))
                {
                    response.Headers.Add("Access-Control-Allow-Origin", origin);
                }

                if (corsConfig.AllowCredentials)
                {
                    response.Headers.Add("Access-Control-Allow-Credentials", "true");
                }

                // Expose specific headers if needed
                var exposeHeaders = new[] { "Content-Length", "Content-Type", "X-Total-Count" };
                response.Headers.Add("Access-Control-Expose-Headers", string.Join(", ", exposeHeaders));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to apply CORS headers");
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            // No action needed
        }

        /// <summary>
        /// Checks if the origin is allowed based on CORS configuration
        /// </summary>
        private bool IsOriginAllowed(string origin, CorsConfig corsConfig)
        {
            if (corsConfig.AllowedOrigins == null || !corsConfig.AllowedOrigins.Any())
                return false;

            return corsConfig.AllowedOrigins.Contains("*") ||
                   corsConfig.AllowedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase);
        }
    }

    /// <summary>
    /// Filter to add performance and caching headers
    /// </summary>
    public class PerformanceHeadersFilter : IResultFilter
    {
        private readonly PerformanceConfig _performanceConfig;
        private readonly ILogger<PerformanceHeadersFilter> _logger;

        public PerformanceHeadersFilter(IOptions<PerformanceConfig> performanceConfig, ILogger<PerformanceHeadersFilter> logger)
        {
            _performanceConfig = performanceConfig.Value;
            _logger = logger;
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            var response = context.HttpContext.Response;
            var request = context.HttpContext.Request;

            try
            {
                // Add ETag for static resources
                if (IsStaticResource(request.Path) && _performanceConfig.StaticFiles?.EnableETag == true)
                {
                    AddETagHeader(response, request);
                }

                // Add cache headers based on content type
                AddCacheHeaders(response, request);

                // Add compression hints
                if (_performanceConfig.Compression?.Enabled == true)
                {
                    AddCompressionHeaders(response);
                }

                // Add performance monitoring headers
                response.Headers.Add("X-Response-Time", DateTimeOffset.UtcNow.ToString("O"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to apply performance headers");
            }
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            var response = context.HttpContext.Response;

            try
            {
                // Add final performance headers
                if (response.Headers.TryGetValue("X-Response-Time", out var startTimeValues))
                {
                    if (DateTimeOffset.TryParse(startTimeValues.FirstOrDefault(), out var startTime))
                    {
                        var duration = DateTimeOffset.UtcNow - startTime;
                        response.Headers.Remove("X-Response-Time");
                        response.Headers.Add("X-Response-Time-Ms", duration.TotalMilliseconds.ToString("F2"));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to finalize performance headers");
            }
        }

        /// <summary>
        /// Checks if the request is for a static resource
        /// </summary>
        private bool IsStaticResource(PathString path)
        {
            var staticExtensions = new[] { ".css", ".js", ".png", ".jpg", ".jpeg", ".gif", ".ico", ".svg", ".woff", ".woff2", ".ttf", ".eot" };
            return staticExtensions.Any(ext => path.Value?.EndsWith(ext, StringComparison.OrdinalIgnoreCase) == true);
        }

        /// <summary>
        /// Adds ETag header for static resources
        /// </summary>
        private void AddETagHeader(HttpResponse response, HttpRequest request)
        {
            if (_performanceConfig.StaticFiles?.EnableETag == true)
            {
                var etag = GenerateETag(request.Path);
                response.Headers.Add("ETag", etag);
            }
        }

        /// <summary>
        /// Adds appropriate cache headers based on request type
        /// </summary>
        private void AddCacheHeaders(HttpResponse response, HttpRequest request)
        {
            if (IsStaticResource(request.Path))
            {
                // Static resources - long cache
                var maxAge = _performanceConfig.StaticFiles?.CacheDurationInDays ?? 30;
                response.Headers.Add("Cache-Control", $"public, max-age={maxAge * 24 * 60 * 60}, immutable");

                if (_performanceConfig.StaticFiles?.EnableLastModified == true)
                {
                    response.Headers.Add("Last-Modified", DateTime.UtcNow.ToString("R"));
                }
            }
            else if (request.Path.StartsWithSegments("/api"))
            {
                // API responses - short cache or no cache
                var maxAge = _performanceConfig.Caching?.ApiCacheDurationInMinutes ?? 0;
                if (maxAge > 0)
                {
                    response.Headers.Add("Cache-Control", $"public, max-age={maxAge * 60}");
                }
                else
                {
                    response.Headers.Add("Cache-Control", "no-cache, no-store, must-revalidate");
                }
            }
            else
            {
                // Regular pages - moderate cache
                var maxAge = _performanceConfig.Caching?.DefaultCacheDurationInMinutes ?? 60;
                response.Headers.Add("Cache-Control", $"public, max-age={maxAge * 60}");
            }
        }

        /// <summary>
        /// Adds compression-related headers
        /// </summary>
        private void AddCompressionHeaders(HttpResponse response)
        {
            // Vary header to indicate compression varies by Accept-Encoding
            if (!response.Headers.ContainsKey("Vary"))
            {
                response.Headers.Add("Vary", "Accept-Encoding");
            }
        }

        /// <summary>
        /// Generates a simple ETag based on the path and current time
        /// </summary>
        private string GenerateETag(PathString path)
        {
            var content = $"{path}-{DateTime.UtcNow:yyyyMMdd}";
            var hash = System.Security.Cryptography.MD5.HashData(System.Text.Encoding.UTF8.GetBytes(content));
            return $"\"{Convert.ToHexString(hash).ToLowerInvariant()}\"";
        }
    }
}