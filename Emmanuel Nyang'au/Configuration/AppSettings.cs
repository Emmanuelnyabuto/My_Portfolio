using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Configuration
{
    /// <summary>
    /// Main application settings configuration class
    /// Binds to appsettings.json configuration sections
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// General application configuration settings
        /// </summary>
        public ApplicationConfig Application { get; set; } = new();

        /// <summary>
        /// Email service configuration
        /// </summary>
        public EmailOptions Email { get; set; } = new();

        /// <summary>
        /// SEO and meta configuration
        /// </summary>
        public SeoOptions Seo { get; set; } = new();

        /// <summary>
        /// Security-related settings
        /// </summary>
        public SecurityConfig Security { get; set; } = new();

        /// <summary>
        /// Performance and caching settings
        /// </summary>
        public PerformanceConfig Performance { get; set; } = new();

        /// <summary>
        /// Social media and external links
        /// </summary>
        public SocialMediaConfig SocialMedia { get; set; } = new();

        /// <summary>
        /// Contact form configuration
        /// </summary>
        public ContactConfig Contact { get; set; } = new();

        /// <summary>
        /// Analytics and tracking settings
        /// </summary>
        public AnalyticsConfig Analytics { get; set; } = new();

        /// <summary>
        /// Content management settings
        /// </summary>
        public ContentConfig Content { get; set; } = new();

        /// <summary>
        /// API and integration settings
        /// </summary>
        public ApiConfig Api { get; set; } = new();
    }

    /// <summary>
    /// General application configuration
    /// </summary>
    public class ApplicationConfig
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "Portfolio Site";

        [Required]
        [StringLength(200)]
        public string Description { get; set; } = "Professional Portfolio Website";

        [Required]
        [StringLength(50)]
        public string Version { get; set; } = "1.0.0";

        [Required]
        [Url]
        public string BaseUrl { get; set; } = "https://localhost:7043";

        [Required]
        [StringLength(10)]
        public string Environment { get; set; } = "Development";

        /// <summary>
        /// Application owner/developer information
        /// </summary>
        public OwnerInfo Owner { get; set; } = new();

        /// <summary>
        /// Feature flags for enabling/disabling functionality
        /// </summary>
        public FeatureFlags Features { get; set; } = new();

        /// <summary>
        /// Maintenance mode settings
        /// </summary>
        public MaintenanceConfig Maintenance { get; set; } = new();
    }

    /// <summary>
    /// Owner/developer information
    /// </summary>
    public class OwnerInfo
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "John Doe";

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "Full Stack Developer";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "john@example.com";

        [Phone]
        public string Phone { get; set; } = "+1 (555) 123-4567";

        [StringLength(200)]
        public string Location { get; set; } = "San Francisco, CA";

        [StringLength(500)]
        public string Bio { get; set; } = "Passionate full-stack developer with expertise in modern web technologies.";

        [Url]
        public string Website { get; set; } = "https://johndoe.dev";

        [Url]
        public string Resume { get; set; } = "/downloads/resume.pdf";

        public List<string> Skills { get; set; } = new()
        {
            "C#", ".NET", "JavaScript", "React", "Azure", "SQL Server"
        };

        public List<string> Certifications { get; set; } = new();
    }

    /// <summary>
    /// Feature flags configuration
    /// </summary>
    public class FeatureFlags
    {
        public bool EnableContactForm { get; set; } = true;
        public bool EnableBlog { get; set; } = false;
        public bool EnableTestimonials { get; set; } = true;
        public bool EnableProjectFiltering { get; set; } = true;
        public bool EnableAnalytics { get; set; } = true;
        public bool EnableSocialSharing { get; set; } = true;
        public bool EnableDarkMode { get; set; } = true;
        public bool EnableAnimations { get; set; } = true;
        public bool EnableLazyLoading { get; set; } = true;
        public bool EnablePWA { get; set; } = false;
        public bool EnableMultiLanguage { get; set; } = false;
        public bool EnableComments { get; set; } = false;
        public bool EnableSearch { get; set; } = false;
        public bool EnableNewsletterSignup { get; set; } = false;
    }

    /// <summary>
    /// Maintenance mode configuration
    /// </summary>
    public class MaintenanceConfig
    {
        public bool IsEnabled { get; set; } = false;
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Message { get; set; } = "Site is temporarily unavailable for maintenance.";
        public List<string> AllowedIPs { get; set; } = new();
    }

    /// <summary>
    /// Security configuration settings
    /// </summary>
    public class SecurityConfig
    {
        /// <summary>
        /// HTTPS enforcement settings
        /// </summary>
        public bool EnforceHttps { get; set; } = true;

        /// <summary>
        /// HSTS (HTTP Strict Transport Security) settings
        /// </summary>
        public HstsConfig Hsts { get; set; } = new();

        /// <summary>
        /// Rate limiting configuration
        /// </summary>
        public RateLimitConfig RateLimit { get; set; } = new();

        /// <summary>
        /// CORS (Cross-Origin Resource Sharing) settings
        /// </summary>
        public CorsConfig Cors { get; set; } = new();

        /// <summary>
        /// Content Security Policy settings
        /// </summary>
        public CspConfig ContentSecurityPolicy { get; set; } = new();

        /// <summary>
        /// API key for external services
        /// </summary>
        public string ApiKey { get; set; } = string.Empty;

        /// <summary>
        /// Allowed file upload types
        /// </summary>
        public List<string> AllowedFileTypes { get; set; } = new()
        {
            ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".doc", ".docx"
        };

        /// <summary>
        /// Maximum file upload size in MB
        /// </summary>
        [Range(1, 100)]
        public int MaxFileUploadSizeMB { get; set; } = 10;
    }

    /// <summary>
    /// HSTS configuration
    /// </summary>
    public class HstsConfig
    {
        public bool Enabled { get; set; } = true;
        public int MaxAgeInSeconds { get; set; } = 31536000; // 1 year
        public bool IncludeSubDomains { get; set; } = true;
        public bool Preload { get; set; } = false;
    }

    /// <summary>
    /// Rate limiting configuration
    /// </summary>
    public class RateLimitConfig
    {
        public bool Enabled { get; set; } = true;
        public int RequestsPerMinute { get; set; } = 60;
        public int RequestsPerHour { get; set; } = 1000;
        public int RequestsPerDay { get; set; } = 10000;
        public List<string> WhitelistIPs { get; set; } = new();
        public List<string> BlacklistIPs { get; set; } = new();
    }

    /// <summary>
    /// CORS configuration
    /// </summary>
    public class CorsConfig
    {
        public bool Enabled { get; set; } = false;
        public List<string> AllowedOrigins { get; set; } = new();
        public List<string> AllowedMethods { get; set; } = new() { "GET", "POST" };
        public List<string> AllowedHeaders { get; set; } = new() { "Content-Type", "Authorization" };
        public bool AllowCredentials { get; set; } = false;
    }

    /// <summary>
    /// Content Security Policy configuration
    /// </summary>
    public class CspConfig
    {
        public bool Enabled { get; set; } = true;
        public string DefaultSrc { get; set; } = "'self'";
        public string ScriptSrc { get; set; } = "'self' 'unsafe-inline' https://cdnjs.cloudflare.com https://www.google-analytics.com";
        public string StyleSrc { get; set; } = "'self' 'unsafe-inline' https://fonts.googleapis.com https://cdnjs.cloudflare.com";
        public string ImgSrc { get; set; } = "'self' data: https: blob:";
        public string FontSrc { get; set; } = "'self' https://fonts.gstatic.com https://cdnjs.cloudflare.com";
        public string ConnectSrc { get; set; } = "'self' https://www.google-analytics.com";
        public string FrameSrc { get; set; } = "'self' https://www.youtube.com https://player.vimeo.com";
        public string ObjectSrc { get; set; } = "'none'";
        public string BaseUri { get; set; } = "'self'";
        public string FormAction { get; set; } = "'self'";
        public bool UpgradeInsecureRequests { get; set; } = true;
    }

    /// <summary>
    /// Performance and caching configuration
    /// </summary>
    public class PerformanceConfig
    {
        /// <summary>
        /// Response caching settings
        /// </summary>
        public CachingConfig Caching { get; set; } = new();

        /// <summary>
        /// Response compression settings
        /// </summary>
        public CompressionConfig Compression { get; set; } = new();

        /// <summary>
        /// Static file serving settings
        /// </summary>
        public StaticFilesConfig StaticFiles { get; set; } = new();

        /// <summary>
        /// CDN configuration
        /// </summary>
        public CdnConfig Cdn { get; set; } = new();
    }

    /// <summary>
    /// Caching configuration
    /// </summary>
    public class CachingConfig
    {
        public bool Enabled { get; set; } = true;
        public int DefaultCacheDurationInMinutes { get; set; } = 60;
        public int StaticFilesCacheDurationInDays { get; set; } = 30;
        public int ApiCacheDurationInMinutes { get; set; } = 15;
        public bool EnableMemoryCache { get; set; } = true;
        public bool EnableResponseCaching { get; set; } = true;
        public long MemoryCacheSizeLimitMB { get; set; } = 100;
    }

    /// <summary>
    /// Compression configuration
    /// </summary>
    public class CompressionConfig
    {
        public bool Enabled { get; set; } = true;
        public List<string> MimeTypes { get; set; } = new()
        {
            "text/html", "text/css", "text/javascript", "application/javascript",
            "application/json", "text/json", "application/xml", "text/xml"
        };
        public string Level { get; set; } = "Optimal"; // Optimal, Fastest, NoCompression, SmallestSize
    }

    /// <summary>
    /// Static files configuration
    /// </summary>
    public class StaticFilesConfig
    {
        public bool EnableCaching { get; set; } = true;
        public int CacheDurationInDays { get; set; } = 30;
        public bool EnableETag { get; set; } = true;
        public bool EnableLastModified { get; set; } = true;
        public long MaxFileSizeBytes { get; set; } = 10 * 1024 * 1024; // 10MB
    }

    /// <summary>
    /// CDN configuration
    /// </summary>
    public class CdnConfig
    {
        public bool Enabled { get; set; } = false;
        public string BaseUrl { get; set; } = string.Empty;
        public string ImagesPath { get; set; } = "/images";
        public string ScriptsPath { get; set; } = "/js";
        public string StylesPath { get; set; } = "/css";
    }

    /// <summary>
    /// Social media configuration
    /// </summary>
    public class SocialMediaConfig
    {
        public string LinkedIn { get; set; } = string.Empty;
        public string GitHub { get; set; } = string.Empty;
        public string Twitter { get; set; } = string.Empty;
        public string Instagram { get; set; } = string.Empty;
        public string Facebook { get; set; } = string.Empty;
        public string YouTube { get; set; } = string.Empty;
        public string Dribbble { get; set; } = string.Empty;
        public string Behance { get; set; } = string.Empty;
        public string Medium { get; set; } = string.Empty;
        public string DevTo { get; set; } = string.Empty;
        public string StackOverflow { get; set; } = string.Empty;
        public string Discord { get; set; } = string.Empty;
        public string Telegram { get; set; } = string.Empty;

        public Dictionary<string, string> CustomLinks { get; set; } = new();
    }

    /// <summary>
    /// Contact form configuration
    /// </summary>
    public class ContactConfig
    {
        public bool EnableCaptcha { get; set; } = true;
        public string CaptchaSiteKey { get; set; } = string.Empty;
        public string CaptchaSecretKey { get; set; } = string.Empty;
        public int MaxMessageLength { get; set; } = 2000;
        public int RateLimitPerHour { get; set; } = 5;
        public bool RequireAllFields { get; set; } = true;
        public bool EnableFileAttachments { get; set; } = false;
        public List<string> AllowedAttachmentTypes { get; set; } = new() { ".pdf", ".doc", ".docx" };
        public int MaxAttachmentSizeMB { get; set; } = 5;
        public bool AutoRespond { get; set; } = true;
        public string AutoResponseTemplate { get; set; } = "Thank you for your message. I'll get back to you soon!";
        public List<string> NotificationEmails { get; set; } = new();
    }

    /// <summary>
    /// Analytics and tracking configuration
    /// </summary>
    public class AnalyticsConfig
    {
        public GoogleAnalyticsConfig GoogleAnalytics { get; set; } = new();
        public GoogleTagManagerConfig GoogleTagManager { get; set; } = new();
        public HotjarConfig Hotjar { get; set; } = new();
        public bool EnablePageViewTracking { get; set; } = true;
        public bool EnableEventTracking { get; set; } = true;
        public bool EnableEcommerceTracking { get; set; } = false;
        public bool RespectDoNotTrack { get; set; } = true;
        public bool EnableCookieConsent { get; set; } = true;
    }

    /// <summary>
    /// Google Analytics configuration
    /// </summary>
    public class GoogleAnalyticsConfig
    {
        public bool Enabled { get; set; } = false;
        public string TrackingId { get; set; } = string.Empty;
        public bool AnonymizeIp { get; set; } = true;
        public bool EnableDisplayFeatures { get; set; } = false;
        public bool EnableLinkAttribution { get; set; } = true;
    }

    /// <summary>
    /// Google Tag Manager configuration
    /// </summary>
    public class GoogleTagManagerConfig
    {
        public bool Enabled { get; set; } = false;
        public string ContainerId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Hotjar configuration
    /// </summary>
    public class HotjarConfig
    {
        public bool Enabled { get; set; } = false;
        public string SiteId { get; set; } = string.Empty;
        public int Version { get; set; } = 6;
    }

    /// <summary>
    /// Content management configuration
    /// </summary>
    public class ContentConfig
    {
        public int ProjectsPerPage { get; set; } = 12;
        public int TestimonialsPerPage { get; set; } = 6;
        public int BlogPostsPerPage { get; set; } = 10;
        public bool EnableProjectComments { get; set; } = false;
        public bool EnableProjectRatings { get; set; } = false;
        public string DefaultProjectImage { get; set; } = "/images/default-project.jpg";
        public string DefaultAuthorImage { get; set; } = "/images/default-author.jpg";
        public List<string> SupportedLanguages { get; set; } = new() { "en" };
        public string DefaultLanguage { get; set; } = "en";
        public bool EnableContentVersioning { get; set; } = false;
        public bool EnableContentScheduling { get; set; } = false;
    }

    /// <summary>
    /// API and integration configuration
    /// </summary>
    public class ApiConfig
    {
        public bool EnableSwagger { get; set; } = false;
        public string SwaggerTitle { get; set; } = "Portfolio API";
        public string SwaggerVersion { get; set; } = "v1";
        public bool EnableApiVersioning { get; set; } = false;
        public string DefaultApiVersion { get; set; } = "1.0";
        public int DefaultPageSize { get; set; } = 20;
        public int MaxPageSize { get; set; } = 100;
        public bool RequireApiKey { get; set; } = false;
        public Dictionary<string, string> ExternalApis { get; set; } = new();
        public WebhookConfig Webhooks { get; set; } = new();
    }

    /// <summary>
    /// Webhook configuration
    /// </summary>
    public class WebhookConfig
    {
        public bool Enabled { get; set; } = false;
        public string Secret { get; set; } = string.Empty;
        public List<string> AllowedEvents { get; set; } = new() { "contact_form_submitted", "project_viewed" };
        public int TimeoutInSeconds { get; set; } = 30;
        public int MaxRetries { get; set; } = 3;
        public Dictionary<string, string> Endpoints { get; set; } = new();
    }
}