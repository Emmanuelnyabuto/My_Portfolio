using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Models.Entities;

/// <summary>
/// Represents a client or organization that commissioned work
/// </summary>
public class Client
{
    /// <summary>
    /// Unique identifier for the client
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Client or organization name
    /// </summary>
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Client's industry or sector
    /// </summary>
    [StringLength(100)]
    public string Industry { get; set; } = string.Empty;

    /// <summary>
    /// Brief description of the client/organization
    /// </summary>
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Client's website URL
    /// </summary>
    [StringLength(500)]
    public string Website { get; set; } = string.Empty;

    /// <summary>
    /// Client's logo URL
    /// </summary>
    [StringLength(500)]
    public string LogoUrl { get; set; } = string.Empty;

    /// <summary>
    /// Location of the client (city, country)
    /// </summary>
    [StringLength(200)]
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Size of the organization
    /// </summary>
    public ClientSize Size { get; set; }

    /// <summary>
    /// Type of client relationship
    /// </summary>
    public ClientType Type { get; set; }

    /// <summary>
    /// Whether this client can be publicly displayed
    /// </summary>
    public bool IsPublic { get; set; } = true;

    /// <summary>
    /// Whether this client's logo should be featured
    /// </summary>
    public bool IsFeatured { get; set; }

    /// <summary>
    /// Primary contact person at the client organization
    /// </summary>
    public ClientContact? PrimaryContact { get; set; }

    /// <summary>
    /// Social media profiles
    /// </summary>
    public ClientSocialMedia SocialMedia { get; set; } = new();

    /// <summary>
    /// Tags for categorization
    /// </summary>
    public List<string> Tags { get; set; } = new();

    /// <summary>
    /// Notes about the client (private, not displayed)
    /// </summary>
    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// Date when first project was started with this client
    /// </summary>
    public DateTime FirstProjectDate { get; set; }

    /// <summary>
    /// Date when last project was completed with this client
    /// </summary>
    public DateTime? LastProjectDate { get; set; }

    /// <summary>
    /// Total number of projects completed for this client
    /// </summary>
    public int TotalProjects { get; set; }

    /// <summary>
    /// Whether this is an ongoing client relationship
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Client satisfaction rating (1-10)
    /// </summary>
    public int? SatisfactionRating { get; set; }

    /// <summary>
    /// Date the client record was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date the client record was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Computed properties for display

    /// <summary>
    /// Gets the client size as a display-friendly string
    /// </summary>
    public string SizeDisplay => Size switch
    {
        ClientSize.Individual => "Individual",
        ClientSize.Startup => "Startup",
        ClientSize.SmallBusiness => "Small Business",
        ClientSize.MediumBusiness => "Medium Business",
        ClientSize.Enterprise => "Enterprise",
        ClientSize.NonProfit => "Non-Profit",
        ClientSize.Government => "Government",
        _ => "Unknown"
    };

    /// <summary>
    /// Gets the client type as a display-friendly string
    /// </summary>
    public string TypeDisplay => Type switch
    {
        ClientType.Direct => "Direct Client",
        ClientType.Agency => "Agency",
        ClientType.Subcontractor => "Subcontractor",
        ClientType.Partner => "Partner",
        ClientType.Internal => "Internal",
        _ => "Unknown"
    };

    /// <summary>
    /// Gets the relationship duration in a readable format
    /// </summary>
    public string RelationshipDuration
    {
        get
        {
            var endDate = LastProjectDate ?? DateTime.Now;
            var duration = endDate - FirstProjectDate;

            return duration.TotalDays switch
            {
                < 30 => "Short-term",
                < 365 => "Medium-term",
                _ => "Long-term"
            };
        }
    }

    /// <summary>
    /// Gets the client's display logo or a placeholder
    /// </summary>
    public string DisplayLogo => !string.IsNullOrEmpty(LogoUrl) ? LogoUrl : "/images/clients/placeholder-logo.png";

    /// <summary>
    /// Determines if this client should be shown in testimonials
    /// </summary>
    public bool ShowInTestimonials => IsPublic && SatisfactionRating >= 8;
}

/// <summary>
/// Contact information for a client
/// </summary>
public class ClientContact
{
    /// <summary>
    /// Contact person's full name
    /// </summary>
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Contact person's job title
    /// </summary>
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Contact person's email address
    /// </summary>
    [StringLength(200)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Contact person's phone number
    /// </summary>
    [StringLength(50)]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Contact person's LinkedIn profile
    /// </summary>
    [StringLength(200)]
    public string LinkedInUrl { get; set; } = string.Empty;

    /// <summary>
    /// Whether this contact has given permission to be contacted
    /// </summary>
    public bool CanContact { get; set; } = true;
}

/// <summary>
/// Social media profiles for a client
/// </summary>
public class ClientSocialMedia
{
    [StringLength(200)]
    public string LinkedIn { get; set; } = string.Empty;

    [StringLength(200)]
    public string Twitter { get; set; } = string.Empty;

    [StringLength(200)]
    public string Facebook { get; set; } = string.Empty;

    [StringLength(200)]
    public string Instagram { get; set; } = string.Empty;

    [StringLength(200)]
    public string YouTube { get; set; } = string.Empty;

    [StringLength(200)]
    public string TikTok { get; set; } = string.Empty;

    /// <summary>
    /// Gets all non-empty social media links
    /// </summary>
    public Dictionary<string, string> ActiveProfiles
    {
        get
        {
            var profiles = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(LinkedIn)) profiles["LinkedIn"] = LinkedIn;
            if (!string.IsNullOrEmpty(Twitter)) profiles["Twitter"] = Twitter;
            if (!string.IsNullOrEmpty(Facebook)) profiles["Facebook"] = Facebook;
            if (!string.IsNullOrEmpty(Instagram)) profiles["Instagram"] = Instagram;
            if (!string.IsNullOrEmpty(YouTube)) profiles["YouTube"] = YouTube;
            if (!string.IsNullOrEmpty(TikTok)) profiles["TikTok"] = TikTok;

            return profiles;
        }
    }
}

/// <summary>
/// Enumeration of client organization sizes
/// </summary>
public enum ClientSize
{
    Individual = 1,
    Startup = 2,
    SmallBusiness = 3,
    MediumBusiness = 4,
    Enterprise = 5,
    NonProfit = 6,
    Government = 7
}

/// <summary>
/// Enumeration of client relationship types
/// </summary>
public enum ClientType
{
    Direct = 1,        // Direct client relationship
    Agency = 2,        // Working through an agency
    Subcontractor = 3, // Subcontracted work
    Partner = 4,       // Partnership or collaboration
    Internal = 5       // Internal company project
}