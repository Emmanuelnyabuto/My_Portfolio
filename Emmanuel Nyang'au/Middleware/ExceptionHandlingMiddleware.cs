using Microsoft.AspNetCore.Diagnostics;
using System;
using System.IO;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace PortfolioSite.Middleware;

/// <summary>
/// Global exception handling middleware for consistent error responses
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred while processing {Path}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        var request = context.Request;

        // Don't process if response has already started
        if (response.HasStarted)
        {
            _logger.LogWarning("Cannot handle exception - response has already started");
            return;
        }

        var errorResponse = new ErrorResponse();
        var statusCode = HttpStatusCode.InternalServerError;

        // Determine error type and appropriate response
        switch (exception)
        {
            case ArgumentException:
            case ArgumentNullException:
                statusCode = HttpStatusCode.BadRequest;
                errorResponse.Message = "Invalid request parameters";
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                errorResponse.Message = "Unauthorized access";
                break;

            case FileNotFoundException:
            case DirectoryNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                errorResponse.Message = "The requested resource was not found";
                break;

            case TimeoutException:
                statusCode = HttpStatusCode.RequestTimeout;
                errorResponse.Message = "Request timed out";
                break;

            case NotSupportedException:
                statusCode = HttpStatusCode.MethodNotAllowed;
                errorResponse.Message = "Operation not supported";
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                errorResponse.Message = "An internal server error occurred";
                break;
        }

        // Add error details in development
        if (_environment.IsDevelopment())
        {
            errorResponse.Details = exception.Message;
            errorResponse.StackTrace = exception.StackTrace;
        }

        // Set error properties
        errorResponse.StatusCode = (int)statusCode;
        errorResponse.Timestamp = DateTime.UtcNow;
        errorResponse.Path = request.Path.Value;
        errorResponse.Method = request.Method;
        errorResponse.TraceId = context.TraceIdentifier;

        // Handle different request types
        if (IsApiRequest(request))
        {
            await HandleApiException(context, errorResponse, statusCode);
        }
        else
        {
            await HandleWebException(context, errorResponse, statusCode);
        }
    }

    private static bool IsApiRequest(HttpRequest request)
    {
        return request.Path.StartsWithSegments("/api") ||
               request.Headers.Accept.Any(h => h?.Contains("application/json") == true) ||
               request.ContentType?.Contains("application/json") == true;
    }

    private async Task HandleApiException(HttpContext context, ErrorResponse errorResponse, HttpStatusCode statusCode)
    {
        var response = context.Response;
        response.ContentType = "application/json";
        response.StatusCode = (int)statusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment()
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse, options);
        await response.WriteAsync(jsonResponse);
    }

    private async Task HandleWebException(HttpContext context, ErrorResponse errorResponse, HttpStatusCode statusCode)
    {
        var response = context.Response;
        response.StatusCode = (int)statusCode;

        // Redirect to appropriate error page
        var errorPath = statusCode switch
        {
            HttpStatusCode.NotFound => "/Error/404",
            HttpStatusCode.Unauthorized => "/Error/401",
            HttpStatusCode.Forbidden => "/Error/403",
            HttpStatusCode.InternalServerError => "/Error/500",
            _ => "/Error"
        };

        // Store error details in TempData for error pages
        if (context.Features.Get<IExceptionHandlerFeature>() == null)
        {
            context.Features.Set<IExceptionHandlerFeature>(new ExceptionHandlerFeature
            {
                Error = new Exception(errorResponse.Message)
            });
        }

        // Store additional error info for error page
        context.Items["ErrorResponse"] = errorResponse;

        // Execute error page
        var originalPath = context.Request.Path;
        try
        {
            context.Request.Path = errorPath;
            await _next(context);
        }
        catch
        {
            // Fallback to simple error response if error page fails
            context.Request.Path = originalPath;
            response.ContentType = "text/html";
            await response.WriteAsync(GetFallbackErrorHtml(errorResponse));
        }
    }

    private string GetFallbackErrorHtml(ErrorResponse errorResponse)
    {
        var html = $@"
<!DOCTYPE html>
<html>
<head>
    <title>Error {errorResponse.StatusCode}</title>
    <meta name='viewport' content='width=device-width, initial-scale=1'>
    <style>
        body {{ font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; margin: 0; padding: 2rem; background: #f8fafc; color: #334155; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 2rem; border-radius: 8px; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }}
        .error-code {{ font-size: 3rem; font-weight: bold; color: #dc2626; margin-bottom: 1rem; }}
        .error-message {{ font-size: 1.25rem; margin-bottom: 1rem; }}
        .error-details {{ color: #64748b; font-size: 0.875rem; }}
        .back-link {{ display: inline-block; margin-top: 2rem; padding: 0.5rem 1rem; background: #3b82f6; color: white; text-decoration: none; border-radius: 4px; }}
        .back-link:hover {{ background: #2563eb; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='error-code'>{errorResponse.StatusCode}</div>
        <div class='error-message'>{errorResponse.Message}</div>
        {(_environment.IsDevelopment() && !string.IsNullOrEmpty(errorResponse.Details) ?
            $"<div class='error-details'>{errorResponse.Details}</div>" : "")}
        <a href='/' class='back-link'>Return to Homepage</a>
    </div>
</body>
</html>";
        return html;
    }
}

/// <summary>
/// Standardized error response model
/// </summary>
public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string? StackTrace { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Path { get; set; }
    public string? Method { get; set; }
    public string? TraceId { get; set; }
}

/// <summary>
/// Helper class for exception handler feature
/// </summary>
public class ExceptionHandlerFeature : IExceptionHandlerFeature
{
    public Exception Error { get; set; } = null!;
}