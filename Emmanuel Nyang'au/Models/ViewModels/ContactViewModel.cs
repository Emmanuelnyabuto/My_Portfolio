using PortfolioSite.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Models.ViewModels;

/// <summary>
/// View model for the contact form
/// </summary>
public class ContactViewModel
{
    /// <summary>
    /// Name of the person making the inquiry
    /// </summary>
    [Required(ErrorMessage = "Please enter your name")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the inquirer
    /// </summary>
    [Required(ErrorMessage = "Please enter your email address")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Phone number (optional)
    /// </summary>
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    [StringLength(50, ErrorMessage = "Phone number cannot exceed 50 characters")]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Company or organization name (optional)
    /// </summary>
    [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters")]
    [Display(Name = "Company")]
    public string Company { get; set; } = string.Empty;

    /// <summary>
    /// Job title of the inquirer (optional)
    /// </summary>
    [StringLength(100, ErrorMessage = "Job title cannot exceed 100 characters")]
    [Display(Name = "Job Title")]
    public string JobTitle { get; set; } = string.Empty;

    /// <summary>
    /// Type of project they're inquiring about
    /// </summary>
    [Required(ErrorMessage = "Please select a project type")]
    [Display(Name = "Project Type")]
    public ProjectType ProjectType { get; set; }

    /// <summary>
    /// Budget range for the project
    /// </summary>
    [Required(ErrorMessage = "Please select a budget range")]
    [Display(Name = "Budget Range")]
    public BudgetRange BudgetRange { get; set; }

    /// <summary>
    /// Desired timeline for the project
    /// </summary>
    [Required(ErrorMessage = "Please select a timeline")]
    [Display(Name = "Timeline")]
    public ProjectTimeline Timeline { get; set; }

    /// <summary>
    /// Subject line for the inquiry
    /// </summary>
    [Required(ErrorMessage = "Please enter a subject")]
    [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
    [Display(Name = "Subject")]
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Message content from the inquirer
    /// </summary>
    [Required(ErrorMessage = "Please enter your message")]
    [StringLength(2000, ErrorMessage = "Message cannot exceed 2000 characters")]
    [MinLength(10, ErrorMessage = "Message must be at least 10 characters")]
    [Display(Name = "Project Description")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// How they heard about your services
    /// </summary>
    [StringLength(100, ErrorMessage = "Referral source cannot exceed 100 characters")]
    [Display(Name = "How did you hear about us?")]
    public string ReferralSource { get; set; } = string.Empty;

    /// <summary>
    /// Whether the inquirer wants to subscribe to newsletter
    /// </summary>
    [Display(Name = "Subscribe to updates and portfolio news")]
    public bool SubscribeToNewsletter { get; set; }

    /// <summary>
    /// Whether they agree to be contacted for marketing
    /// </summary>
    [Display(Name = "I agree to receive marketing communications")]
    public bool MarketingConsent { get; set; }

    /// <summary>
    /// Privacy policy acceptance (required)
    /// </summary>
    [Required(ErrorMessage = "Please accept the privacy policy")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the privacy policy to continue")]
    [Display(Name = "I have read and accept the privacy policy")]
    public bool AcceptPrivacyPolicy { get; set; }

    /// <summary>
    /// Anti-spam honeypot field (should remain empty)
    /// </summary>
    public string? HoneypotField { get; set; }

    /// <summary>
    /// Timestamp when form was rendered (for security)
    /// </summary>
    public string FormTimestamp { get; set; } = string.Empty;

    /// <summary>
    /// Gets the character count for the message field
    /// </summary>
    public int MessageCharacterCount => Message?.Length ?? 0;

    /// <summary>
    /// Gets the remaining characters for the message field
    /// </summary>
    public int MessageCharactersRemaining => 2000 - MessageCharacterCount;

    /// <summary>
    /// Determines if this is a high-priority inquiry
    /// </summary>
    public bool IsHighPriority => Timeline == ProjectTimeline.ASAP ||
                                 BudgetRange >= BudgetRange.TwentyFiveToFiftyK;

    /// <summary>
    /// Gets display options for project types
    /// </summary>
    public static Dictionary<ProjectType, string> ProjectTypeOptions => new()
    {
        { ProjectType.VideoProduction, "Video Production & Filming" },
        { ProjectType.VideoEditing, "Video Editing & Post-Production" },
        { ProjectType.ColorGrading, "Color Grading & Color Correction" },
        { ProjectType.MotionGraphics, "Motion Graphics & Animation" },
        { ProjectType.BrandIdentity, "Brand Identity & Logo Design" },
        { ProjectType.WebDesign, "Web Design & UI/UX" },
        { ProjectType.WebDevelopment, "Web Development & Applications" },
        { ProjectType.SocialMedia, "Social Media Content & Management" },
        { ProjectType.DigitalMarketing, "Digital Marketing & Strategy" },
        { ProjectType.LiveStreaming, "Live Streaming & Event Production" },
        { ProjectType.AudioProduction, "Audio Production & Sound Design" },
        { ProjectType.Consulting, "Consulting & Strategy" },
        { ProjectType.Other, "Other (please describe in message)" }
    };

    /// <summary>
    /// Gets display options for budget ranges
    /// </summary>
    public static Dictionary<BudgetRange, string> BudgetRangeOptions => new()
    {
        { BudgetRange.Under1K, "Under $1,000" },
        { BudgetRange.OneToFiveK, "$1,000 - $5,000" },
        { BudgetRange.FiveToTenK, "$5,000 - $10,000" },
        { BudgetRange.TenToTwentyFiveK, "$10,000 - $25,000" },
        { BudgetRange.TwentyFiveToFiftyK, "$25,000 - $50,000" },
        { BudgetRange.FiftyKPlus, "$50,000+" },
        { BudgetRange.Discuss, "Let's discuss" }
    };

    /// <summary>
    /// Gets display options for timelines
    /// </summary>
    public static Dictionary<ProjectTimeline, string> TimelineOptions => new()
    {
        { ProjectTimeline.ASAP, "ASAP" },
        { ProjectTimeline.OneWeek, "Within 1 week" },
        { ProjectTimeline.OneMonth, "Within 1 month" },
        { ProjectTimeline.OneToThreeMonths, "1-3 months" },
        { ProjectTimeline.ThreeToSixMonths, "3-6 months" },
        { ProjectTimeline.SixPlusMonths, "6+ months" },
        { ProjectTimeline.Flexible, "I'm flexible" }
    };

    /// <summary>
    /// Gets referral source options
    /// </summary>
    public static List<string> ReferralSourceOptions => new()
    {
        "Google Search",
        "Social Media",
        "LinkedIn",
        "Referral from friend/colleague",
        "Previous client",
        "Industry event/conference",
        "Portfolio website",
        "YouTube/Vimeo",
        "Other"
    };

    /// <summary>
    /// Gets the estimated response time based on inquiry priority
    /// </summary>
    public string EstimatedResponseTime => IsHighPriority ? "within 4 hours" : "within 24 hours";

    /// <summary>
    /// Gets success message after form submission
    /// </summary>
    public string SuccessMessage => $"Thanks {Name}! I'll get back to you {EstimatedResponseTime}.";
}

/// <summary>
/// View model for displaying contact form success state
/// </summary>
public class ContactSuccessViewModel
{
    /// <summary>
    /// Name of the person who submitted the form
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Email address for confirmation
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Project type they inquired about
    /// </summary>
    public ProjectType ProjectType { get; set; }

    /// <summary>
    /// Estimated response time
    /// </summary>
    public string EstimatedResponseTime { get; set; } = string.Empty;

    /// <summary>
    /// Whether an auto-reply was sent
    /// </summary>
    public bool AutoReplySent { get; set; }

    /// <summary>
    /// Suggested next steps or related content
    /// </summary>
    public List<string> NextSteps { get; set; } = new();

    /// <summary>
    /// Related portfolio projects to showcase
    /// </summary>
    public List<string> RelatedProjects { get; set; } = new();
}

/// <summary>
/// View model for contact form configuration and settings
/// </summary>
public class ContactFormConfigViewModel
{
    /// <summary>
    /// Whether the contact form is currently enabled
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Custom message to display above the form
    /// </summary>
    public string CustomMessage { get; set; } = string.Empty;

    /// <summary>
    /// Current availability status
    /// </summary>
    public string AvailabilityStatus { get; set; } = "Available for new projects";

    /// <summary>
    /// Estimated response time to display
    /// </summary>
    public string ResponseTime { get; set; } = "within 24 hours";

    /// <summary>
    /// Whether to show pricing information
    /// </summary>
    public bool ShowPricing { get; set; } = true;

    /// <summary>
    /// Contact methods to display
    /// </summary>
    public List<ContactMethod> ContactMethods { get; set; } = new();

    /// <summary>
    /// Social media links to display
    /// </summary>
    public Dictionary<string, string> SocialLinks { get; set; } = new();
}

/// <summary>
/// Represents a contact method (email, phone, etc.)
/// </summary>
public class ContactMethod
{
    public string Type { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}