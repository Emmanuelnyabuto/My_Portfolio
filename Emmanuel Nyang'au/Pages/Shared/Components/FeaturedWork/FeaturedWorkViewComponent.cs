using Microsoft.AspNetCore.Mvc;
using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;
using PortfolioSite.Models.ViewModels;
using PortfolioSite.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PortfolioSite.Pages.Shared.Components.FeaturedWork;

/// <summary>
/// View component for displaying featured work/projects throughout the site
/// </summary>
public class FeaturedWorkViewComponent : ViewComponent
{
    private readonly IProjectService _projectService;
    private readonly ILogger<FeaturedWorkViewComponent> _logger;
    private readonly IConfiguration _configuration;

    public FeaturedWorkViewComponent(
        IProjectService projectService,
        ILogger<FeaturedWorkViewComponent> logger,
        IConfiguration configuration)
    {
        _projectService = projectService;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Invoke the featured work component
    /// </summary>
    /// <param name="displayType">Type of display (grid, carousel, list, cards)</param>
    /// <param name="count">Number of projects to show</param>
    /// <param name="filterBy">Filter criteria (featured, recent, type, etc.)</param>
    /// <param name="projectType">Specific project type to filter by</param>
    /// <param name="source">Source context for analytics</param>
    /// <param name="title">Custom section title</param>
    /// <param name="subtitle">Custom section subtitle</param>
    /// <param name="showViewAll">Whether to show "View All" link</param>
    /// <param name="viewAllUrl">Custom URL for "View All" link</param>
    /// <param name="cssClass">Additional CSS classes</param>
    /// <param name="enableLazyLoading">Whether to enable lazy loading</param>
    /// <param name="showMetrics">Whether to show project metrics</param>
    /// <param name="showTags">Whether to show project tags</param>
    /// <param name="enableAnalytics">Whether to enable click tracking</param>
    /// <returns>Featured work view</returns>
    public async Task<IViewComponentResult> InvokeAsync(
        string displayType = "grid",
        int count = 6,
        string filterBy = "featured",
        ProjectType? projectType = null,
        string source = "",
        string title = "",
        string subtitle = "",
        bool showViewAll = true,
        string viewAllUrl = "/Work",
        string cssClass = "",
        bool enableLazyLoading = true,
        bool showMetrics = true,
        bool showTags = true,
        bool enableAnalytics = true)
    {
        try
        {
            var projects = await GetFilteredProjects(filterBy, projectType, count);

            var viewModel = new FeaturedWorkViewModel
            {
                DisplayType = displayType,
                Projects = projects,
                Configuration = BuildConfiguration(displayType, title, subtitle, showViewAll, viewAllUrl, cssClass),
                FilterCriteria = new FeaturedWorkFilter
                {
                    FilterBy = filterBy,
                    ProjectType = projectType,
                    Count = count,
                    Source = !string.IsNullOrEmpty(source) ? source : ViewContext.RouteData.Values["page"]?.ToString() ?? "Unknown"
                },
                DisplayOptions = new FeaturedWorkDisplayOptions
                {
                    EnableLazyLoading = enableLazyLoading,
                    ShowMetrics = showMetrics,
                    ShowTags = showTags,
                    EnableAnalytics = enableAnalytics
                },
                ComponentId = $"featured-work-{Guid.NewGuid():N}",
                ProjectTypes = await GetAvailableProjectTypes(),
                TotalProjectsCount = await _projectService.GetTotalProjectsCountAsync()
            };

            // Add analytics context
            viewModel.AnalyticsContext = new FeaturedWorkAnalytics
            {
                ComponentId = viewModel.ComponentId,
                DisplayType = displayType,
                FilterBy = filterBy,
                Source = viewModel.FilterCriteria.Source,
                ProjectCount = projects.Count
            };

            _logger.LogDebug("FeaturedWork component invoked: DisplayType={DisplayType}, Count={Count}, Filter={FilterBy}",
                displayType, count, filterBy);

            return View(GetViewName(displayType), viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invoking FeaturedWork component: DisplayType={DisplayType}, FilterBy={FilterBy}",
                displayType, filterBy);

            // Return minimal fallback
            var fallbackModel = new FeaturedWorkViewModel
            {
                DisplayType = "error",
                Projects = new List<ProjectSummaryDto>(),
                Configuration = new FeaturedWorkConfiguration
                {
                    Title = "Featured Work",
                    ErrorMessage = "Unable to load projects at this time."
                }
            };

            return View("Error", fallbackModel);
        }
    }

    /// <summary>
    /// Get filtered projects based on criteria
    /// </summary>
    private async Task<List<ProjectSummaryDto>> GetFilteredProjects(string filterBy, ProjectType? projectType, int count)
    {
        var filter = new ProjectFilterDto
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

        // Apply additional filters based on filterBy parameter
        switch (filterBy.ToLower())
        {
            case "featured":
                filter.IsFeatured = true;
                break;
            case "recent":
                filter.SortBy = "newest";
                break;
            case "popular":
                filter.SortBy = "popular";
                break;
            case "video":
                filter.Types = new List<ProjectType>
                {
                    ProjectType.VideoProduction,
                    ProjectType.VideoEditing,
                    ProjectType.ColorGrading,
                    ProjectType.MotionGraphics
                };
                break;
            case "design":
                filter.Types = new List<ProjectType>
                {
                    ProjectType.BrandIdentity,
                    ProjectType.WebDesign,
                    ProjectType.PrintDesign
                };
                break;
            case "development":
                filter.Types = new List<ProjectType>
                {
                    ProjectType.WebDevelopment,
                    ProjectType.MobileApp,
                    ProjectType.DesktopApp
                };
                break;
        }

        var result = await _projectService.GetProjectsAsync(filter);
        return result.Projects.ToList();
    }

    /// <summary>
    /// Get available project types for filtering
    /// </summary>
    private async Task<List<ProjectTypeInfo>> GetAvailableProjectTypes()
    {
        try
        {
            var types = await _projectService.GetProjectTypesWithCountsAsync();
            return types.Select(t => new ProjectTypeInfo
            {
                Type = t.Key,
                Name = t.Key.GetDisplayName(),
                Count = t.Value,
                IconClass = GetProjectTypeIcon(t.Key)
            }).ToList();
        }
        catch
        {
            // Fallback to enum values
            return Enum.GetValues<ProjectType>()
                .Select(pt => new ProjectTypeInfo
                {
                    Type = pt,
                    Name = pt.GetDisplayName(),
                    Count = 0,
                    IconClass = GetProjectTypeIcon(pt)
                })
                .ToList();
        }
    }

    /// <summary>
    /// Build component configuration
    /// </summary>
    private FeaturedWorkConfiguration BuildConfiguration(
        string displayType,
        string title,
        string subtitle,
        bool showViewAll,
        string viewAllUrl,
        string cssClass)
    {
        return new FeaturedWorkConfiguration
        {
            DisplayType = displayType,
            Title = !string.IsNullOrEmpty(title) ? title : GetDefaultTitle(displayType),
            Subtitle = !string.IsNullOrEmpty(subtitle) ? subtitle : GetDefaultSubtitle(displayType),
            ShowViewAll = showViewAll,
            ViewAllUrl = viewAllUrl,
            CssClass = cssClass,
            ShowFilters = _configuration.GetValue<bool>("Features:EnableAdvancedSearch", true),
            EnableTransitions = _configuration.GetValue<bool>("Features:EnableImageOptimization", true),
            GridColumns = GetGridColumns(displayType),
            ItemSpacing = GetItemSpacing(displayType)
        };
    }

    /// <summary>
    /// Get default title based on display type
    /// </summary>
    private string GetDefaultTitle(string displayType) => displayType switch
    {
        "carousel" => "Featured Projects",
        "grid" => "Recent Work",
        "list" => "Project Portfolio",
        "cards" => "Our Work",
        "masonry" => "Creative Showcase",
        _ => "Featured Work"
    };

    /// <summary>
    /// Get default subtitle based on display type
    /// </summary>
    private string GetDefaultSubtitle(string displayType) => displayType switch
    {
        "carousel" => "Explore our most impactful projects",
        "grid" => "A selection of our latest creative work",
        "list" => "Comprehensive project portfolio",
        "cards" => "Showcasing exceptional results",
        "masonry" => "Creative excellence in every project",
        _ => "Showcasing our creative expertise"
    };

    /// <summary>
    /// Get sort order based on filter type
    /// </summary>
    private string GetSortOrder(string filterBy) => filterBy.ToLower() switch
    {
        "featured" => "featured",
        "recent" => "newest",
        "popular" => "popular",
        "alphabetical" => "alphabetical",
        _ => "featured"
    };

    /// <summary>
    /// Get view name based on display type
    /// </summary>
    private string GetViewName(string displayType) => displayType.ToLower() switch
    {
        "carousel" => "Carousel",
        "grid" => "Grid",
        "list" => "List",
        "cards" => "Cards",
        "masonry" => "Masonry",
        "minimal" => "Minimal",
        "hero" => "Hero",
        "error" => "Error",
        _ => "Default"
    };

    /// <summary>
    /// Get grid columns based on display type
    /// </summary>
    private int GetGridColumns(string displayType) => displayType.ToLower() switch
    {
        "grid" => 3,
        "cards" => 2,
        "masonry" => 3,
        "minimal" => 4,
        _ => 3
    };

    /// <summary>
    /// Get item spacing based on display type
    /// </summary>
    private string GetItemSpacing(string displayType) => displayType.ToLower() switch
    {
        "grid" => "gap-8",
        "cards" => "gap-6",
        "list" => "space-y-6",
        "masonry" => "gap-6",
        "minimal" => "gap-4",
        _ => "gap-6"
    };

    /// <summary>
    /// Get icon class for project type
    /// </summary>
    private string GetProjectTypeIcon(ProjectType projectType) => projectType switch
    {
        ProjectType.VideoProduction => "fas fa-video",
        ProjectType.VideoEditing => "fas fa-cut",
        ProjectType.ColorGrading => "fas fa-palette",
        ProjectType.MotionGraphics => "fas fa-play-circle",
        ProjectType.BrandIdentity => "fas fa-paint-brush",
        ProjectType.WebDesign => "fas fa-desktop",
        ProjectType.WebDevelopment => "fas fa-code",
        ProjectType.MobileApp => "fas fa-mobile-alt",
        ProjectType.DesktopApp => "fas fa-laptop",
        ProjectType.PrintDesign => "fas fa-print",
        ProjectType.SocialMedia => "fas fa-share-alt",
        ProjectType.DigitalMarketing => "fas fa-bullhorn",
        ProjectType.ContentStrategy => "fas fa-lightbulb",
        ProjectType.AudioProduction => "fas fa-microphone",
        ProjectType.LiveStreaming => "fas fa-broadcast-tower",
        _ => "fas fa-folder"
    };
}

/// <summary>
/// Configuration for featured work display
/// </summary>
public class FeaturedWorkConfiguration
{
    public string DisplayType { get; set; } = "grid";
    public string Title { get; set; } = "Featured Work";
    public string Subtitle { get; set; } = "";
    public bool ShowViewAll { get; set; } = true;
    public string ViewAllUrl { get; set; } = "/Work";
    public string CssClass { get; set; } = "";
    public bool ShowFilters { get; set; } = false;
    public bool EnableTransitions { get; set; } = true;
    public int GridColumns { get; set; } = 3;
    public string ItemSpacing { get; set; } = "gap-6";
    public string ErrorMessage { get; set; } = "";
}

/// <summary>
/// Filter criteria for featured work
/// </summary>
public class FeaturedWorkFilter
{
    public string FilterBy { get; set; } = "featured";
    public ProjectType? ProjectType { get; set; }
    public int Count { get; set; } = 6;
    public string Source { get; set; } = "";
}

/// <summary>
/// Display options for featured work
/// </summary>
public class FeaturedWorkDisplayOptions
{
    public bool EnableLazyLoading { get; set; } = true;
    public bool ShowMetrics { get; set; } = true;
    public bool ShowTags { get; set; } = true;
    public bool EnableAnalytics { get; set; } = true;
    public bool ShowProjectType { get; set; } = true;
    public bool ShowClient { get; set; } = true;
    public bool ShowDate { get; set; } = false;
    public bool ShowDescription { get; set; } = true;
    public bool EnableHoverEffects { get; set; } = true;
}

/// <summary>
/// Analytics context for featured work
/// </summary>
public class FeaturedWorkAnalytics
{
    public string ComponentId { get; set; } = "";
    public string DisplayType { get; set; } = "";
    public string FilterBy { get; set; } = "";
    public string Source { get; set; } = "";
    public int ProjectCount { get; set; }
    public Dictionary<string, string> CustomProperties { get; set; } = new();
}

/// <summary>
/// Project type information
/// </summary>
public class ProjectTypeInfo
{
    public ProjectType Type { get; set; }
    public string Name { get; set; } = "";
    public int Count { get; set; }
    public string IconClass { get; set; } = "";
}

/// <summary>
/// ViewModel for featured work component
/// </summary>
public class FeaturedWorkViewModel
{
    public string DisplayType { get; set; } = "grid";
    public string ComponentId { get; set; } = "";
    public List<ProjectSummaryDto> Projects { get; set; } = new();
    public FeaturedWorkConfiguration Configuration { get; set; } = new();
    public FeaturedWorkFilter FilterCriteria { get; set; } = new();
    public FeaturedWorkDisplayOptions DisplayOptions { get; set; } = new();
    public FeaturedWorkAnalytics AnalyticsContext { get; set; } = new();
    public List<ProjectTypeInfo> ProjectTypes { get; set; } = new();
    public int TotalProjectsCount { get; set; }

    // Helper properties
    public bool HasProjects => Projects.Any();
    public bool ShowEmptyState => !HasProjects;
    public string EmptyStateMessage => FilterCriteria.ProjectType.HasValue
        ? $"No {FilterCriteria.ProjectType.Value.GetDisplayName().ToLower()} projects found."
        : "No projects found.";

    public string GridClasses => Configuration.DisplayType.ToLower() switch
    {
        "grid" => $"grid grid-cols-1 md:grid-cols-2 lg:grid-cols-{Configuration.GridColumns} {Configuration.ItemSpacing}",
        "cards" => $"grid grid-cols-1 lg:grid-cols-{Configuration.GridColumns} {Configuration.ItemSpacing}",
        "masonry" => $"columns-1 md:columns-2 lg:columns-{Configuration.GridColumns} {Configuration.ItemSpacing}",
        "minimal" => $"grid grid-cols-2 md:grid-cols-3 lg:grid-cols-{Configuration.GridColumns} {Configuration.ItemSpacing}",
        _ => $"grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 {Configuration.ItemSpacing}"
    };
}