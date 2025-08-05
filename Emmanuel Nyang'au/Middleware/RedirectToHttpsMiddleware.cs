using System;
using System.Linq;
using System.Threading.Tasks;

namespace PortfolioSite.Middleware;

/// <summary>
/// Custom HTTPS redirection middleware with additional features
/// </summary>
public class RedirectToHttpsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RedirectToHttpsMiddleware> _logger;
    private readonly IConfiguration _configuration;

    public RedirectToHttpsMiddleware(
        RequestDelegate next,
        ILogger<RedirectToHttpsMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var response = context.Response;

        // Check if HTTPS redirection is enabled
        var requireHttps = _configuration.GetValue<bool>("Security:RequireHttps", true);

        if (!requireHttps)
        {
            await _next(context);
            return;
        }

        // Skip redirection for certain paths or in development
        if (ShouldSkipRedirection(context))
        {
            await _next(context);
            return;
        }

        // Check if request is already HTTPS
        if (request.IsHttps)
        {
            await _next(context);
            return;
        }

        // Check for forwarded headers (for load balancers/proxies)
        if (IsHttpsFromProxy(request))
        {
            await _next(context);
            return;
        }

        // Perform HTTPS redirection
        await RedirectToHttps(context);
    }

    private bool ShouldSkipRedirection(HttpContext context)
    {
        var request = context.Request;
        var path = request.Path.Value?.ToLowerInvariant() ?? "";

        // Skip for health check endpoints
        if (path.StartsWith("/health") || path.StartsWith("/ping"))
        {
            return true;
        }

        // Skip for certain file types that might be accessed directly
        var skipExtensions = new[] { ".txt", ".xml", ".json" };
        if (skipExtensions.Any(ext => path.EndsWith(ext)))
        {
            return true;
        }

        // Skip for localhost development
        var host = request.Host.Host.ToLowerInvariant();
        if (host == "localhost" || host == "127.0.0.1" || host == "::1")
        {
            var environment = _configuration.GetValue<string>("ASPNETCORE_ENVIRONMENT");
            if (environment?.Equals("Development", StringComparison.OrdinalIgnoreCase) == true)
            {
                return true;
            }
        }

        // Skip for specific user agents (like monitoring tools)
        var userAgent = request.Headers.UserAgent.ToString().ToLowerInvariant();
        var skipUserAgents = new[] { "kube-probe", "elb-healthchecker", "googlebot" };
        if (skipUserAgents.Any(agent => userAgent.Contains(agent)))
        {
            return true;
        }

        return false;
    }

    private static bool IsHttpsFromProxy(HttpRequest request)
    {
        // Check various forwarded headers that indicate HTTPS
        var forwardedProto = request.Headers["X-Forwarded-Proto"].FirstOrDefault();
        if (string.Equals(forwardedProto, "https", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var forwardedScheme = request.Headers["X-Forwarded-Scheme"].FirstOrDefault();
        if (string.Equals(forwardedScheme, "https", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var originalProto = request.Headers["X-Original-Proto"].FirstOrDefault();
        if (string.Equals(originalProto, "https", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // Check for CloudFlare
        var cfVisitor = request.Headers["CF-Visitor"].FirstOrDefault();
        if (!string.IsNullOrEmpty(cfVisitor) && cfVisitor.Contains("https"))
        {
            return true;
        }

        // Check for AWS ELB
        var forwarded = request.Headers["X-Forwarded-For"].FirstOrDefault();
        var forwardedPort = request.Headers["X-Forwarded-Port"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwarded) && forwardedPort == "443")
        {
            return true;
        }

        return false;
    }

    private async Task RedirectToHttps(HttpContext context)
    {
        var request = context.Request;
        var response = context.Response;

        try
        {
            // Build HTTPS URL
            var httpsUrl = BuildHttpsUrl(request);

            if (string.IsNullOrEmpty(httpsUrl))
            {
                _logger.LogWarning("Could not build HTTPS URL for redirection from {OriginalUrl}", GetOriginalUrl(request));
                await _next(context);
                return;
            }

            // Log the redirection
            _logger.LogInformation("Redirecting HTTP request to HTTPS: {HttpUrl} -> {HttpsUrl}",
                GetOriginalUrl(request), httpsUrl);

            // Set redirect response
            response.StatusCode = GetRedirectStatusCode(request);
            response.Headers.Location = httpsUrl;

            // Add security headers
            response.Headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains; preload");

            // For non-GET requests, use 307 to preserve method and body
            if (request.Method != "GET" && request.Method != "HEAD")
            {
                response.StatusCode = 307; // Temporary Redirect (preserves method)
            }

            // Write minimal response body for SEO and user experience
            await WriteRedirectResponse(response, httpsUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during HTTPS redirection for {OriginalUrl}", GetOriginalUrl(request));

            // Continue with the original request if redirection fails
            await _next(context);
        }
    }

    private string BuildHttpsUrl(HttpRequest request)
    {
        try
        {
            var host = request.Host;

            // Use default HTTPS port if no port specified
            if (!host.Port.HasValue)
            {
                host = new HostString(host.Host, 443);
            }
            else if (host.Port == 80)
            {
                // Replace HTTP port with HTTPS port
                host = new HostString(host.Host, 443);
            }

            var httpsUrl = $"https://{host}{request.PathBase}{request.Path}{request.QueryString}";

            // Validate URL
            if (Uri.TryCreate(httpsUrl, UriKind.Absolute, out var uri) && uri.Scheme == "https")
            {
                return httpsUrl;
            }

            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to build HTTPS URL");
            return string.Empty;
        }
    }

    private static int GetRedirectStatusCode(HttpRequest request)
    {
        // Use 301 for GET/HEAD requests (permanent redirect, good for SEO)
        // Use 307 for other methods (temporary redirect, preserves method and body)
        return request.Method switch
        {
            "GET" or "HEAD" => 301,
            _ => 307
        };
    }

    private static string GetOriginalUrl(HttpRequest request)
    {
        return $"{request.Scheme}://{request.Host}{request.PathBase}{request.Path}{request.QueryString}";
    }

    private static async Task WriteRedirectResponse(HttpResponse response, string httpsUrl)
    {
        response.ContentType = "text/html; charset=utf-8";

        var html = $@"<!DOCTYPE html>
<html>
<head>
    <title>Redirecting to HTTPS</title>
    <meta http-equiv='refresh' content='0; url={httpsUrl}'>
    <meta name='robots' content='noindex, nofollow'>
    <style>
        body {{ font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; 
               margin: 0; padding: 2rem; background: #f8fafc; color: #334155; text-align: center; }}
        .container {{ max-width: 600px; margin: 2rem auto; background: white; 
                     padding: 2rem; border-radius: 8px; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }}
        .icon {{ font-size: 3rem; margin-bottom: 1rem; }}
        .message {{ font-size: 1.25rem; margin-bottom: 1rem; }}
        .link {{ display: inline-block; padding: 0.75rem 1.5rem; background: #3b82f6; 
                color: white; text-decoration: none; border-radius: 6px; margin-top: 1rem; }}
        .link:hover {{ background: #2563eb; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='icon'>🔒</div>
        <div class='message'>Redirecting to secure connection...</div>
        <p>If you are not automatically redirected, <a href='{httpsUrl}' class='link'>click here</a>.</p>
    </div>
    <script>
        // Immediate redirect for better user experience
        window.location.href = '{httpsUrl}';
    </script>
</body>
</html>";

        await response.WriteAsync(html);
    }
}