namespace PortfolioSite.Configuration;

/// <summary>
/// Configuration options for SEO and meta data
/// </summary>
public class SeoOptions
{
    public const string SectionName = "Seo";

    /// <summary>
    /// Base URL of the website (used for canonical URLs and sitemaps)
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Default site title
    /// </summary>
    public string SiteTitle { get; set; } = string.Empty;

    /// <summary>
    /// Default meta description
    /// </summary>
    public string DefaultDescription { get; set; } = string.Empty;

    /// <summary>
    /// Default keywords for meta tags
    /// </summary>
    public string DefaultKeywords { get; set; } = string.Empty;

    /// <summary>
    /// Your name/business name for structured data
    /// </summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>
    /// Open Graph settings for social media sharing
    /// </summary>
    public OpenGraphSettings OpenGraph { get; set; } = new();

    /// <summary>
    /// Twitter Card settings
    /// </summary>
    public TwitterCardSettings TwitterCard { get; set; } = new();

    /// <summary>
    /// Google Analytics and other tracking settings
    /// </summary>
    public AnalyticsSettings Analytics { get; set; } = new();

    /// <summary>
    /// Structured data (JSON-LD) settings
    /// </summary>
    public StructuredDataSettings StructuredData { get; set; } = new();

    /// <summary>
    /// Sitemap generation settings
    /// </summary>
    public SitemapSettings Sitemap { get; set; } = new();
}

public class OpenGraphSettings
{
    /// <summary>
    /// Default Open Graph image URL
    /// </summary>
    public string DefaultImage { get; set; } = "/images/brand/og-image.png";

    /// <summary>
    /// Open Graph image width
    /// </summary>
    public int ImageWidth { get; set; } = 1200;

    /// <summary>
    /// Open Graph image height
    /// </summary>
    public int ImageHeight { get; set; } = 630;

    /// <summary>
    /// Site type (website, article, etc.)
    /// </summary>
    public string Type { get; set; } = "website";

    /// <summary>
    /// Facebook App ID (if applicable)
    /// </summary>
    public string FacebookAppId { get; set; } = string.Empty;
}

public class TwitterCardSettings
{
    /// <summary>
    /// Twitter card type (summary, summary_large_image, etc.)
    /// </summary>
    public string CardType { get; set; } = "summary_large_image";

    /// <summary>
    /// Twitter handle (without @)
    /// </summary>
    public string TwitterHandle { get; set; } = string.Empty;

    /// <summary>
    /// Creator Twitter handle (without @)
    /// </summary>
    public string CreatorHandle { get; set; } = string.Empty;
}

public class AnalyticsSettings
{
    /// <summary>
    /// Google Analytics 4 measurement ID
    /// </summary>
    public string GoogleAnalyticsId { get; set; } = string.Empty;

    /// <summary>
    /// Google Tag Manager container ID
    /// </summary>
    public string GoogleTagManagerId { get; set; } = string.Empty;

    /// <summary>
    /// Facebook Pixel ID
    /// </summary>
    public string FacebookPixelId { get; set; } = string.Empty;

    /// <summary>
    /// LinkedIn Insight Tag ID
    /// </summary>
    public string LinkedInInsightId { get; set; } = string.Empty;

    /// <summary>
    /// Whether to track analytics in development mode
    /// </summary>
    public bool TrackInDevelopment { get; set; } = false;
}

public class StructuredDataSettings
{
    /// <summary>
    /// Person structured data settings
    /// </summary>
    public PersonData Person { get; set; } = new();

    /// <summary>
    /// Organization structured data settings
    /// </summary>
    public OrganizationData Organization { get; set; } = new();

    /// <summary>
    /// Website structured data settings
    /// </summary>
    public WebsiteData Website { get; set; } = new();
}

public class PersonData
{
    public string Name { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string[] SameAs { get; set; } = Array.Empty<string>(); // Social media URLs
    public AddressData Address { get; set; } = new();
}

public class OrganizationData
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string[] SameAs { get; set; } = Array.Empty<string>();
    public AddressData Address { get; set; } = new();
}

public class AddressData
{
    public string StreetAddress { get; set; } = string.Empty;
    public string AddressLocality { get; set; } = string.Empty;
    public string AddressRegion { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string AddressCountry { get; set; } = string.Empty;
}

public class WebsiteData
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string[] PotentialActions { get; set; } = Array.Empty<string>();
}

public class SitemapSettings
{
    /// <summary>
    /// Whether to include static pages in sitemap
    /// </summary>
    public bool IncludeStaticPages { get; set; } = true;

    /// <summary>
    /// Whether to include project pages in sitemap
    /// </summary>
    public bool IncludeProjects { get; set; } = true;

    /// <summary>
    /// Default change frequency for sitemap entries
    /// </summary>
    public string DefaultChangeFrequency { get; set; } = "monthly";

    /// <summary>
    /// Default priority for sitemap entries
    /// </summary>
    public double DefaultPriority { get; set; } = 0.5;

    /// <summary>
    /// Homepage priority in sitemap
    /// </summary>
    public double HomepagePriority { get; set; } = 1.0;

    /// <summary>
    /// Project pages priority in sitemap
    /// </summary>
    public double ProjectPriority { get; set; } = 0.8;
}