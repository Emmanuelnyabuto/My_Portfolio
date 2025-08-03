using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PortfolioSite.Configuration;

namespace PortfolioSite.Extensions
{
    /// <summary>
    /// Extension methods for IUrlHelper to generate application-specific URLs
    /// </summary>
    public static class UrlHelperExtensions
    {
        #region Project URLs

        /// <summary>
        /// Generates URL for project details page
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="projectSlug">Project slug</param>
        /// <returns>Project details URL</returns>
        public static string ProjectDetails(this IUrlHelper urlHelper, string projectSlug)
        {
            return urlHelper.Page("/Work/Detail", new { slug = projectSlug }) ?? string.Empty;
        }

        /// <summary>
        /// Generates URL for project case study page
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="projectSlug">Project slug</param>
        /// <returns>Case study URL</returns>
        public static string ProjectCaseStudy(this IUrlHelper urlHelper, string projectSlug)
        {
            return urlHelper.Page("/Work/CaseStudy", new { slug = projectSlug }) ?? string.Empty;
        }

        /// <summary>
        /// Generates URL for projects listing with optional filtering
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="category">Optional category filter</param>
        /// <param name="page">Page number</param>
        /// <returns>Projects listing URL</returns>
        public static string ProjectsList(this IUrlHelper urlHelper, string? category = null, int page = 1)
        {
            var routeValues = new Dictionary<string, object?>();

            if (!string.IsNullOrEmpty(category))
                routeValues.Add("category", category);

            if (page > 1)
                routeValues.Add("page", page);

            return urlHelper.Page("/Work/Index", routeValues) ?? string.Empty;
        }

        #endregion

        #region Asset URLs

        /// <summary>
        /// Generates URL for project images with CDN support
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="imagePath">Relative image path</param>
        /// <param name="cdnConfig">CDN configuration (optional)</param>
        /// <returns>Image URL</returns>
        public static string ProjectImage(this IUrlHelper urlHelper, string imagePath, CdnConfig? cdnConfig = null)
        {
            if (string.IsNullOrEmpty(imagePath))
                return string.Empty;

            // If CDN is configured and enabled, use CDN URL
            if (cdnConfig?.Enabled == true && !string.IsNullOrEmpty(cdnConfig.BaseUrl))
            {
                var cdnPath = imagePath.StartsWith('/') ? imagePath : $"/{imagePath}";
                return $"{cdnConfig.BaseUrl.TrimEnd('/')}{cdnPath}";
            }

            // Use local URL
            return urlHelper.Content($"~/{imagePath.TrimStart('/')}") ?? string.Empty;
        }

        /// <summary>
        /// Generates URL for optimized images with size parameters
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="imagePath">Image path</param>
        /// <param name="width">Desired width</param>
        /// <param name="height">Desired height (optional)</param>
        /// <param name="quality">Image quality (1-100)</param>
        /// <returns>Optimized image URL</returns>
        public static string OptimizedImage(this IUrlHelper urlHelper, string imagePath, int width, int? height = null, int quality = 80)
        {
            if (string.IsNullOrEmpty(imagePath))
                return string.Empty;

            var queryParams = new List<string>
            {
                $"w={width}",
                $"q={quality}"
            };

            if (height.HasValue)
                queryParams.Add($"h={height.Value}");

            var baseUrl = urlHelper.Content($"~/{imagePath.TrimStart('/')}") ?? string.Empty;
            return $"{baseUrl}?{string.Join("&", queryParams)}";
        }

        #endregion

        #region Social and Sharing URLs

        /// <summary>
        /// Generates social sharing URL for Twitter
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="text">Text to share</param>
        /// <param name="url">URL to share</param>
        /// <param name="hashtags">Hashtags (comma-separated)</param>
        /// <returns>Twitter share URL</returns>
        public static string TwitterShare(this IUrlHelper urlHelper, string text, string? url = null, string? hashtags = null)
        {
            var parameters = new List<string>
            {
                $"text={Uri.EscapeDataString(text)}"
            };

            if (!string.IsNullOrEmpty(url))
                parameters.Add($"url={Uri.EscapeDataString(url)}");

            if (!string.IsNullOrEmpty(hashtags))
                parameters.Add($"hashtags={Uri.EscapeDataString(hashtags)}");

            return $"https://twitter.com/intent/tweet?{string.Join("&", parameters)}";
        }

        /// <summary>
        /// Generates social sharing URL for LinkedIn
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="url">URL to share</param>
        /// <param name="title">Title of the content</param>
        /// <param name="summary">Summary of the content</param>
        /// <returns>LinkedIn share URL</returns>
        public static string LinkedInShare(this IUrlHelper urlHelper, string url, string? title = null, string? summary = null)
        {
            var parameters = new List<string>
            {
                $"url={Uri.EscapeDataString(url)}"
            };

            if (!string.IsNullOrEmpty(title))
                parameters.Add($"title={Uri.EscapeDataString(title)}");

            if (!string.IsNullOrEmpty(summary))
                parameters.Add($"summary={Uri.EscapeDataString(summary)}");

            return $"https://www.linkedin.com/sharing/share-offsite/?{string.Join("&", parameters)}";
        }

        /// <summary>
        /// Generates social sharing URL for Facebook
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="url">URL to share</param>
        /// <returns>Facebook share URL</returns>
        public static string FacebookShare(this IUrlHelper urlHelper, string url)
        {
            return $"https://www.facebook.com/sharer/sharer.php?u={Uri.EscapeDataString(url)}";
        }

        #endregion

        #region Contact and Communication URLs

        /// <summary>
        /// Generates mailto URL with pre-filled information
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="email">Recipient email</param>
        /// <param name="subject">Email subject</param>
        /// <param name="body">Email body</param>
        /// <returns>Mailto URL</returns>
        public static string MailTo(this IUrlHelper urlHelper, string email, string? subject = null, string? body = null)
        {
            var parameters = new List<string>();

            if (!string.IsNullOrEmpty(subject))
                parameters.Add($"subject={Uri.EscapeDataString(subject)}");

            if (!string.IsNullOrEmpty(body))
                parameters.Add($"body={Uri.EscapeDataString(body)}");

            var queryString = parameters.Any() ? $"?{string.Join("&", parameters)}" : string.Empty;
            return $"mailto:{email}{queryString}";
        }

        /// <summary>
        /// Generates phone call URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="phoneNumber">Phone number</param>
        /// <returns>Phone call URL</returns>
        public static string PhoneCall(this IUrlHelper urlHelper, string phoneNumber)
        {
            // Remove formatting for tel: URL
            var cleanPhone = System.Text.RegularExpressions.Regex.Replace(phoneNumber, @"[^\d\+]", "");
            return $"tel:{cleanPhone}";
        }

        /// <summary>
        /// Generates SMS URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="phoneNumber">Phone number</param>
        /// <param name="message">Pre-filled message</param>
        /// <returns>SMS URL</returns>
        public static string SmsMessage(this IUrlHelper urlHelper, string phoneNumber, string? message = null)
        {
            var cleanPhone = System.Text.RegularExpressions.Regex.Replace(phoneNumber, @"[^\d\+]", "");
            var url = $"sms:{cleanPhone}";

            if (!string.IsNullOrEmpty(message))
                url += $"?body={Uri.EscapeDataString(message)}";

            return url;
        }

        #endregion

        #region SEO and Canonical URLs

        /// <summary>
        /// Generates canonical URL for the current page
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="appSettings">Application settings</param>
        /// <returns>Canonical URL</returns>
        public static string Canonical(this IUrlHelper urlHelper, AppSettings appSettings)
        {
            var request = urlHelper.ActionContext.HttpContext.Request;
            var baseUrl = appSettings.Application.BaseUrl.TrimEnd('/');
            var path = request.Path.Value?.TrimStart('/') ?? string.Empty;

            return $"{baseUrl}/{path}";
        }

        /// <summary>
        /// Generates absolute URL from relative path
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="relativePath">Relative path</param>
        /// <param name="appSettings">Application settings</param>
        /// <returns>Absolute URL</returns>
        public static string AbsoluteUrl(this IUrlHelper urlHelper, string relativePath, AppSettings appSettings)
        {
            if (string.IsNullOrEmpty(relativePath))
                return appSettings.Application.BaseUrl.TrimEnd('/');

            var baseUrl = appSettings.Application.BaseUrl.TrimEnd('/');
            var path = relativePath.TrimStart('/');

            return $"{baseUrl}/{path}";
        }

        #endregion

        #region API URLs

        /// <summary>
        /// Generates API endpoint URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="endpoint">API endpoint</param>
        /// <param name="version">API version</param>
        /// <returns>API URL</returns>
        public static string ApiEndpoint(this IUrlHelper urlHelper, string endpoint, string version = "v1")
        {
            var baseUrl = urlHelper.Content("~/api") ?? string.Empty;
            return $"{baseUrl.TrimEnd('/')}/{version}/{endpoint.TrimStart('/')}";
        }

        #endregion

        #region Download and File URLs

        /// <summary>
        /// Generates URL for downloadable files
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="fileName">File name</param>
        /// <param name="downloadFolder">Download folder (default: downloads)</param>
        /// <returns>Download URL</returns>
        public static string DownloadFile(this IUrlHelper urlHelper, string fileName, string downloadFolder = "downloads")
        {
            return urlHelper.Content($"~/{downloadFolder}/{fileName}") ?? string.Empty;
        }

        /// <summary>
        /// Generates URL for resume download
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="ownerInfo">Owner information with resume path</param>
        /// <returns>Resume download URL</returns>
        public static string ResumeDownload(this IUrlHelper urlHelper, OwnerInfo ownerInfo)
        {
            if (string.IsNullOrEmpty(ownerInfo.Resume))
                return string.Empty;

            return urlHelper.Content($"~{ownerInfo.Resume}") ?? string.Empty;
        }

        #endregion

        #region Pagination URLs

        /// <summary>
        /// Generates pagination URL for current page with different page number
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="pageNumber">Page number</param>
        /// <param name="preserveQuery">Whether to preserve existing query parameters</param>
        /// <returns>Pagination URL</returns>
        public static string PaginationUrl(this IUrlHelper urlHelper, int pageNumber, bool preserveQuery = true)
        {
            var request = urlHelper.ActionContext.HttpContext.Request;
            var routeValues = new Dictionary<string, object?>();

            if (preserveQuery)
            {
                // Preserve existing query parameters
                foreach (var param in request.Query)
                {
                    if (!param.Key.Equals("page", StringComparison.OrdinalIgnoreCase))
                    {
                        routeValues[param.Key] = param.Value.ToString();
                    }
                }
            }

            // Set page number (only if greater than 1)
            if (pageNumber > 1)
                routeValues["page"] = pageNumber;

            return urlHelper.Page(request.Path, routeValues) ?? string.Empty;
        }

        #endregion

        #region External Service URLs

        /// <summary>
        /// Generates Google Maps URL for an address
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="address">Address to show on map</param>
        /// <returns>Google Maps URL</returns>
        public static string GoogleMaps(this IUrlHelper urlHelper, string address)
        {
            return $"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(address)}";
        }

        /// <summary>
        /// Generates Google Calendar event URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="title">Event title</param>
        /// <param name="startDate">Event start date</param>
        /// <param name="endDate">Event end date</param>
        /// <param name="description">Event description</param>
        /// <param name="location">Event location</param>
        /// <returns>Google Calendar URL</returns>
        public static string GoogleCalendar(this IUrlHelper urlHelper, string title, DateTime startDate, DateTime endDate, string? description = null, string? location = null)
        {
            var parameters = new List<string>
            {
                $"text={Uri.EscapeDataString(title)}",
                $"dates={startDate:yyyyMMddTHHmmssZ}/{endDate:yyyyMMddTHHmmssZ}"
            };

            if (!string.IsNullOrEmpty(description))
                parameters.Add($"details={Uri.EscapeDataString(description)}");

            if (!string.IsNullOrEmpty(location))
                parameters.Add($"location={Uri.EscapeDataString(location)}");

            return $"https://calendar.google.com/calendar/render?action=TEMPLATE&{string.Join("&", parameters)}";
        }

        /// <summary>
        /// Generates GitHub repository URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="username">GitHub username</param>
        /// <param name="repository">Repository name</param>
        /// <returns>GitHub repository URL</returns>
        public static string GitHubRepository(this IUrlHelper urlHelper, string username, string repository)
        {
            return $"https://github.com/{username}/{repository}";
        }

        /// <summary>
        /// Generates LinkedIn profile URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="username">LinkedIn username</param>
        /// <returns>LinkedIn profile URL</returns>
        public static string LinkedInProfile(this IUrlHelper urlHelper, string username)
        {
            return $"https://www.linkedin.com/in/{username}";
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Builds URL with query parameters from an object
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="path">Base path</param>
        /// <param name="parameters">Parameters object</param>
        /// <returns>URL with query parameters</returns>
        public static string BuildUrlWithQuery(this IUrlHelper urlHelper, string path, object? parameters = null)
        {
            if (parameters == null)
                return path;

            var queryParams = new List<string>();
            var properties = parameters.GetType().GetProperties();

            foreach (var property in properties)
            {
                var value = property.GetValue(parameters);
                if (value != null)
                {
                    var stringValue = value.ToString();
                    if (!string.IsNullOrEmpty(stringValue))
                    {
                        queryParams.Add($"{property.Name.ToLowerInvariant()}={Uri.EscapeDataString(stringValue)}");
                    }
                }
            }

            if (!queryParams.Any())
                return path;

            var separator = path.Contains('?') ? "&" : "?";
            return $"{path}{separator}{string.Join("&", queryParams)}";
        }

        /// <summary>
        /// Checks if URL is external (not same domain)
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="url">URL to check</param>
        /// <returns>True if URL is external</returns>
        public static bool IsExternalUrl(this IUrlHelper urlHelper, string url)
        {
            if (string.IsNullOrEmpty(url))
                return false;

            // Relative URLs are not external
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                return false;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return false;

            var request = urlHelper.ActionContext.HttpContext.Request;
            var currentHost = request.Host.Value;

            return !string.Equals(uri.Host, currentHost, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Adds or updates a query parameter in the current URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="key">Parameter key</param>
        /// <param name="value">Parameter value</param>
        /// <returns>URL with updated parameter</returns>
        public static string AddOrUpdateQueryParam(this IUrlHelper urlHelper, string key, string value)
        {
            var request = urlHelper.ActionContext.HttpContext.Request;
            var queryParams = new Dictionary<string, string?>();

            // Copy existing parameters
            foreach (var param in request.Query)
            {
                queryParams[param.Key] = param.Value.ToString();
            }

            // Add or update the specified parameter
            queryParams[key] = value;

            // Build the new URL
            var path = request.Path.Value ?? string.Empty;
            var queryString = string.Join("&", queryParams
                .Where(kvp => !string.IsNullOrEmpty(kvp.Value))
                .Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value!)}"));

            return string.IsNullOrEmpty(queryString) ? path : $"{path}?{queryString}";
        }

        /// <summary>
        /// Removes a query parameter from the current URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="key">Parameter key to remove</param>
        /// <returns>URL without the specified parameter</returns>
        public static string RemoveQueryParam(this IUrlHelper urlHelper, string key)
        {
            var request = urlHelper.ActionContext.HttpContext.Request;
            var queryParams = request.Query
                .Where(param => !param.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
                .Where(param => !string.IsNullOrEmpty(param.Value))
                .Select(param => $"{Uri.EscapeDataString(param.Key)}={Uri.EscapeDataString(param.Value.ToString() ?? string.Empty)}");

            var path = request.Path.Value ?? string.Empty;
            var queryString = string.Join("&", queryParams);

            return string.IsNullOrEmpty(queryString) ? path : $"{path}?{queryString}";
        }

        /// <summary>
        /// Gets the current page URL with all query parameters
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="includeQuery">Whether to include query parameters</param>
        /// <returns>Current page URL</returns>
        public static string CurrentUrl(this IUrlHelper urlHelper, bool includeQuery = true)
        {
            var request = urlHelper.ActionContext.HttpContext.Request;
            var path = request.Path.Value ?? string.Empty;

            if (!includeQuery || !request.Query.Any())
                return path;

            var queryString = request.QueryString.Value ?? string.Empty;
            return $"{path}{queryString}";
        }

        /// <summary>
        /// Generates a URL for a specific testimonial
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="testimonialId">Testimonial ID</param>
        /// <returns>Testimonial URL</returns>
        public static string TestimonialUrl(this IUrlHelper urlHelper, int testimonialId)
        {
            return urlHelper.Page("/Testimonials", new { id = testimonialId }) ?? string.Empty;
        }

        /// <summary>
        /// Generates a URL for the contact page with pre-filled information
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="subject">Pre-filled subject</param>
        /// <param name="projectId">Related project ID</param>
        /// <returns>Contact page URL</returns>
        public static string ContactWithSubject(this IUrlHelper urlHelper, string? subject = null, int? projectId = null)
        {
            var routeValues = new Dictionary<string, object?>();

            if (!string.IsNullOrEmpty(subject))
                routeValues.Add("subject", subject);

            if (projectId.HasValue)
                routeValues.Add("projectId", projectId.Value);

            return urlHelper.Page("/Contact", routeValues) ?? string.Empty;
        }

        /// <summary>
        /// Generates breadcrumb URLs for navigation
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="currentPage">Current page name</param>
        /// <returns>Dictionary of breadcrumb items</returns>
        public static Dictionary<string, string> GenerateBreadcrumbs(this IUrlHelper urlHelper, string currentPage)
        {
            var breadcrumbs = new Dictionary<string, string>
            {
                ["Home"] = urlHelper.Page("/Index") ?? string.Empty
            };

            switch (currentPage.ToLowerInvariant())
            {
                case "work":
                case "projects":
                    breadcrumbs["Work"] = urlHelper.Page("/Work/Index") ?? string.Empty;
                    break;

                case "projectdetail":
                    breadcrumbs["Work"] = urlHelper.Page("/Work/Index") ?? string.Empty;
                    breadcrumbs["Project Details"] = string.Empty; // Current page
                    break;

                case "about":
                    breadcrumbs["About"] = urlHelper.Page("/About") ?? string.Empty;
                    break;

                case "services":
                    breadcrumbs["Services"] = urlHelper.Page("/Services") ?? string.Empty;
                    break;

                case "contact":
                    breadcrumbs["Contact"] = urlHelper.Page("/Contact") ?? string.Empty;
                    break;

                case "testimonials":
                    breadcrumbs["Testimonials"] = urlHelper.Page("/Testimonials") ?? string.Empty;
                    break;
            }

            return breadcrumbs;
        }

        #endregion

        #region Schema.org URLs

        /// <summary>
        /// Generates JSON-LD structured data URL for a project
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="projectId">Project ID</param>
        /// <returns>Structured data URL</returns>
        public static string ProjectStructuredData(this IUrlHelper urlHelper, int projectId)
        {
            return urlHelper.ApiEndpoint($"structured-data/project/{projectId}");
        }

        /// <summary>
        /// Generates JSON-LD structured data URL for organization
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <returns>Organization structured data URL</returns>
        public static string OrganizationStructuredData(this IUrlHelper urlHelper)
        {
            return urlHelper.ApiEndpoint("structured-data/organization");
        }

        #endregion

        #region Open Graph and Meta URLs

        /// <summary>
        /// Generates Open Graph image URL for a project
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="projectSlug">Project slug</param>
        /// <param name="appSettings">Application settings</param>
        /// <returns>Open Graph image URL</returns>
        public static string ProjectOpenGraphImage(this IUrlHelper urlHelper, string projectSlug, AppSettings appSettings)
        {
            var imagePath = $"images/projects/{projectSlug}/og-image.jpg";
            return urlHelper.AbsoluteUrl(imagePath, appSettings);
        }

        /// <summary>
        /// Generates default Open Graph image URL
        /// </summary>
        /// <param name="urlHelper">URL helper instance</param>
        /// <param name="appSettings">Application settings</param>
        /// <returns>Default Open Graph image URL</returns>
        public static string DefaultOpenGraphImage(this IUrlHelper urlHelper, AppSettings appSettings)
        {
            var imagePath = "images/brand/og-image.png";
            return urlHelper.AbsoluteUrl(imagePath, appSettings);
        }

        #endregion
    }
}