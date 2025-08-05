using PortfolioSite.Models.Enums;
using System;
using System.Collections.Generic;

namespace PortfolioSite.Models.DTOs;

/// <summary>
/// Data Transfer Object for Project information
/// </summary>
public class ProjectDto
{
    /// <summary>
    /// Unique identifier for the project
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Project title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// URL-friendly slug for the project
    /// </summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// Brief description of the project
    /// </summary>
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
    /// Display-friendly project type name
    /// </summary>
    public string TypeDisplay { get; set; } = string.Empty;

    /// <summary>
    /// Current status of the project
    /// </summary>
    public ProjectStatus Status { get; set; }

    /// <summary>
    /// Client information
    /// </summary>
    public ClientDto Client { get; set; } = new();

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
    public string FeaturedImage { get; set; } = string.Empty;

    /// <summary>
    /// Additional project images
    /// </summary>
    public List<string> Images { get; set; } = new();

    /// <summary>
    /// Project video URLs
    /// </summary>
    public List<string> Videos { get; set; } = new();

    /// <summary>
    /// Live project URL
    /// </summary>
    public string LiveUrl { get; set; } = string.Empty;

    /// <summary>
    /// GitHub repository URL
    /// </summary>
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
    public ProjectMetricsDto Metrics { get; set; } = new();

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
    public bool IsPublished { get; set; }

    /// <summary>
    /// Display order for sorting projects
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// SEO meta title
    /// </summary>
    public string? MetaTitle { get; set; }

    /// <summary>
    /// SEO meta description
    /// </summary>
    public string? MetaDescription { get; set; }

    /// <summary>
    /// SEO keywords
    /// </summary>
    public string? MetaKeywords { get; set; }

    // Computed properties for display

    /// <summary>
    /// Gets the project duration in a readable format
    /// </summary>
    public string Duration { get; set; } = string.Empty;

    /// <summary>
    /// Gets the primary image for display
    /// </summary>
    public string DisplayImage { get; set; } = string.Empty;

    /// <summary>
    /// Gets a comma-separated string of tools used
    /// </summary>
    public string ToolsDisplay { get; set; } = string.Empty;

    /// <summary>
    /// Gets the year the project was completed
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Date the project was created in the system
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date the project was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// DTO for project metrics and measurable results
/// </summary>
public class ProjectMetricsDto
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
    public string PrimaryMetric { get; set; } = string.Empty;
}

/// <summary>
/// DTO for client information
/// </summary>
public class ClientDto
{
    /// <summary>
    /// Client name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Client industry
    /// </summary>
    public string Industry { get; set; } = string.Empty;

    /// <summary>
    /// Client website
    /// </summary>
    public string Website { get; set; } = string.Empty;

    /// <summary>
    /// Client logo URL
    /// </summary>
    public string LogoUrl { get; set; } = string.Empty;

    /// <summary>
    /// Whether client allows public display
    /// </summary>
    public bool IsPublic { get; set; }
}

/// <summary>
/// Simplified DTO for project listings and cards
/// </summary>
public class ProjectSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProjectType Type { get; set; }
    public string TypeDisplay { get; set; } = string.Empty;
    public string FeaturedImage { get; set; } = string.Empty;
    public string DisplayImage { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public bool IsFeatured { get; set; }
    public DateTime? CompletionDate { get; set; }
    public int Year { get; set; }
    public string Duration { get; set; } = string.Empty;
    public ClientDto Client { get; set; } = new();
    public string PrimaryMetric { get; set; } = string.Empty;
    public List<string> Tools { get; set; } = new();
    public string ToolsDisplay { get; set; } = string.Empty;
}

/// <summary>
/// DTO for project filtering and search requests
/// </summary>
public class ProjectFilterDto
{
    /// <summary>
    /// Filter by project type
    /// </summary>
    public List<ProjectType>? Types { get; set; }

    /// <summary>
    /// Filter by tags
    /// </summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// Filter by tools used
    /// </summary>
    public List<string>? Tools { get; set; }

    /// <summary>
    /// Filter by year
    /// </summary>
    public List<int>? Years { get; set; }

    /// <summary>
    /// Filter by client industry
    /// </summary>
    public List<string>? Industries { get; set; }

    /// <summary>
    /// Only show featured projects
    /// </summary>
    public bool? IsFeatured { get; set; }

    /// <summary>
    /// Search query for title, description, tags
    /// </summary>
    public string? SearchQuery { get; set; }

    /// <summary>
    /// Sort order (newest, oldest, featured, alphabetical)
    /// </summary>
    public string SortBy { get; set; } = "newest";

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; set; } = 12;

    /// <summary>
    /// Current page number
    /// </summary>
    public int Page { get; set; } = 1;
}