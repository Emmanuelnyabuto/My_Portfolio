using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Models.DTOs;

/// <summary>
/// Data Transfer Object for Contact Request information
/// </summary>
public class ContactRequestDto
{
    /// <summary>
    /// Unique identifier for the contact request
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the person making the inquiry
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the inquirer
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Phone number (optional)
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Company or organization name (optional)
    /// </summary>
    public string Company { get; set; } = string.Empty;

    /// <summary>
    /// Job title of the inquirer (optional)
    /// </summary>
    public string JobTitle { get; set; } = string.Empty;

    /// <summary>
    /// Type of project they're inquiring about
    /// </summary>
    public ProjectType ProjectType { get; set; }

    /// <summary>
    /// Display-friendly project type name
    /// </summary>
    public string ProjectTypeDisplay { get; set; } = string.Empty;

    /// <summary>
    /// Budget range for the project
    /// </summary>
    public BudgetRange BudgetRange { get; set; }

    /// <summary>
    /// Display-friendly budget range
    /// </summary>
    public string BudgetRangeDisplay { get; set; } = string.Empty;

    /// <summary>
    /// Desired timeline for the project
    /// </summary>
    public ProjectTimeline Timeline { get; set; }

    /// <summary>
    /// Display-friendly timeline
    /// </summary>
    public string TimelineDisplay { get; set; } = string.Empty;

    /// <summary>
    /// Subject line for the inquiry
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Message content from the inquirer
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// How they heard about your services
    /// </summary>
    public string ReferralSource { get; set; } = string.Empty;

    /// <summary>
    /// Priority level assigned to this inquiry
    /// </summary>
    public ContactPriority Priority { get; set; }

    /// <summary>
    /// Current status of the inquiry
    /// </summary>
    public ContactStatus Status { get; set; }

    /// <summary>
    /// Tags for categorization and follow-up
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// IP address of the submitter
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// User agent string
    /// </summary>
    public string UserAgent { get; set; } = string.Empty;

    /// <summary>
    /// Referrer URL
    /// </summary>
    public string Referrer { get; set; } = string.Empty;

    /// <summary>
    /// Whether the inquirer wants to subscribe to newsletter
    /// </summary>
    public bool SubscribeToNewsletter { get; set; }

    /// <summary>
    /// Whether they agree to be contacted for marketing
    /// </summary>
    public bool MarketingConsent { get; set; }

    /// <summary>
    /// Date and time when the inquiry was submitted
    /// </summary>
    public DateTime SubmittedAt { get; set; }

    /// <summary>
    /// Date and time when the inquiry was first read/opened
    /// </summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>
    /// Date and time when the inquiry was responded to
    /// </summary>
    public DateTime? RespondedAt { get; set; }

    /// <summary>
    /// Date and time when the inquiry was marked as completed
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Follow-up notes and communication history
    /// </summary>
    public List<ContactNoteDto> Notes { get; set; } = new();

    /// <summary>
    /// Estimated project value based on budget range and type
    /// </summary>
    public decimal? EstimatedValue { get; set; }

    /// <summary>
    /// Lead score (1-100) based on various factors
    /// </summary>
    public int LeadScore { get; set; }

    /// <summary>
    /// Whether this inquiry has been marked as spam
    /// </summary>
    public bool IsSpam { get; set; }

    /// <summary>
    /// Whether an auto-reply was sent
    /// </summary>
    public bool AutoReplySent { get; set; }

    /// <summary>
    /// Source of the contact form
    /// </summary>
    public string Source { get; set; } = "Contact Form";

    /// <summary>
    /// UTM campaign parameters
    /// </summary>
    public UtmParametersDto? UtmParameters { get; set; }

    // Computed properties for display

    /// <summary>
    /// Gets the full name and company designation
    /// </summary>
    public string FullDesignation { get; set; } = string.Empty;

    /// <summary>
    /// Gets the inquiry age in a readable format
    /// </summary>
    public string TimeAgo { get; set; } = string.Empty;

    /// <summary>
    /// Determines if this inquiry requires urgent attention
    /// </summary>
    public bool IsUrgent { get; set; }

    /// <summary>
    /// Determines if this inquiry is still pending response
    /// </summary>
    public bool IsPending { get; set; }

    /// <summary>
    /// Gets the response time if responded to
    /// </summary>
    public string ResponseTime { get; set; } = string.Empty;

    /// <summary>
    /// Gets the status as a CSS class for styling
    /// </summary>
    public string StatusCssClass { get; set; } = string.Empty;
    public string PriorityCssClass { get; set; } = string.Empty;
    public int LeadScore { get; set; }
    public List<string> Tags { get; set; } = new();
}

/// <summary>
/// DTO for contact note information
/// </summary>
public class ContactNoteDto
{
    /// <summary>
    /// Unique identifier for the note
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The note content
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Type of communication/note
    /// </summary>
    public ContactNoteType Type { get; set; }

    /// <summary>
    /// Display-friendly note type
    /// </summary>
    public string TypeDisplay { get; set; } = string.Empty;

    /// <summary>
    /// Who created this note
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// When the note was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Time ago format for display
    /// </summary>
    public string TimeAgo { get; set; } = string.Empty;

    /// <summary>
    /// Whether this note is visible to the client
    /// </summary>
    public bool IsClientVisible { get; set; }
}

/// <summary>
/// DTO for creating a new contact note
/// </summary>
public class CreateContactNoteDto
{
    [Required(ErrorMessage = "Note content is required")]
    [StringLength(1000, ErrorMessage = "Note content cannot exceed 1000 characters")]
    public string Content { get; set; } = string.Empty;

    public ContactNoteType Type { get; set; } = ContactNoteType.Internal;

    [StringLength(100, ErrorMessage = "Created by cannot exceed 100 characters")]
    public string CreatedBy { get; set; } = string.Empty;

    public bool IsClientVisible { get; set; }
}

/// <summary>
/// DTO for UTM parameters
/// </summary>
public class UtmParametersDto
{
    [StringLength(100)]
    public string Source { get; set; } = string.Empty;     // utm_source

    [StringLength(100)]
    public string Medium { get; set; } = string.Empty;     // utm_medium

    [StringLength(100)]
    public string Campaign { get; set; } = string.Empty;   // utm_campaign

    [StringLength(100)]
    public string Term { get; set; } = string.Empty;       // utm_term

    [StringLength(100)]
    public string Content { get; set; } = string.Empty;    // utm_content

    /// <summary>
    /// Gets a formatted string representation of the UTM parameters
    /// </summary>
    public string DisplayString
    {
        get
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(Source)) parts.Add($"Source: {Source}");
            if (!string.IsNullOrEmpty(Medium)) parts.Add($"Medium: {Medium}");
            if (!string.IsNullOrEmpty(Campaign)) parts.Add($"Campaign: {Campaign}");
            return string.Join(" | ", parts);
        }
    }
}

/// <summary>
/// DTO for contact request filtering and search
/// </summary>
public class ContactRequestFilterDto
{
    /// <summary>
    /// Filter by project type
    /// </summary>
    public List<ProjectType>? Types { get; set; }

    /// <summary>
    /// Filter by budget range
    /// </summary>
    public List<BudgetRange>? BudgetRanges { get; set; }

    /// <summary>
    /// Filter by timeline
    /// </summary>
    public List<ProjectTimeline>? Timelines { get; set; }

    /// <summary>
    /// Filter by priority
    /// </summary>
    public List<ContactPriority>? Priorities { get; set; }

    /// <summary>
    /// Filter by status
    /// </summary>
    public List<ContactStatus>? Statuses { get; set; }

    /// <summary>
    /// Filter by tags
    /// </summary>
    public List<string>? Tags { get; set; }

    /// <summary>
    /// Filter by date range - start date
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Filter by date range - end date
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Only show urgent inquiries
    /// </summary>
    public bool? IsUrgent { get; set; }

    /// <summary>
    /// Only show pending inquiries
    /// </summary>
    public bool? IsPending { get; set; }

    /// <summary>
    /// Only show unread inquiries
    /// </summary>
    public bool? IsUnread { get; set; }

    /// <summary>
    /// Minimum lead score
    /// </summary>
    public int? MinLeadScore { get; set; }

    /// <summary>
    /// Search query for name, email, company, subject, message
    /// </summary>
    public string? SearchQuery { get; set; }

    /// <summary>
    /// Sort order (newest, oldest, priority, score, status)
    /// </summary>
    public string SortBy { get; set; } = "newest";

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Current page number
    /// </summary>
    public int Page { get; set; } = 1;
}

/// <summary>
/// DTO for contact request statistics and analytics
/// </summary>
public class ContactRequestStatsDto
{
    public int TotalRequests { get; set; }
    public int NewRequests { get; set; }
    public int PendingRequests { get; set; }
    public int CompletedRequests { get; set; }
    public int SpamRequests { get; set; }
    public double AverageLeadScore { get; set; }
    public double ResponseTimeHours { get; set; }
    public Dictionary<ProjectType, int> ByProjectType { get; set; } = new();
    public Dictionary<BudgetRange, int> ByBudgetRange { get; set; } = new();
    public Dictionary<ContactPriority, int> ByPriority { get; set; } = new();
    public Dictionary<string, int> ByReferralSource { get; set; } = new();
    public Dictionary<string, int> MonthlyTrends { get; set; } = new();
    public List<string> TopTags { get; set; } = new();
    public DateTime LastContactDate { get; set; }
}

/// <summary>
/// DTO for updating contact request status and priority
/// </summary>
public class UpdateContactRequestDto
{
    public ContactStatus? Status { get; set; }
    public ContactPriority? Priority { get; set; }
    public List<string>? Tags { get; set; }
    public decimal? EstimatedValue { get; set; }
    public int? LeadScore { get; set; }
    public bool? IsSpam { get; set; }
} { get; set; } = string.Empty;

/// <summary>
/// Gets the priority as a CSS class for styling
/// </summary>
public string PriorityCssClass { get; set; } = string.Empty;
}

/// <summary>
/// DTO for creating a new contact request (from contact form)
/// </summary>
public class CreateContactRequestDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
    public string Email { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Phone number cannot exceed 50 characters")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters")]
    public string Company { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Job title cannot exceed 100 characters")]
    public string JobTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a project type")]
    public ProjectType ProjectType { get; set; }

    public BudgetRange BudgetRange { get; set; }

    public ProjectTimeline Timeline { get; set; }

    [Required(ErrorMessage = "Subject is required")]
    [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required")]
    [StringLength(2000, ErrorMessage = "Message cannot exceed 2000 characters")]
    [MinLength(10, ErrorMessage = "Message must be at least 10 characters")]
    public string Message { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Referral source cannot exceed 100 characters")]
    public string ReferralSource { get; set; } = string.Empty;

    public bool SubscribeToNewsletter { get; set; }

    public bool MarketingConsent { get; set; }

    // Hidden fields populated by the system
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public string Referrer { get; set; } = string.Empty;
    public string Source { get; set; } = "Contact Form";
    public UtmParametersDto? UtmParameters { get; set; }
}

/// <summary>
/// Simplified DTO for contact request listings
/// </summary>
public class ContactRequestSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public ProjectType ProjectType { get; set; }
    public string ProjectTypeDisplay { get; set; } = string.Empty;
    public BudgetRange BudgetRange { get; set; }
    public string BudgetRangeDisplay { get; set; } = string.Empty;
    public ContactPriority Priority { get; set; }
    public ContactStatus Status { get; set; }
    public bool IsUrgent { get; set; }
    public bool IsPending { get; set; }
    public DateTime SubmittedAt { get; set; }
    public string TimeAgo { get; set; } = string.Empty;
    public string FullDesignation { get; set; } = string.Empty;
    public string StatusCssClass