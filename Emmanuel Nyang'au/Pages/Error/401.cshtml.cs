using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http.Extensions;
using System.Diagnostics;

namespace PortfolioSite.Pages.Error;

/// <summary>
/// Page model for 401 Unauthorized error page
/// </summary>
public class _401Model : PageModel
{
    private readonly ILogger<_401Model> _logger;

    public _401Model(ILogger<_401Model> logger)
    {
        _logger = logger;
    }

    public string? RequestId { get; set; }
    public string? RequestedUrl { get; set; }
    public string? ReferrerUrl { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public void OnGet()
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        RequestedUrl = HttpContext.Request.GetDisplayUrl();
        ReferrerUrl = HttpContext.Request.Headers.Referer.FirstOrDefault();

        _logger.LogWarning("401 Unauthorized: {RequestedUrl} | Referrer: {ReferrerUrl} | Request ID: {RequestId}",
            RequestedUrl, ReferrerUrl, RequestId);

        Response.StatusCode = 401;
    }
}
