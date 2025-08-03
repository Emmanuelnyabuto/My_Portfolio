using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Models.Entities;

/// <summary>
/// Represents a client testimonial or review
/// </summary>
public class Testimonial
{
    /// <summary>
    /// Unique identifier for the testimonial
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The testimonial content/quote
    /// </summary>
    [Required]
    [StringLength(1000)]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Name of the person giving the testimonial
    /// </summary>
    [Required]
    [StringLength(100)]
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>
    /// Job title of the testimonial author
    /// </summary>
    [StringLength(100)]
    public string AuthorTitle { get; set; } = string.Empty;

    /// <summary>
    /// Company/organization of the testimonial author
    /// </summary>
    [StringLength(100)]
    public string AuthorCompany { get; set; } = string.Empty;

    /// <summary>
    /// Photo/avatar URL of the testimonial author
    /// </summary>
    [StringLength(500)]
    public string AuthorPhoto { get; set; } = string.Empty;

    /// <summary>
    /// Email of the testimonial author (for verification, not displayed)
    /// </summary>
    [StringLength(200)]
    public string AuthorEmail { get; set; } = string.Empty;

    /// <summary>
    /// LinkedIn profile of the testimonial author
    /// </summary>
    [StringLength(200)]
    public string AuthorLinkedIn { get; set; } = string.Empty;

    /// <summary>
    /// Rating given by the client (1-5 stars)
    /// </summary>
    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    /// <summary>
    /// ID of the related project (if applicable)
    /// </summary>
    public int? ProjectId { get; set; }

    /// <summary>
    /// Related project (navigation property)
    /// </summary>
    public Project? Project { get; set; }

    /// <summary>
    /// ID of the related client
    /// </summary>
    public int? ClientId { get; set; }

    /// <summary>
    /// Related client (navigation property)
    /// </summary>
    public Client? Client { get; set; }

    /// <summary>
    /// Category/type of testimonial
    /// </summary>
    public TestimonialCategory Category { get; set; } = TestimonialCategory.General;

    /// <summary>
    /// Tags for categorization
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// Whether this testimonial should be featured prominently
    /// </summary>
    public bool IsFeatured { get; set; }

    /// <summary>
    /// Whether this testimonial is approved for display
    /// </summary>
    public bool IsApproved { get; set; } = true;

    /// <summary>
    /// Whether this testimonial is currently published
    /// </summary>
    public bool IsPublished { get; set; } = true;

    /// <summary>
    /// Display order for sorting testimonials
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Source of the testimonial (website, email, LinkedIn, etc.)
    /// </summary>
    [StringLength(100)]
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// URL to the original testimonial source (if available)
    /// </summary>
    [StringLength(500)]
    public string SourceUrl { get; set; } = string.Empty;

    /// <summary>
    /// Date when the testimonial was given
    /// </summary>
    public DateTime TestimonialDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date when the testimonial was added to the system
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date when the testimonial was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Permission status for using this testimonial
    /// </summary>
    public TestimonialPermission Permission { get; set; } = TestimonialPermission.Granted;

    /// <summary>
    /// Internal notes about the testimonial (not displayed)
    /// </summary>
    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;

    // Computed properties for display

    /// <summary>
    /// Gets the author's full designation (name, title, company)
    /// </summary>
    public string AuthorDesignation
    {
        get
        {
            var parts = new List<string>();

            if (!string.IsNullOrEmpty(AuthorTitle))
                parts.Add(AuthorTitle);

            if (!string.IsNullOrEmpty(AuthorCompany))
                parts.Add(AuthorCompany);

            return parts.Count > 0 ? string.Join(" at ", parts) : string.Empty;
        }
    }

    /// <summary>
    /// Gets the testimonial content truncated for display
    /// </summary>
    /// <param name="maxLength">Maximum length for truncation</param>
    /// <returns>Truncated content with ellipsis if needed</returns>
    public string GetTruncatedContent(int maxLength = 150)
    {
        if (Content.Length <= maxLength)
            return Content;

        var truncated = Content.Substring(0, maxLength);
        var lastSpace = truncated.LastIndexOf(' ');

        if (lastSpace > 0)
            truncated = truncated.Substring(0, lastSpace);

        return truncated + "...";
    }

    /// <summary>
    /// Gets the rating as a string of stars
    /// </summary>
    public string StarRating => new string('★', Rating) + new string('☆', 5 - Rating);

    /// <summary>
    /// Gets the testimonial age in a readable format
    /// </summary>
    public string TimeAgo
    {
        get
        {
            var timeSpan = DateTime.UtcNow - TestimonialDate;

            return timeSpan.TotalDays switch
            {
                < 1 => "Today",
                < 7 => $"{(int)timeSpan.TotalDays} days ago",
                < 30 => $"{(int)(timeSpan.TotalDays / 7)} weeks ago",
                < 365 => $"{(int)(timeSpan.TotalDays / 30)} months ago",
                _ => $"{(int)(timeSpan.TotalDays / 365)} years ago"
            };
        }
    }

    /// <summary>
    /// Gets the author's display photo or a placeholder
    /// </summary>
    public string DisplayPhoto => !string.IsNullOrEmpty(AuthorPhoto) ? AuthorPhoto : "/images/testimonials/placeholder-avatar.png";

    /// <summary>
    /// Gets the category as a display-friendly string
    /// </summary>
    public string CategoryDisplay => Category switch
    {
        TestimonialCategory.General => "General",
        TestimonialCategory.VideoProduction => "Video Production",
        TestimonialCategory.Design => "Design",
        TestimonialCategory.Development => "Development",
        TestimonialCategory.Marketing => "Marketing",
        TestimonialCategory.Audio => "Audio",
        TestimonialCategory.Consulting => "Consulting",
        _ => "General"
    };

    /// <summary>
    /// Determines if this testimonial can be displayed publicly
    /// </summary>
    public bool CanDisplay => IsApproved && IsPublished && Permission == TestimonialPermission.Granted;
}

/// <summary>
/// Enumeration of testimonial categories
/// </summary>
public enum TestimonialCategory
{
    General = 1,
    VideoProduction = 2,
    Design = 3,
    Development = 4,
    Marketing = 5,
    Audio = 6,
    Consulting = 7
}

/// <summary>
/// Enumeration of testimonial permission status
/// </summary>
public enum TestimonialPermission
{
    Pending = 1,      // Permission not yet requested/granted
    Granted = 2,      // Permission granted to use publicly
    Restricted = 3,   // Limited permission (e.g., name only, no photo)
    Denied = 4        // Permission denied
}