using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PortfolioSite.Models.ViewModels;

/// <summary>
/// ViewModel for project detail pages
/// </summary>
public class ProjectDetailViewModel
{
    /// <summary>
    /// The main project being displayed
    /// </summary>
    public ProjectDto Project { get; set; } = new();

    /// <summary>
    /// Related projects to show in "You might also like" section
    /// </summary>
    public List<ProjectSummaryDto> RelatedProjects { get; set; } = new();

    /// <summary>
    /// Previous project in the sequence (for navigation)
    /// </summary>
    public ProjectSummaryDto? PreviousProject { get; set; }

    /// <summary>
    /// Next project in the sequence (for navigation)
    /// </summary>
    public ProjectSummaryDto? NextProject { get; set; }

    /// <summary>
    /// Client testimonial related to this project (if available)
    /// </summary>
    public TestimonialDto? ProjectTestimonial { get; set; }

    /// <summary>
    /// Services used for this project
    /// </summary>
    public List<ServiceSummaryDto> RelatedServices { get; set; } = new();

    /// <summary>
    /// Similar projects by project type
    /// </summary>
    public List<ProjectSummaryDto> SimilarProjects { get; set; } = new();

    /// <summary>
    /// Project gallery images with metadata
    /// </summary>
    public List<ProjectImageDto> Gallery { get; set; } = new();

    /// <summary>
    /// Project videos with metadata
    /// </summary>
    public List<ProjectVideoDto> Videos { get; set; } = new();

    /// <summary>
    /// Timeline/process steps for this project
    /// </summary>
    public List<ProjectTimelineDto> Timeline { get; set; } = new();

    /// <summary>
    /// Call-to-action settings for this project
    /// </summary>
    public ProjectCtaDto CallToAction { get; set; } = new();

    // SEO and Meta Properties

    /// <summary>
    /// Page title for SEO
    /// </summary>
    public string PageTitle => !string.IsNullOrEmpty(Project.MetaTitle)
        ? Project.MetaTitle
        : $"{Project.Title} - {Project.TypeDisplay} Portfolio Project";

    /// <summary>
    /// Meta description for SEO
    /// </summary>
    public string MetaDescription => !string.IsNullOrEmpty(Project.MetaDescription)
        ? Project.MetaDescription
        : Project.Description;

    /// <summary>
    /// Keywords for SEO
    /// </summary>
    public string MetaKeywords => !string.IsNullOrEmpty(Project.MetaKeywords)
        ? Project.MetaKeywords
        : string.Join(", ", Project.Tags.Concat(Project.Tools).Concat(Project.Skills));

    /// <summary>
    /// Canonical URL for this project
    /// </summary>
    public string CanonicalUrl { get; set; } = string.Empty;

    /// <summary>
    /// Open Graph image URL
    /// </summary>
    public string OgImage => !string.IsNullOrEmpty(Project.FeaturedImage)
        ? Project.FeaturedImage
        : Project.DisplayImage;

    // Navigation and UI Properties

    /// <summary>
    /// Whether to show the project navigation (prev/next)
    /// </summary>
    public bool ShowNavigation => PreviousProject != null || NextProject != null;

    /// <summary>
    /// Whether to show the related projects section
    /// </summary>
    public bool ShowRelatedProjects => RelatedProjects.Any();

    /// <summary>
    /// Whether to show the testimonial section
    /// </summary>
    public bool ShowTestimonial => ProjectTestimonial != null;

    /// <summary>
    /// Whether to show the project gallery
    /// </summary>
    public bool ShowGallery => Gallery.Any();

    /// <summary>
    /// Whether to show the project videos
    /// </summary>
    public bool ShowVideos => Videos.Any();

    /// <summary>
    /// Whether to show the project timeline
    /// </summary>
    public bool ShowTimeline => Timeline.Any();

    /// <summary>
    /// Whether to show the metrics section
    /// </summary>
    public bool ShowMetrics => !string.IsNullOrEmpty(Project.Metrics.PrimaryMetric) ||
                               Project.Metrics.Views.HasValue ||
                               Project.Metrics.SatisfactionScore.HasValue;

    /// <summary>
    /// Whether this project has external links (live site, GitHub)
    /// </summary>
    public bool HasExternalLinks => !string.IsNullOrEmpty(Project.LiveUrl) ||
                                   !string.IsNullOrEmpty(Project.GitHubUrl);

    // Analytics and Tracking

    /// <summary>
    /// Analytics data for tracking project views
    /// </summary>
    public ProjectAnalyticsDto Analytics { get; set; } = new();

    /// <summary>
    /// Social sharing URLs
    /// </summary>
    public SocialSharingDto SocialSharing { get; set; } = new();

    // Helper Properties

    /// <summary>
    /// Gets the primary hero image for the project
    /// </summary>
    public string HeroImage => Gallery.FirstOrDefault()?.ImageUrl ?? Project.DisplayImage;

    /// <summary>
    /// Gets formatted project duration with context
    /// </summary>
    public string ProjectDurationDisplay
    {
        get
        {
            if (!Project.CompletionDate.HasValue)
                return "Ongoing project";

            var duration = Project.CompletionDate.Value - Project.StartDate;
            var durationText = Project.Duration;
            var completedDate = Project.CompletionDate.Value.ToString("MMMM yyyy");

            return $"{durationText} project completed in {completedDate}";
        }
    }

    /// <summary>
    /// Gets the project type with article (a/an)
    /// </summary>
    public string ProjectTypeWithArticle
    {
        get
        {
            var type = Project.TypeDisplay.ToLower();
            var vowels = new[] { 'a', 'e', 'i', 'o', 'u' };
            var article = vowels.Contains(type[0]) ? "an" : "a";
            return $"{article} {type}";
        }
    }

    /// <summary>
    /// Gets breadcrumb items for navigation
    /// </summary>
    public List<BreadcrumbDto> Breadcrumbs => new()
    {
        new BreadcrumbDto { Title = "Home", Url = "/" },
        new BreadcrumbDto { Title = "Work", Url = "/Work" },
        new BreadcrumbDto { Title = Project.TypeDisplay, Url = $"/Work?type={Project.Type}" },
        new BreadcrumbDto { Title = Project.Title, Url = "", IsActive = true }
    };
}

/// <summary>
/// DTO for project images with metadata
/// </summary>
public class ProjectImageDto
{
    public string ImageUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public string AltText { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>
/// DTO for project videos with metadata
/// </summary>
public class ProjectVideoDto
{
    public string VideoUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty; // YouTube, Vimeo, Direct
    public string EmbedCode { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>
/// DTO for project timeline/process steps
/// </summary>
public class ProjectTimelineDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string IconClass { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>
/// DTO for call-to-action configuration
/// </summary>
public class ProjectCtaDto
{
    public string Title { get; set; } = "Ready to start your project?";
    public string Description { get; set; } = "Let's discuss how we can bring your vision to life.";
    public string ButtonText { get; set; } = "Get Started";
    public string ButtonUrl { get; set; } = "/Contact";
    public string SecondaryButtonText { get; set; } = "View More Work";
    public string SecondaryButtonUrl { get; set; } = "/Work";
    public bool ShowSecondaryButton { get; set; } = true;
}

/// <summary>
/// DTO for project analytics and tracking
/// </summary>
public class ProjectAnalyticsDto
{
    public string ProjectId { get; set; } = string.Empty;
    public string ProjectSlug { get; set; } = string.Empty;
    public string ProjectType { get; set; } = string.Empty;
    public string ViewSource { get; set; } = string.Empty;
    public DateTime ViewTimestamp { get; set; } = DateTime.UtcNow;
    public Dictionary<string, string> CustomProperties { get; set; } = new();
}

/// <summary>
/// DTO for social sharing configuration
/// </summary>
public class SocialSharingDto
{
    public string ProjectUrl { get; set; } = string.Empty;
    public string ProjectTitle { get; set; } = string.Empty;
    public string ProjectDescription { get; set; } = string.Empty;
    public string ProjectImage { get; set; } = string.Empty;

    public string FacebookUrl => $"https://www.facebook.com/sharer/sharer.php?u={Uri.EscapeDataString(ProjectUrl)}";
    public string TwitterUrl => $"https://twitter.com/intent/tweet?url={Uri.EscapeDataString(ProjectUrl)}&text={Uri.EscapeDataString($"Check out this {ProjectTitle}")}&hashtags=portfolio,design,development";
    public string LinkedInUrl => $"https://www.linkedin.com/sharing/share-offsite/?url={Uri.EscapeDataString(ProjectUrl)}";
    public string PinterestUrl => $"https://pinterest.com/pin/create/button/?url={Uri.EscapeDataString(ProjectUrl)}&media={Uri.EscapeDataString(ProjectImage)}&description={Uri.EscapeDataString(ProjectDescription)}";
    public string EmailUrl => $"mailto:?subject={Uri.EscapeDataString($"Check out: {ProjectTitle}")}&body={Uri.EscapeDataString($"I thought you might be interested in this project: {ProjectUrl}")}";
}

/// <summary>
/// DTO for breadcrumb navigation
/// </summary>
public class BreadcrumbDto
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

/// <summary>
/// Simplified service DTO for related services section
/// </summary>
public class ServiceSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ServiceCategory Category { get; set; }
    public string IconClass { get; set; } = string.Empty;
    public string PriceDisplay { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
}