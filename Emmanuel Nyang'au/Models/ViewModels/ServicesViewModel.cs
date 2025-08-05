using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;
using System.Collections.Generic;

namespace PortfolioSite.Models.ViewModels;

/// <summary>
/// ViewModel for the services page
/// </summary>
public class ServicesViewModel
{
    /// <summary>
    /// All available services
    /// </summary>
    public List<ServiceDto> Services { get; set; } = new();

    /// <summary>
    /// Featured services to highlight prominently
    /// </summary>
    public List<ServiceDto> FeaturedServices { get; set; } = new();

    /// <summary>
    /// Services grouped by category for organized display
    /// </summary>
    public Dictionary<ServiceCategory, List<ServiceDto>> ServicesByCategory { get; set; } = new();

    /// <summary>
    /// Service packages and pricing tiers
    /// </summary>
    public List<ServicePackageViewModel> ServicePackages { get; set; } = new();

    /// <summary>
    /// Testimonials related to services
    /// </summary>
    public List<TestimonialDto> ServiceTestimonials { get; set; } = new();

    /// <summary>
    /// Featured projects showcasing these services
    /// </summary>
    public List<ProjectSummaryDto> FeaturedProjects { get; set; } = new();

    /// <summary>
    /// Frequently asked questions about services
    /// </summary>
    public List<ServiceFaqDto> FrequentlyAskedQuestions { get; set; } = new();

    /// <summary>
    /// Process/workflow information
    /// </summary>
    public List<ProcessStepDto> WorkflowSteps { get; set; } = new();

    /// <summary>
    /// Available service categories for filtering
    /// </summary>
    public List<ServiceCategoryDto> Categories { get; set; } = new();

    /// <summary>
    /// Current filter settings
    /// </summary>
    public ServiceFilterDto Filter { get; set; } = new();

    /// <summary>
    /// Hero section content
    /// </summary>
    public ServicesHeroDto Hero { get; set; } = new();

    /// <summary>
    /// Call-to-action configuration
    /// </summary>
    public ServicesCtaDto CallToAction { get; set; } = new();

    // SEO and Meta Properties

    /// <summary>
    /// Page title for SEO
    /// </summary>
    public string PageTitle { get; set; } = "Professional Services - Video Production, Design & Development";

    /// <summary>
    /// Meta description for SEO
    /// </summary>
    public string MetaDescription { get; set; } = "Comprehensive creative services including video production, color grading, web design, brand identity, and digital marketing solutions.";

    /// <summary>
    /// Keywords for SEO
    /// </summary>
    public string MetaKeywords { get; set; } = "video production, color grading, web design, brand identity, digital marketing, creative services";

    /// <summary>
    /// Canonical URL for the services page
    /// </summary>
    public string CanonicalUrl { get; set; } = "/Services";

    /// <summary>
    /// Open Graph image for social sharing
    /// </summary>
    public string OgImage { get; set; } = "/images/services/services-og.jpg";

    // Display Helper Properties

    /// <summary>
    /// Whether to show the featured services section
    /// </summary>
    public bool ShowFeaturedServices => FeaturedServices.Any();

    /// <summary>
    /// Whether to show service categories
    /// </summary>
    public bool ShowCategories => Categories.Any();

    /// <summary>
    /// Whether to show testimonials section
    /// </summary>
    public bool ShowTestimonials => ServiceTestimonials.Any();

    /// <summary>
    /// Whether to show featured projects section
    /// </summary>
    public bool ShowFeaturedProjects => FeaturedProjects.Any();

    /// <summary>
    /// Whether to show FAQ section
    /// </summary>
    public bool ShowFaq => FrequentlyAskedQuestions.Any();

    /// <summary>
    /// Whether to show workflow/process section
    /// </summary>
    public bool ShowWorkflow => WorkflowSteps.Any();

    /// <summary>
    /// Whether to show service packages
    /// </summary>
    public bool ShowPackages => ServicePackages.Any();

    /// <summary>
    /// Total number of services offered
    /// </summary>
    public int TotalServices => Services.Count;

    /// <summary>
    /// Number of service categories
    /// </summary>
    public int TotalCategories => ServicesByCategory.Keys.Count;

    /// <summary>
    /// Price range across all services
    /// </summary>
    public string PriceRange
    {
        get
        {
            var servicesWithPrices = Services.Where(s => s.StartingPrice.HasValue).ToList();
            if (!servicesWithPrices.Any()) return "Contact for pricing";

            var minPrice = servicesWithPrices.Min(s => s.StartingPrice!.Value);
            var maxPrice = servicesWithPrices.Max(s => s.MaxPrice ?? s.StartingPrice!.Value);

            return $"Starting from ${minPrice:N0}";
        }
    }

    /// <summary>
    /// Gets breadcrumb items for navigation
    /// </summary>
    public List<BreadcrumbDto> Breadcrumbs => new()
    {
        new BreadcrumbDto { Title = "Home", Url = "/" },
        new BreadcrumbDto { Title = "Services", Url = "/Services", IsActive = true }
    };

    // Analytics and Tracking

    /// <summary>
    /// Analytics data for tracking page interactions
    /// </summary>
    public ServicesAnalyticsDto Analytics { get; set; } = new();

    /// <summary>
    /// A/B testing configuration for the services page
    /// </summary>
    public ServicesAbTestDto AbTest { get; set; } = new();
}

/// <summary>
/// ViewModel for service packages/pricing tiers
/// </summary>
public class ServicePackageViewModel
{
    public string PackageName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string PriceDisplay { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public PricingModel PricingModel { get; set; }
    public List<string> Features { get; set; } = new();
    public List<string> NotIncluded { get; set; } = new();
    public string DeliveryTime { get; set; } = string.Empty;
    public int Revisions { get; set; }
    public bool IsRecommended { get; set; }
    public bool IsPopular { get; set; }
    public string CtaText { get; set; } = "Get Started";
    public string CtaUrl { get; set; } = "/Contact";
    public string BadgeText { get; set; } = string.Empty;
    public string BadgeColor { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}

/// <summary>
/// DTO for service categories with additional metadata
/// </summary>
public class ServiceCategoryDto
{
    public ServiceCategory Category { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconClass { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int ServiceCount { get; set; }
    public string PriceRange { get; set; } = string.Empty;
    public List<string> PopularServices { get; set; } = new();
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO for FAQ items with additional context
/// </summary>
public class ServiceFaqDto
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public ServiceCategory Category { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<string> RelatedServices { get; set; } = new();
    public bool IsPopular { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>
/// DTO for workflow/process steps
/// </summary>
public class ProcessStepDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconClass { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int StepNumber { get; set; }
    public string Duration { get; set; } = string.Empty;
    public List<string> Deliverables { get; set; } = new();
    public List<string> RequiredFromClient { get; set; } = new();
    public bool IsOptional { get; set; }
}

/// <summary>
/// DTO for services hero section
/// </summary>
public class ServicesHeroDto
{
    public string Title { get; set; } = "Professional Creative Services";
    public string Subtitle { get; set; } = "Bringing Your Vision to Life";
    public string Description { get; set; } = "From concept to completion, we deliver exceptional results that exceed expectations.";
    public string BackgroundImage { get; set; } = "/images/services/hero-bg.jpg";
    public string VideoUrl { get; set; } = string.Empty;
    public string CtaText { get; set; } = "Explore Services";
    public string CtaUrl { get; set; } = "#services";
    public string SecondaryCtaText { get; set; } = "View Portfolio";
    public string SecondaryCtaUrl { get; set; } = "/Work";
    public List<string> KeyBenefits { get; set; } = new();
    public List<StatisticDto> Statistics { get; set; } = new();
}

/// <summary>
/// DTO for call-to-action section
/// </summary>
public class ServicesCtaDto
{
    public string Title { get; set; } = "Ready to Get Started?";
    public string Description { get; set; } = "Let's discuss your project and find the perfect solution for your needs.";
    public string PrimaryButtonText { get; set; } = "Start Your Project";
    public string PrimaryButtonUrl { get; set; } = "/Contact";
    public string SecondaryButtonText { get; set; } = "Schedule Consultation";
    public string SecondaryButtonUrl { get; set; } = "/Contact?type=consultation";
    public string BackgroundImage { get; set; } = string.Empty;
    public bool ShowContactForm { get; set; }
    public List<string> ContactMethods { get; set; } = new();
    public string ContactNote { get; set; } = "Free consultation • No obligation • Quick response";
}

/// <summary>
/// DTO for service statistics and metrics
/// </summary>
public class StatisticDto
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string IconClass { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsAnimated { get; set; } = true;
}

/// <summary>
/// DTO for services page analytics
/// </summary>
public class ServicesAnalyticsDto
{
    public string PageView { get; set; } = "services_page_view";
    public string ServiceCategoryClick { get; set; } = "service_category_click";
    public string ServiceCardClick { get; set; } = "service_card_click";
    public string CtaClick { get; set; } = "services_cta_click";
    public string ContactFormOpen { get; set; } = "contact_form_open";
    public string FaqExpand { get; set; } = "faq_expand";
    public Dictionary<string, string> CustomEvents { get; set; } = new();
}

/// <summary>
/// DTO for A/B testing configuration
/// </summary>
public class ServicesAbTestDto
{
    public string TestName { get; set; } = string.Empty;
    public string Variant { get; set; } = "control";
    public Dictionary<string, object> TestConfig { get; set; } = new();
    public bool IsActive { get; set; }
}

/// <summary>
/// Filter DTO for services page
/// </summary>
public class ServiceFilterDto
{
    public List<ServiceCategory>? Categories { get; set; }
    public List<PricingModel>? PricingModels { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SearchQuery { get; set; }
    public bool? IsFeatured { get; set; }
    public string SortBy { get; set; } = "featured";
    public bool ShowPackages { get; set; }
    public bool ShowFaq { get; set; } = true;
    public bool ShowTestimonials { get; set; } = true;
    public bool ShowProcess { get; set; } = true;
}