using PortfolioSite.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Models.Entities;

/// <summary>
/// Represents a portfolio project
/// </summary>
public class Project
{
    /// <summary>
    /// Unique identifier for the project
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Project title
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// URL-friendly slug for the project
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// Brief description of the project
    /// </summary>
    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Detailed project overview (supports HTML)
    /// </summary>
    public string DetailedDescription { get; set; } = string.Empty;

    /// <summary>
    /// Type of project (Video, Design, Development, etc.)
    /// </summary>
    public ProjectType Type { get; set; }

    /// <summary>
    /// Current status of the project
    /// </summary>
    public ProjectStatus Status { get; set; } = ProjectStatus.Completed;

    /// <summary>
    /// Client information
    /// </summary>
    public Client Client { get; set; } = new();

    /// <summary>
    /// Project start date
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Project completion date
    /// </summary>
    public DateTime? CompletionDate { get; set; }

    /// <summary>
    /// Featured image/thumbnail URL
    /// </summary>
    [StringLength(500)]
    public string FeaturedImage { get; set; } = string.Empty;

    /// <summary>
    /// Additional project images
    /// </summary>
    public List<string> Images { get; set; } = new();

    /// <summary>
    /// Project video URLs (demo videos, final output, etc.)
    /// </summary>
    public List<string> Videos { get; set; } = new();

    /// <summary>
    /// Live project URL (for web projects or published content)
    /// </summary>
    [StringLength(500)]
    public string LiveUrl { get; set; } = string.Empty;

    /// <summary>
    /// GitHub repository URL (for development projects)
    /// </summary>
    [StringLength(500)]
    public string GitHubUrl { get; set; } = string.Empty;

    /// <summary>
    /// Tools and technologies used
    /// </summary>
    public List<string> Tools { get; set; } = new();

    /// <summary>
    /// Skills demonstrated in this project
    /// </summary>
    public List<string> Skills { get; set; } = new();

    /// <summary>
    /// Project metrics and results
    /// </summary>
    public ProjectMetrics Metrics { get; set; } = new();

    /// <summary>
    /// Challenges faced during the project
    /// </summary>
    public List<string> Challenges { get; set; } = new();

    /// <summary>
    /// Solutions implemented
    /// </summary>
    public List<string> Solutions { get; set; } = new();

    /// <summary>
    /// Key learnings from the project
    /// </summary>
    public List<string> Learnings { get; set; } = new();

    /// <summary>
    /// Tags for categorization and filtering
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// Whether this project should be featured prominently
    /// </summary>
    public bool IsFeatured { get; set; }

    /// <summary>
    /// Whether this project is publicly visible
    /// </summary>
    public bool IsPublished { get; set; } = true;

    /// <summary>
    /// Display order for sorting projects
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
    /// Date the project was created in the system
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date the project was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Computed properties for display

    /// <summary>
    /// Gets the project duration in a readable format
    /// </summary>
    public string Duration
    {
        get
        {
            if (!CompletionDate.HasValue)
                return "Ongoing";

            var duration = CompletionDate.Value - StartDate;

            return duration.TotalDays switch
            {
                < 1 => "1 day",
                < 7 => $"{Math.Ceiling(duration.TotalDays)} days",
                < 30 => $"{Math.Ceiling(duration.TotalDays / 7)} weeks",
                _ => $"{Math.Ceiling(duration.TotalDays / 30)} months"
            };
        }
    }

    /// <summary>
    /// Gets the primary image for display
    /// </summary>
    public string DisplayImage => !string.IsNullOrEmpty(FeaturedImage) ? FeaturedImage : Images.FirstOrDefault() ?? "/images/placeholder-project.jpg";

    /// <summary>
    /// Gets the project type as a display-friendly string
    /// </summary>
    public string TypeDisplay => Type switch
    {
        ProjectType.VideoProduction => "Video Production",
        ProjectType.VideoEditing => "Video Editing",
        ProjectType.ColorGrading => "Color Grading",
        ProjectType.MotionGraphics => "Motion Graphics",
        ProjectType.BrandIdentity => "Brand Identity",
        ProjectType.WebDesign => "Web Design",
        ProjectType.PrintDesign => "Print Design",
        ProjectType.WebDevelopment => "Web Development",
        ProjectType.MobileApp => "Mobile App",
        ProjectType.DesktopApp => "Desktop App",
        ProjectType.SocialMedia => "Social Media",
        ProjectType.DigitalMarketing => "Digital Marketing",
        ProjectType.ContentStrategy => "Content Strategy",
        ProjectType.AudioProduction => "Audio Production",
        ProjectType.LiveStreaming => "Live Streaming",
        _ => "Other"
    };

    /// <summary>
    /// Gets a comma-separated string of tools used
    /// </summary>
    public string ToolsDisplay => string.Join(", ", Tools);

    /// <summary>
    /// Gets the year the project was completed (for grouping)
    /// </summary>
    public int Year => (CompletionDate ?? StartDate).Year;
}

/// <summary>
/// Project metrics and measurable results
/// </summary>
public class ProjectMetrics
{
    /// <summary>
    /// View count (for video projects)
    /// </summary>
    public long? Views { get; set; }

    /// <summary>
    /// Engagement rate (for social media projects)
    /// </summary>
    public double? EngagementRate { get; set; }

    /// <summary>
    /// Conversion rate (for marketing projects)
    /// </summary>
    public double? ConversionRate { get; set; }

    /// <summary>
    /// ROI percentage (for business projects)
    /// </summary>
    public double? ROI { get; set; }

    /// <summary>
    /// Budget or project value
    /// </summary>
    public decimal? Budget { get; set; }

    /// <summary>
    /// Time to completion (in hours)
    /// </summary>
    public int? HoursSpent { get; set; }

    /// <summary>
    /// Client satisfaction score (1-10)
    /// </summary>
    public int? SatisfactionScore { get; set; }

    /// <summary>
    /// Custom metrics as key-value pairs
    /// </summary>
    public Dictionary<string, string> CustomMetrics { get; set; } = new();

    /// <summary>
    /// Gets the primary metric for display
    /// </summary>
    public string PrimaryMetric
    {
        get
        {
            if (Views.HasValue && Views > 0)
                return $"{Views:N0} views";

            if (EngagementRate.HasValue)
                return $"{EngagementRate:P1} engagement";

            if (ConversionRate.HasValue)
                return $"{ConversionRate:P1} conversion rate";

            if (ROI.HasValue)
                return $"{ROI:P0} ROI";

            if (SatisfactionScore.HasValue)
                return $"{SatisfactionScore}/10 client satisfaction";

            return string.Empty;
        }
    }
}