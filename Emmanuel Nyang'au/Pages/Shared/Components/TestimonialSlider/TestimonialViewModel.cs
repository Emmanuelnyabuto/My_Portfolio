using System;
using System.Collections.Generic;

namespace PortfolioSite.Pages.Shared.Components.TestimonialSlider;

/// <summary>
/// ViewModel for testimonial slider component
/// </summary>
public class TestimonialSliderViewModel
{
    public string DisplayType { get; set; } = "slider";
    public string ComponentId { get; set; } = "";
    public List<TestimonialDto> Testimonials { get; set; } = new();
    public TestimonialSliderConfiguration Configuration { get; set; } = new();
    public TestimonialDisplayOptions DisplayOptions { get; set; } = new();
    public TestimonialFilterCriteria FilterCriteria { get; set; } = new();
    public TestimonialStatsDto Statistics { get; set; } = new();
    public TestimonialSchemaData SchemaData { get; set; } = new();

    // Helper properties
    public bool HasTestimonials => Testimonials.Any();
    public bool ShowEmptyState => !HasTestimonials;
    public bool IsSlider => DisplayType == "slider";
    public bool IsCarousel => DisplayType == "carousel";
    public bool IsGrid => DisplayType == "grid";
    public bool ShowStatistics => Statistics.TotalTestimonials > 0;

    public string SliderCssClass => $"testimonial-slider testimonial-{DisplayType} {Configuration.CssClass}".Trim();
    public string SlidesContainerClass => DisplayType switch
    {
        "grid" => "grid grid-cols-1 md:grid-cols-2 gap-6",
        "cards" => "grid grid-cols-1 lg:grid-cols-2 gap-8",
        "minimal" => "grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4",
        _ => "testimonial-slides"
    };

    public double AverageRating => Statistics.AverageRating;
    public string AverageRatingDisplay => AverageRating.ToString("F1");
    public int TotalReviews => Statistics.TotalTestimonials;
}

/// <summary>
/// Configuration for testimonial slider display
/// </summary>
public class TestimonialSliderConfiguration
{
    public string DisplayType { get; set; } = "slider";
    public string Title { get; set; } = "Client Testimonials";
    public string Subtitle { get; set; } = "";
    public string CssClass { get; set; } = "";
    public bool EnableTransitions { get; set; } = true;
    public bool ShowViewAll { get; set; } = true;
    public string ViewAllUrl { get; set; } = "/Testimonials";
    public int SlidesPerView { get; set; } = 1;
    public Dictionary<string, int> BreakpointSettings { get; set; } = new();
    public string ErrorMessage { get; set; } = "";
}

/// <summary>
/// Display options for testimonial slider
/// </summary>
public class TestimonialDisplayOptions
{
    public bool ShowRatings { get; set; } = true;
    public bool ShowPhotos { get; set; } = true;
    public bool ShowCompanyLogos { get; set; } = true;
    public bool ShowNavigation { get; set; } = true;
    public bool ShowIndicators { get; set; } = true;
    public bool AutoPlay { get; set; } = true;
    public int AutoPlayInterval { get; set; } = 5000;
    public bool EnableAnalytics { get; set; } = true;
    public bool ShowProjectType { get; set; } = true;
    public bool ShowDate { get; set; } = false;
    public bool ShowWorkDescription { get; set; } = false;
    public bool EnableHoverPause { get; set; } = true;
    public bool ShowQuotes { get; set; } = true;
}

/// <summary>
/// Filter criteria for testimonials
/// </summary>
public class TestimonialFilterCriteria
{
    public string FilterBy { get; set; } = "featured";
    public ProjectType? ProjectType { get; set; }
    public int MinRating { get; set; } = 4;
    public int Count { get; set; } = 5;
    public string Source { get; set; } = "";
}

/// <summary>
/// Schema markup data for testimonials
/// </summary>
public class TestimonialSchemaData
{
    public List<ReviewSchema> Reviews { get; set; } = new();
    public AggregateRatingSchema? AggregateRating { get; set; }
}

/// <summary>
/// Review schema for structured data
/// </summary>
public class ReviewSchema
{
    public RatingSchema ReviewRating { get; set; } = new();
    public PersonSchema Author { get; set; } = new();
    public string ReviewBody { get; set; } = "";
    public DateTime DatePublished { get; set; }
    public OrganizationSchema Publisher { get; set; } = new();
}

/// <summary>
/// Rating schema for structured data
/// </summary>
public class RatingSchema
{
    public double RatingValue { get; set; }
    public int BestRating { get; set; } = 5;
    public int WorstRating { get; set; } = 1;
}

/// <summary>
/// Person schema for structured data
/// </summary>
public class PersonSchema
{
    public string Name { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public OrganizationSchema? WorksFor { get; set; }
}

/// <summary>
/// Organization schema for structured data
/// </summary>
public class OrganizationSchema
{
    public string Name { get; set; } = "";
    public string? Logo { get; set; }
}

/// <summary>
/// Aggregate rating schema for structured data
/// </summary>
public class AggregateRatingSchema
{
    public double RatingValue { get; set; }
    public int ReviewCount { get; set; }
    public int BestRating { get; set; } = 5;
    public int WorstRating { get; set; } = 1;
}