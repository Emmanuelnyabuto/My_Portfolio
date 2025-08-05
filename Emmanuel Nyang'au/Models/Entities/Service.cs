using PortfolioSite.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Models.Entities;

/// <summary>
/// Represents a service offering in the portfolio
/// </summary>
public class Service
{
    /// <summary>
    /// Unique identifier for the service
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Service name/title
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// URL-friendly slug for the service
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// Brief description of the service
    /// </summary>
    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Detailed service overview (supports HTML)
    /// </summary>
    public string DetailedDescription { get; set; } = string.Empty;

    /// <summary>
    /// Category/type of service
    /// </summary>
    public ServiceCategory Category { get; set; }

    /// <summary>
    /// Subcategory for more specific classification
    /// </summary>
    [StringLength(100)]
    public string Subcategory { get; set; } = string.Empty;

    /// <summary>
    /// Icon class for visual representation (e.g., FontAwesome)
    /// </summary>
    [StringLength(50)]
    public string IconClass { get; set; } = string.Empty;

    /// <summary>
    /// Featured image for the service
    /// </summary>
    [StringLength(500)]
    public string FeaturedImage { get; set; } = string.Empty;

    /// <summary>
    /// Gallery images showcasing the service
    /// </summary>
    public List<string> Images { get; set; } = new();

    /// <summary>
    /// Video demonstrations or explanations
    /// </summary>
    public List<string> Videos { get; set; } = new();

    /// <summary>
    /// Starting price for the service
    /// </summary>
    public decimal? StartingPrice { get; set; }

    /// <summary>
    /// Maximum price range for the service
    /// </summary>
    public decimal? MaxPrice { get; set; }

    /// <summary>
    /// Pricing model (fixed, hourly, project-based, etc.)
    /// </summary>
    public PricingModel PricingModel { get; set; } = PricingModel.ProjectBased;

    /// <summary>
    /// Currency for pricing
    /// </summary>
    [StringLength(3)]
    public string Currency { get; set; } = "USD";

    /// <summary>
    /// Typical delivery timeframe
    /// </summary>
    [StringLength(100)]
    public string DeliveryTime { get; set; } = string.Empty;

    /// <summary>
    /// What's included in the service
    /// </summary>
    public List<string> Inclusions { get; set; } = new();

    /// <summary>
    /// What's not included (optional add-ons)
    /// </summary>
    public List<string> Exclusions { get; set; } = new();

    /// <summary>
    /// Tools and technologies used for this service
    /// </summary>
    public List<string> Tools { get; set; } = new();

    /// <summary>
    /// Skills and expertise demonstrated
    /// </summary>
    public List<string> Skills { get; set; } = new();

    /// <summary>
    /// Target industries or client types
    /// </summary>
    public List<string> TargetIndustries { get; set; } = new();

    /// <summary>
    /// Service packages or tiers
    /// </summary>
    public List<ServicePackage> Packages { get; set; } = new();

    /// <summary>
    /// Frequently asked questions about the service
    /// </summary>
    public List<ServiceFaq> Faqs { get; set; } = new();

    /// <summary>
    /// Related projects showcasing this service
    /// </summary>
    public List<int> RelatedProjectIds { get; set; } = new();

    /// <summary>
    /// Tags for categorization and SEO
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// Whether this service should be featured prominently
    /// </summary>
    public bool IsFeatured { get; set; }

    /// <summary>
    /// Whether this service is currently offered
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Whether this service is publicly visible
    /// </summary>
    public bool IsPublished { get; set; } = true;

    /// <summary>
    /// Display order for sorting services
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// SEO meta title (optional override)
    /// </summary>
    [StringLength(100)]
    public string? MetaTitle { get; set; }

    /// <summary>
    /// SEO meta description (optional override)
    /// </summary>
    [StringLength(300)]
    public string? MetaDescription { get; set; }

    /// <summary>
    /// SEO keywords (optional override)
    /// </summary>
    [StringLength(500)]
    public string? MetaKeywords { get; set; }

    /// <summary>
    /// Call-to-action text for this service
    /// </summary>
    [StringLength(100)]
    public string CtaText { get; set; } = "Get Started";

    /// <summary>
    /// Call-to-action URL or contact form reference
    /// </summary>
    [StringLength(500)]
    public string CtaUrl { get; set; } = "/Contact";

    /// <summary>
    /// Service statistics and metrics
    /// </summary>
    public ServiceMetrics Metrics { get; set; } = new();

    /// <summary>
    /// Date the service was created in the system
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date the service was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Computed properties for display

    /// <summary>
    /// Gets the service category as a display-friendly string
    /// </summary>
    public string CategoryDisplay => Category switch
    {
        ServiceCategory.VideoProduction => "Video Production",
        ServiceCategory.VideoEditing => "Video Editing",
        ServiceCategory.ColorGrading => "Color Grading",
        ServiceCategory.MotionGraphics => "Motion Graphics",
        ServiceCategory.BrandDesign => "Brand Design",
        ServiceCategory.WebDesign => "Web Design",
        ServiceCategory.WebDevelopment => "Web Development",
        ServiceCategory.MobileApp => "Mobile App Development",
        ServiceCategory.DigitalMarketing => "Digital Marketing",
        ServiceCategory.ContentStrategy => "Content Strategy",
        ServiceCategory.Consulting => "Consulting",
        ServiceCategory.Other => "Other Services",
        _ => "Unknown"
    };

    /// <summary>
    /// Gets the pricing model as a display-friendly string
    /// </summary>
    public string PricingModelDisplay => PricingModel switch
    {
        PricingModel.Fixed => "Fixed Price",
        PricingModel.Hourly => "Hourly Rate",
        PricingModel.Daily => "Daily Rate",
        PricingModel.ProjectBased => "Project-Based",
        PricingModel.Retainer => "Monthly Retainer",
        PricingModel.Custom => "Custom Quote",
        _ => "Contact for Pricing"
    };

    /// <summary>
    /// Gets a formatted price range display
    /// </summary>
    public string PriceDisplay
    {
        get
        {
            if (!StartingPrice.HasValue) return "Contact for Quote";

            var symbol = Currency switch
            {
                "USD" => "$",
                "EUR" => "€",
                "GBP" => "£",
                "KES" => "KSh ",
                _ => Currency + " "
            };

            if (MaxPrice.HasValue && MaxPrice > StartingPrice)
            {
                return $"{symbol}{StartingPrice:N0} - {symbol}{MaxPrice:N0}";
            }

            var suffix = PricingModel switch
            {
                PricingModel.Hourly => "/hour",
                PricingModel.Daily => "/day",
                PricingModel.Retainer => "/month",
                PricingModel.Fixed => "",
                PricingModel.ProjectBased => " starting",
                _ => ""
            };

            return $"{symbol}{StartingPrice:N0}{suffix}";
        }
    }

    /// <summary>
    /// Gets the primary display image
    /// </summary>
    public string DisplayImage => !string.IsNullOrEmpty(FeaturedImage) ? FeaturedImage : Images.FirstOrDefault() ?? "/images/placeholder-service.jpg";

    /// <summary>
    /// Gets a comma-separated string of tools used
    /// </summary>
    public string ToolsDisplay => string.Join(", ", Tools);

    /// <summary>
    /// Gets a comma-separated string of target industries
    /// </summary>
    public string IndustriesDisplay => string.Join(", ", TargetIndustries);
}

/// <summary>
/// Service package or tier information
/// </summary>
public class ServicePackage
{
    /// <summary>
    /// Package name (e.g., Basic, Standard, Premium)
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Package description
    /// </summary>
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Package price
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// What's included in this package
    /// </summary>
    public List<string> Features { get; set; } = new();

    /// <summary>
    /// Delivery time for this package
    /// </summary>
    [StringLength(50)]
    public string DeliveryTime { get; set; } = string.Empty;

    /// <summary>
    /// Number of revisions included
    /// </summary>
    public int Revisions { get; set; }

    /// <summary>
    /// Whether this is the recommended package
    /// </summary>
    public bool IsRecommended { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int SortOrder { get; set; }
}

/// <summary>
/// Frequently asked question for a service
/// </summary>
public class ServiceFaq
{
    /// <summary>
    /// The question
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// The answer
    /// </summary>
    [Required]
    [StringLength(1000)]
    public string Answer { get; set; } = string.Empty;

    /// <summary>
    /// Display order
    /// </summary>
    public int SortOrder { get; set; }
}

/// <summary>
/// Service metrics and statistics
/// </summary>
public class ServiceMetrics
{
    /// <summary>
    /// Number of projects completed using this service
    /// </summary>
    public int ProjectsCompleted { get; set; }

    /// <summary>
    /// Average client satisfaction score
    /// </summary>
    public double? AverageSatisfaction { get; set; }

    /// <summary>
    /// Average delivery time in days
    /// </summary>
    public int? AverageDeliveryDays { get; set; }

    /// <summary>
    /// Number of inquiries for this service
    /// </summary>
    public int InquiryCount { get; set; }

    /// <summary>
    /// Conversion rate from inquiry to project
    /// </summary>
    public double? ConversionRate { get; set; }

    /// <summary>
    /// Average project value for this service
    /// </summary>
    public decimal? AverageProjectValue { get; set; }

    /// <summary>
    /// Custom metrics as key-value pairs
    /// </summary>
    public Dictionary<string, string> CustomMetrics { get; set; } = new();
}

/// <summary>
/// Service categories for classification
/// </summary>
public enum ServiceCategory
{
    VideoProduction = 1,
    VideoEditing = 2,
    ColorGrading = 3,
    MotionGraphics = 4,
    BrandDesign = 5,
    WebDesign = 6,
    WebDevelopment = 7,
    MobileApp = 8,
    DigitalMarketing = 9,
    ContentStrategy = 10,
    Consulting = 11,
    Other = 12
}

/// <summary>
/// Pricing models for services
/// </summary>
public enum PricingModel
{
    Fixed = 1,        // Fixed price per project
    Hourly = 2,       // Hourly rate
    Daily = 3,        // Daily rate
    ProjectBased = 4, // Price varies by project scope
    Retainer = 5,     // Monthly retainer
    Custom = 6        // Custom pricing (contact for quote)
}