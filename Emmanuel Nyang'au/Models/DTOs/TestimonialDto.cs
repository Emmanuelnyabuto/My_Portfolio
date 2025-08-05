using PortfolioSite.Models.Enums;
using System;
using System.Collections.Generic;

namespace PortfolioSite.Models.DTOs;

/// <summary>
/// Data Transfer Object for Testimonial information
/// </summary>
public class TestimonialDto
{
    /// <summary>
    /// Unique identifier for the testimonial
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the person giving the testimonial
    /// </summary>
    public string ClientName { get; set; } = string.Empty;

    /// <summary>
    /// Job title of the testimonial giver
    /// </summary>
    public string JobTitle { get; set; } = string.Empty;

    /// <summary>
    /// Company name
    /// </summary>
    public string Company { get; set; } = string.Empty;

    /// <summary>
    /// Industry the company operates in
    /// </summary>
    public string Industry { get; set; } = string.Empty;

    /// <summary>
    /// Company website URL
    /// </summary>
    public string CompanyWebsite { get; set; } = string.Empty;

    /// <summary>
    /// Company logo URL
    /// </summary>
    public string CompanyLogo { get; set; } = string.Empty;

    /// <summary>
    /// Client's profile photo URL
    /// </summary>
    public string ClientPhoto { get; set; } = string.Empty;

    /// <summary>
    /// The testimonial content/quote
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Rating given by the client (1-5 stars)
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// Type of project this testimonial relates to
    /// </summary>
    public ProjectType ProjectType { get; set; }

    /// <summary>
    /// Display-friendly project type name
    /// </summary>
    public string ProjectTypeDisplay { get; set; } = string.Empty;

    /// <summary>
    /// Reference to the specific project (if applicable)
    /// </summary>
    public int? ProjectId { get; set; }

    /// <summary>
    /// Project title (if linked to a specific project)
    /// </summary>
    public string? ProjectTitle { get; set; }

    /// <summary>
    /// Tags for categorization
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// Location of the client/company
    /// </summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Whether this testimonial should be featured prominently
    /// </summary>
    public bool IsFeatured { get; set; }

    /// <summary>
    /// Whether this testimonial is approved for public display
    /// </summary>
    public bool IsApproved { get; set; }

    /// <summary>
    /// Whether this testimonial is publicly visible
    /// </summary>
    public bool IsPublished { get; set; } = true;

    /// <summary>
    /// Display order for sorting testimonials
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Date when the testimonial was given
    /// </summary>
    public DateTime TestimonialDate { get; set; }

    /// <summary>
    /// Date when the testimonial was added to the system
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date when the testimonial was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Additional context about the work done
    /// </summary>
    public string WorkDescription { get; set; } = string.Empty;

    /// <summary>
    /// Results achieved for the client
    /// </summary>
    public string ResultsAchieved { get; set; } = string.Empty;

    /// <summary>
    /// Duration of the project collaboration
    /// </summary>
    public string ProjectDuration { get; set; } = string.Empty;

    /// <summary>
    /// Source of the testimonial (email, LinkedIn, etc.)
    /// </summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// Whether client consented to use their name and photo
    /// </summary>
    public bool HasConsent { get; set; } = true;

    /// <summary>
    /// LinkedIn profile URL of the testimonial giver
    /// </summary>
    public string LinkedInProfile { get; set; } = string.Empty;

    // Computed properties for display

    /// <summary>
    /// Gets the full client designation (name, title, company)
    /// </summary>
    public string FullDesignation { get; set; } = string.Empty;

    /// <summary>
    /// Gets the testimonial age in a readable format
    /// </summary>
    public string TimeAgo { get; set; } = string.Empty;

    /// <summary>
    /// Gets the rating as a string of stars
    /// </summary>
    public string StarRating { get; set; } = string.Empty;

    /// <summary>
    /// Gets a truncated version of the content for previews
    /// </summary>
    public string ContentPreview { get; set; } = string.Empty;

    /// <summary>
    /// Whether the testimonial has associated media (photo, logo)
    /// </summary>
    public bool HasMedia { get; set; }
}

/// <summary>
/// Simplified DTO for testimonial listings and cards
/// </summary>
public class TestimonialSummaryDto
{
    public int Id { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string CompanyLogo { get; set; } = string.Empty;
    public string ClientPhoto { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentPreview { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string StarRating { get; set; } = string.Empty;
    public ProjectType ProjectType { get; set; }
    public string ProjectTypeDisplay { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public bool IsFeatured { get; set; }
    public DateTime TestimonialDate { get; set; }
    public string TimeAgo { get; set; } = string.Empty;
    public string FullDesignation { get; set; } = string.Empty;
    public bool HasMedia { get; set; }
}

/// <summary>
/// DTO for creating or updating testimonials
/// </summary>
public class CreateTestimonialDto
{
    public string ClientName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string CompanyWebsite { get; set; } = string.Empty;
    public string CompanyLogo { get; set; } = string.Empty;
    public string ClientPhoto { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int Rating { get; set; } = 5;
    public ProjectType ProjectType { get; set; }
    public int? ProjectId { get; set; }
    public List<string> Tags { get; set; } = new();
    public string Location { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public DateTime TestimonialDate { get; set; } = DateTime.UtcNow;
    public string WorkDescription { get; set; } = string.Empty;
    public string ResultsAchieved { get; set; } = string.Empty;
    public string ProjectDuration { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public bool HasConsent { get; set; } = true;
    public string LinkedInProfile { get; set; } = string.Empty;
}

/// <summary>
/// DTO for testimonial filtering and search requests
/// </summary>
public class TestimonialFilterDto
{
    /// <summary>
    /// Filter by project type
    /// </summary>
    public List<ProjectType>? Types { get; set; }

    /// <summary>
    /// Filter by rating
    /// </summary>
    public List<int>? Ratings { get; set; }

    /// <summary>
    /// Filter by tags
    /// </summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// Filter by industry
    /// </summary>
    public List<string>? Industries { get; set; }

    /// <summary>
    /// Only show featured testimonials
    /// </summary>
    public bool? IsFeatured { get; set; }

    /// <summary>
    /// Only show testimonials with media (photos/logos)
    /// </summary>
    public bool? HasMedia { get; set; }

    /// <summary>
    /// Search query for content, client name, company
    /// </summary>
    public string? SearchQuery { get; set; }

    /// <summary>
    /// Sort order (newest, oldest, rating, featured)
    /// </summary>
    public string SortBy { get; set; } = "newest";

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Current page number
    /// </summary>
    public int Page { get; set; } = 1;
}

/// <summary>
/// DTO for testimonial statistics and analytics
/// </summary>
public class TestimonialStatsDto
{
    public int TotalTestimonials { get; set; }
    public double AverageRating { get; set; }
    public int FeaturedCount { get; set; }
    public Dictionary<ProjectType, int> ByProjectType { get; set; } = new();
    public Dictionary<int, int> ByRating { get; set; } = new();
    public Dictionary<string, int> ByIndustry { get; set; } = new();
    public List<string> TopTags { get; set; } = new();
    public DateTime LastTestimonialDate { get; set; }
}