using Microsoft.AspNetCore.Mvc;
using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;
using PortfolioSite.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PortfolioSite.Pages.Shared.Components.TestimonialSlider;

/// <summary>
/// View component for displaying testimonial sliders throughout the site
/// </summary>
public class TestimonialSliderViewComponent : ViewComponent
{
    private readonly ITestimonialService _testimonialService;
    private readonly ILogger<TestimonialSliderViewComponent> _logger;
    private readonly IConfiguration _configuration;

    public TestimonialSliderViewComponent(
        ITestimonialService testimonialService,
        ILogger<TestimonialSliderViewComponent> logger,
        IConfiguration configuration)
    {
        _testimonialService = testimonialService;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Invoke the testimonial slider component
    /// </summary>
    /// <param name="displayType">Type of display (slider, carousel, grid, cards)</param>
    /// <param name="count">Number of testimonials to show</param>
    /// <param name="filterBy">Filter criteria (featured, recent, rating, type)</param>
    /// <param name="projectType">Specific project type to filter by</param>
    /// <param name="minRating">Minimum rating filter</param>
    /// <param name="source">Source context for analytics</param>
    /// <param name="title">Custom section title</param>
    /// <param name="subtitle">Custom section subtitle</param>
    /// <param name="showRatings">Whether to show star ratings</param>
    /// <param name="showPhotos">Whether to show client photos</param>
    /// <param name="showCompanyLogos">Whether to show company logos</param>
    /// <param name="autoPlay">Whether to auto-advance slides</param>
    /// <param name="autoPlayInterval">Auto-play interval in milliseconds</param>
    /// <param name="showNavigation">Whether to show navigation arrows</param>
    /// <param name="showIndicators">Whether to show dot indicators</param>
    /// <param name="cssClass">Additional CSS classes</param>
    /// <param name="enableAnalytics">Whether to enable interaction tracking</param>
    /// <returns>Testimonial slider view</returns>
    public async Task<IViewComponentResult> InvokeAsync(
        string displayType = "slider",
        int count = 5,
        string filterBy = "featured",
        ProjectType? projectType = null,
        int minRating = 4,
        string source = "",
        string title = "",
        string subtitle = "",
        bool showRatings = true,
        bool showPhotos = true,
        bool showCompanyLogos = true,
        bool autoPlay = true,
        int autoPlayInterval = 5000,
        bool showNavigation = true,
        bool showIndicators = true,
        string cssClass = "",
        bool enableAnalytics = true)
    {
        try
        {
            var testimonials = await GetFilteredTestimonials(filterBy, projectType, minRating, count);

            var viewModel = new TestimonialSliderViewModel
            {
                DisplayType = displayType,
                Testimonials = testimonials,
                Configuration = BuildConfiguration(displayType, title, subtitle, cssClass),
                DisplayOptions = new TestimonialDisplayOptions
                {
                    ShowRatings = showRatings,
                    ShowPhotos = showPhotos,
                    ShowCompanyLogos = showCompanyLogos,
                    ShowNavigation = showNavigation,
                    ShowIndicators = showIndicators,
                    AutoPlay = autoPlay,
                    AutoPlayInterval = autoPlayInterval,
                    EnableAnalytics = enableAnalytics
                },
                FilterCriteria = new TestimonialFilterCriteria
                {
                    FilterBy = filterBy,
                    ProjectType = projectType,
                    MinRating = minRating,
                    Count = count,
                    Source = !string.IsNullOrEmpty(source) ? source : ViewContext.RouteData.Values["page"]?.ToString() ?? "Unknown"
                },
                ComponentId = $"testimonial-slider-{Guid.NewGuid():N[..8]}",
                Statistics = await GetTestimonialStatistics()
            };

            // Add schema markup data
            viewModel.SchemaData = BuildSchemaMarkup(testimonials);

            _logger.LogDebug("TestimonialSlider component invoked: DisplayType={DisplayType}, Count={Count}, Filter={FilterBy}",
                displayType, count, filterBy);

            return View(GetViewName(displayType), viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invoking TestimonialSlider component: DisplayType={DisplayType}, FilterBy={FilterBy}",
                displayType, filterBy);

            // Return minimal fallback
            var fallbackModel = new TestimonialSliderViewModel
            {
                DisplayType = "error",
                Testimonials = new List<TestimonialDto>(),
                Configuration = new TestimonialSliderConfiguration
                {
                    Title = "Client Testimonials",
                    ErrorMessage = "Unable to load testimonials at this time."
                }
            };

            return View("Error", fallbackModel);
        }
    }

    /// <summary>
    /// Get filtered testimonials based on criteria
    /// </summary>
    private async Task<List<TestimonialDto>> GetFilteredTestimonials(
        string filterBy,
        ProjectType? projectType,
        int minRating,
        int count)
    {
        var filter = new TestimonialFilterDto
        {
            Page = 1,
            PageSize = count,
            SortBy = GetSortOrder(filterBy)
        };

        // Apply project type filter
        if (projectType.HasValue)
        {
            filter.Types = new List<ProjectType> { projectType.Value };
        }

        // Apply rating filter
        if (minRating > 0)
        {
            filter.Ratings = Enumerable.Range(minRating, 5 - minRating + 1).ToList();
        }

        // Apply additional filters based on filterBy parameter
        switch (filterBy.ToLower())
        {
            case "featured":
                filter.IsFeatured = true;
                break;
            case "recent":
                filter.SortBy = "newest";
                break;
            case "highest-rated":
                filter.SortBy = "rating";
                filter.Ratings = new List<int> { 5 };
                break;
            case "with-photos":
                filter.HasMedia = true;
                break;
        }

        var result = await _testimonialService.GetTestimonialsAsync(filter);
        return result.Testimonials.ToList();
    }

    /// <summary>
    /// Get testimonial statistics for display
    /// </summary>
    private async Task<TestimonialStatsDto> GetTestimonialStatistics()
    {
        try
        {
            return await _testimonialService.GetTestimonialStatisticsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load testimonial statistics");
            return new TestimonialStatsDto
            {
                TotalTestimonials = 0,
                AverageRating = 5.0
            };
        }
    }

    /// <summary>
    /// Build component configuration
    /// </summary>
    private TestimonialSliderConfiguration BuildConfiguration(
        string displayType,
        string title,
        string subtitle,
        string cssClass)
    {
        return new TestimonialSliderConfiguration
        {
            DisplayType = displayType,
            Title = !string.IsNullOrEmpty(title) ? title : GetDefaultTitle(displayType),
            Subtitle = !string.IsNullOrEmpty(subtitle) ? subtitle : GetDefaultSubtitle(displayType),
            CssClass = cssClass,
            EnableTransitions = _configuration.GetValue<bool>("Features:EnableImageOptimization", true),
            ShowViewAll = true,
            ViewAllUrl = "/Testimonials",
            SlidesPerView = GetSlidesPerView(displayType),
            BreakpointSettings = GetBreakpointSettings(displayType)
        };
    }

    /// <summary>
    /// Build schema markup for testimonials
    /// </summary>
    private TestimonialSchemaData BuildSchemaMarkup(List<TestimonialDto> testimonials)
    {
        return new TestimonialSchemaData
        {
            Reviews = testimonials.Select(t => new ReviewSchema
            {
                ReviewRating = new RatingSchema
                {
                    RatingValue = t.Rating,
                    BestRating = 5,
                    WorstRating = 1
                },
                Author = new PersonSchema
                {
                    Name = t.ClientName,
                    JobTitle = t.JobTitle,
                    WorksFor = !string.IsNullOrEmpty(t.Company) ? new OrganizationSchema
                    {
                        Name = t.Company,
                        Logo = t.CompanyLogo
                    } : null
                },
                ReviewBody = t.Content,
                DatePublished = t.TestimonialDate,
                Publisher = new OrganizationSchema
                {
                    Name = _configuration["Seo:SiteTitle"] ?? "Portfolio",
                    Logo = _configuration["Seo:OpenGraph:DefaultImage"]
                }
            }).ToList(),
            AggregateRating = testimonials.Any() ? new AggregateRatingSchema
            {
                RatingValue = testimonials.Average(t => t.Rating),
                ReviewCount = testimonials.Count,
                BestRating = 5,
                WorstRating = 1
            } : null
        };
    }

    /// <summary>
    /// Get default title based on display type
    /// </summary>
    private string GetDefaultTitle(string displayType) => displayType switch
    {
        "slider" => "What Clients Say",
        "carousel" => "Client Testimonials",
        "grid" => "Client Reviews",
        "cards" => "Success Stories",
        "minimal" => "Testimonials",
        _ => "Client Testimonials"
    };

    /// <summary>
    /// Get default subtitle based on display type
    /// </summary>
    private string GetDefaultSubtitle(string displayType) => displayType switch
    {
        "slider" => "Hear from our satisfied clients",
        "carousel" => "Real feedback from real clients",
        "grid" => "What our clients think about our work",
        "cards" => "Stories of success and collaboration",
        "minimal" => "Client feedback",
        _ => "Feedback from clients we've worked with"
    };

    /// <summary>
    /// Get sort order based on filter type
    /// </summary>
    private string GetSortOrder(string filterBy) => filterBy.ToLower() switch
    {
        "featured" => "featured",
        "recent" => "newest",
        "highest-rated" => "rating",
        "with-photos" => "newest",
        _ => "featured"
    };

    /// <summary>
    /// Get view name based on display type
    /// </summary>
    private string GetViewName(string displayType) => displayType.ToLower() switch
    {
        "slider" => "Default",
        "carousel" => "Carousel",
        "grid" => "Grid",
        "cards" => "Cards",
        "minimal" => "Minimal",
        "error" => "Error",
        _ => "Default"
    };

    /// <summary>
    /// Get slides per view based on display type
    /// </summary>
    private int GetSlidesPerView(string displayType) => displayType.ToLower() switch
    {
        "slider" => 1,
        "carousel" => 3,
        "grid" => 2,
        "cards" => 2,
        "minimal" => 4,
        _ => 1
    };

    /// <summary>
    /// Get responsive breakpoint settings
    /// </summary>
    private Dictionary<string, int> GetBreakpointSettings(string displayType) => displayType.ToLower() switch
    {
        "carousel" => new Dictionary<string, int>
        {
            ["mobile"] = 1,
            ["tablet"] = 2,
            ["desktop"] = 3
        },
        "grid" => new Dictionary<string, int>
        {
            ["mobile"] = 1,
            ["tablet"] = 1,
            ["desktop"] = 2
        },
        "cards" => new Dictionary<string, int>
        {
            ["mobile"] = 1,
            ["tablet"] = 2,
            ["desktop"] = 2
        },
        "minimal" => new Dictionary<string, int>
        {
            ["mobile"] = 2,
            ["tablet"] = 3,
            ["desktop"] = 4
        },
        _ => new Dictionary<string, int>
        {
            ["mobile"] = 1,
            ["tablet"] = 1,
            ["desktop"] = 1
        }
    };
}