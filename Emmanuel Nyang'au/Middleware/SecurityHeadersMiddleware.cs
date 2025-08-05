using Microsoft.Extensions.Options;
using PortfolioSite.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PortfolioSite.Middleware;

/// <summary>
/// Middleware to add security headers to HTTP responses
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityHeadersMiddleware> _logger;
    private readonly IConfiguration _configuration;

    public SecurityHeadersMiddleware(RequestDelegate next, ILogger<SecurityHeadersMiddleware> logger, IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Add security headers
        AddSecurityHeaders(context);

        await _next(context);
    }

    private void AddSecurityHeaders(HttpContext context)
    {
        var headers = context.Response.Headers;
        var request = context.Request;
        var securityConfig = _configuration.GetSection("Security");

        try
        {
            // X-Frame-Options - Prevent clickjacking
            if (!headers.ContainsKey("X-Frame-Options"))
            {
                headers.Append("X-Frame-Options", "DENY");
            }

            // X-Content-Type-Options - Prevent MIME type sniffing
            if (!headers.ContainsKey("X-Content-Type-Options"))
            {
                headers.Append("X-Content-Type-Options", "nosniff");
            }

            // X-XSS-Protection - Enable XSS filtering
            if (!headers.ContainsKey("X-XSS-Protection"))
            {
                headers.Append("X-XSS-Protection", "1; mode=block");
            }

            // Referrer-Policy - Control referrer information
            if (!headers.ContainsKey("Referrer-Policy"))
            {
                headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
            }

            // Permissions-Policy - Control browser features
            if (!headers.ContainsKey("Permissions-Policy"))
            {
                headers.Append("Permissions-Policy",
                    "geolocation=(), microphone=(), camera=(), fullscreen=(self), payment=()");
            }

            // Content-Security-Policy
            var cspConfig = securityConfig.GetSection("ContentSecurityPolicy");
            if (cspConfig.Exists() && !headers.ContainsKey("Content-Security-Policy"))
            {
                var csp = BuildContentSecurityPolicy(cspConfig);
                if (!string.IsNullOrEmpty(csp))
                {
                    headers.Append("Content-Security-Policy", csp);
                }
            }

            // Strict-Transport-Security (only add for HTTPS)
            if (request.IsHttps && !headers.ContainsKey("Strict-Transport-Security"))
            {
                headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains; preload");
            }

            // X-Powered-By - Remove server information
            headers.Remove("X-Powered-By");
            headers.Remove("Server");

            // Add custom security header for portfolio site
            if (!headers.ContainsKey("X-Portfolio-Security"))
            {
                headers.Append("X-Portfolio-Security", "enabled");
            }

            _logger.LogDebug("Security headers added to response for {Path}", request.Path);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to add some security headers for {Path}", request.Path);
        }
    }

    private string BuildContentSecurityPolicy(IConfigurationSection cspConfig)
    {
        try
        {
            var cspParts = new List<string>();

            var directives = new[]
            {
                "default-src", "script-src", "style-src", "img-src",
                "font-src", "connect-src", "frame-src", "object-src",
                "media-src", "child-src", "worker-src", "manifest-src"
            };

            foreach (var directive in directives)
            {
                var value = cspConfig[directive];
                if (!string.IsNullOrEmpty(value))
                {
                    cspParts.Add($"{directive} {value}");
                }
            }

            return string.Join("; ", cspParts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to build Content Security Policy");
            return string.Empty;
        }
    }
}