using PortfolioSite.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Models.Entities;

/// <summary>
/// Represents a contact form submission or inquiry
/// </summary>
public class ContactRequest
{
    /// <summary>
    /// Unique identifier for the contact request
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Name of the person making the inquiry
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the inquirer
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Phone number (optional)
    /// </summary>
    [StringLength(50)]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Company or organization name (optional)
    /// </summary>
    [StringLength(100)]
    public string Company { get; set; } = string.Empty;

    /// <summary>
    /// Job title of the inquirer (optional)
    /// </summary>
    [StringLength(100)]
    public string JobTitle { get; set; } = string.Empty;

    /// <summary>
    /// Type of project they're inquiring about
    /// </summary>
    public ProjectType ProjectType { get; set; }

    /// <summary>
    /// Budget range for the project
    /// </summary>
    public BudgetRange BudgetRange { get; set; }

    /// <summary>
    /// Desired timeline for the project
    /// </summary>
    public ProjectTimeline Timeline { get; set; }

    /// <summary>
    /// Subject line for the inquiry
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Message content from the inquirer
    /// </summary>
    [Required]
    [StringLength(2000)]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// How they heard about your services
    /// </summary>
    [StringLength(100)]
    public string ReferralSource { get; set; } = string.Empty;

    /// <summary>
    /// Priority level assigned to this inquiry
    /// </summary>
    public ContactPriority Priority { get; set; } = ContactPriority.Normal;

    /// <summary>
    /// Current status of the inquiry
    /// </summary>
    public ContactStatus Status { get; set; } = ContactStatus.New;

    /// <summary>
    /// Tags for categorization and follow-up
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// IP address of the submitter (for security/analytics)
    /// </summary>
    [StringLength(50)]
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// User agent string (for analytics)
    /// </summary>
    [StringLength(500)]
    public string UserAgent { get; set; } = string.Empty;

    /// <summary>
    /// Referrer URL (where they came from)
    /// </summary>
    [StringLength(500)]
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
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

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
    public List<ContactNote> Notes { get; set; } = new();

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
    /// Source of the contact form (website page, campaign, etc.)
    /// </summary>
    [StringLength(100)]
    public string Source { get; set; } = "Contact Form";

    /// <summary>
    /// UTM campaign parameters (if from marketing campaign)
    /// </summary>
    public UtmParameters? UtmParameters { get; set; }

    // Computed properties for display and business logic

    /// <summary>
    /// Gets the full name and company designation
    /// </summary>
    public string FullDesignation
    {
        get
        {
            var parts = new List<string> { Name };

            if (!string.IsNullOrEmpty(JobTitle))
                parts.Add(JobTitle);

            if (!string.IsNullOrEmpty(Company))
                parts.Add($"at {Company}");

            return string.Join(", ", parts);
        }
    }

    /// <summary>
    /// Gets the inquiry age in a readable format
    /// </summary>
    public string TimeAgo
    {
        get
        {
            var timeSpan = DateTime.UtcNow - SubmittedAt;

            return timeSpan.TotalMinutes switch
            {
                < 1 => "Just now",
                < 60 => $"{(int)timeSpan.TotalMinutes} minutes ago",
                < 1440 => $"{(int)timeSpan.TotalHours} hours ago",
                < 10080 => $"{(int)timeSpan.TotalDays} days ago",
                _ => SubmittedAt.ToString("MMM dd, yyyy")
            };
        }
    }

    /// <summary>
    /// Determines if this inquiry requires urgent attention
    /// </summary>
    public bool IsUrgent => Priority == ContactPriority.Urgent ||
                           Timeline == ProjectTimeline.ASAP ||
                           BudgetRange >= BudgetRange.TwentyFiveToFiftyK;

    /// <summary>
    /// Determines if this inquiry is still pending response
    /// </summary>
    public bool IsPending => Status == ContactStatus.New || Status == ContactStatus.InProgress;

    /// <summary>
    /// Gets the response time if responded to
    /// </summary>
    public string ResponseTime
    {
        get
        {
            if (!RespondedAt.HasValue) return "Not responded";

            var responseTime = RespondedAt.Value - SubmittedAt;

            return responseTime.TotalHours switch
            {
                < 1 => $"{(int)responseTime.TotalMinutes} minutes",
                < 24 => $"{(int)responseTime.TotalHours} hours",
                _ => $"{(int)responseTime.TotalDays} days"
            };
        }
    }

    /// <summary>
    /// Gets the status as a CSS class for styling
    /// </summary>
    public string StatusCssClass => Status switch
    {
        ContactStatus.New => "status-new",
        ContactStatus.InProgress => "status-progress",
        ContactStatus.Responded => "status-responded",
        ContactStatus.Completed => "status-completed",
        ContactStatus.Closed => "status-closed",
        ContactStatus.Spam => "status-spam",
        _ => "status-unknown"
    };

    /// <summary>
    /// Gets the priority as a CSS class for styling
    /// </summary>
    public string PriorityCssClass => Priority switch
    {
        ContactPriority.Low => "priority-low",
        ContactPriority.Normal => "priority-normal",
        ContactPriority.High => "priority-high",
        ContactPriority.Urgent => "priority-urgent",
        _ => "priority-normal"
    };
}

/// <summary>
/// Represents a follow-up note or communication record
/// </summary>
public class ContactNote
{
    /// <summary>
    /// Unique identifier for the note
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The note content
    /// </summary>
    [Required]
    [StringLength(1000)]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Type of communication/note
    /// </summary>
    public ContactNoteType Type { get; set; } = ContactNoteType.Internal;

    /// <summary>
    /// Who created this note
    /// </summary>
    [StringLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// When the note was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Whether this note is visible to the client
    /// </summary>
    public bool IsClientVisible { get; set; }
}

/// <summary>
/// UTM parameters for tracking marketing campaigns
/// </summary>
public class UtmParameters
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
}

/// <summary>
/// Enumeration of contact request statuses
/// </summary>
public enum ContactStatus
{
    New = 1,
    InProgress = 2,
    Responded = 3,
    Completed = 4,
    Closed = 5,
    Spam = 6
}

/// <summary>
/// Enumeration of contact note types
/// </summary>
public enum ContactNoteType
{
    Internal = 1,      // Internal note, not visible to client
    Email = 2,         // Email communication
    Phone = 3,         // Phone call record
    Meeting = 4,       // Meeting notes
    Proposal = 5,      // Proposal sent
    Contract = 6,      // Contract related
    Other = 7
}