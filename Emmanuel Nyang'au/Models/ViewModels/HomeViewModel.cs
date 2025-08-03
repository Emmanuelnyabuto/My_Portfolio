using PortfolioSite.Models.Entities;
using PortfolioSite.Models.Enums;

namespace PortfolioSite.Models.ViewModels;

/// <summary>
/// View model for the homepage combining hero section and featured work
/// </summary>
public class HomeViewModel
{
    /// <summary>
    /// Hero section content and configuration
    /// </summary>
    public HeroSectionViewModel Hero { get; set; } = new();

    /// <summary>
    /// Featured projects to showcase
    /// </summary>
    public List<Project> FeaturedProjects { get; set; } = new();

    /// <summary>
    /// Featured testimonials for social proof
    /// </summary>
    public List<Testimonial> FeaturedTestimonials { get; set; } = new();

    /// <summary>
    /// Client logos to display
    /// </summary>
    public List<Client> FeaturedClients { get; set; } = new();

    /// <summary>
    /// Key statistics to highlight
    /// </summary>
    public PortfolioStatsViewModel Stats { get; set; } = new();

    /// <summary>
    /// Services overview for quick reference
    /// </summary>
    public List<ServiceOverviewViewModel> Services { get; set; } = new();

    /// <summary>
    /// Current availability status
    /// </summary>
    public AvailabilityViewModel Availability { get; set; } = new();

    /// <summary>
    /// SEO and meta information for the homepage
    /// </summary>
    public SeoMetaViewModel SeoMeta { get; set; } = new();

    /// <summary>
    /// Gets projects grouped by type for display
    /// </summary>
    public Dictionary<ServiceCategory, List<Project>> ProjectsByCategory
    {
        get
        {
            return FeaturedProjects
                .GroupBy(p => p.Type.ToServiceCategory())
                .ToDictionary(g => g.Key, g => g.ToList());
        }
    }

    /// <summary>
    /// Gets the most recent project for highlighting
    /// </summary>
    public Project? LatestProject => FeaturedProjects
        .Where(p => p.IsPublished)
        .OrderByDescending(p => p.CompletionDate ?? p.StartDate)
        .FirstOrDefault();

    /// <summary>
    /// Gets testimonials with the highest ratings
    /// </summary>
    public List<Testimonial> TopTestimonials => FeaturedTestimonials
        .Where(t => t.CanDisplay && t.Rating >= 4)
        .OrderByDescending(t => t.Rating)
        .ThenByDescending(t => t.TestimonialDate)
        .Take(3)
        .ToList();

    /// <summary>
    /// Determines if the portfolio is actively seeking new projects
    /// </summary>
    public bool IsAvailableForWork => Availability.Status == AvailabilityStatus.Available;
}

/// <summary>
/// View model for the hero section
/// </summary>
public class HeroSectionViewModel
{
    /// <summary>
    /// Main headline text
    /// </summary>
    public string Headline { get; set; } = string.Empty;

    /// <summary>
    /// Subheading or tagline
    /// </summary>
    public string Subheading { get; set; } = string.Empty;

    /// <summary>
    /// Brief description or value proposition
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Primary call-to-action button text
    /// </summary>
    public string PrimaryCta { get; set; } = "View My Work";

    /// <summary>
    /// Primary CTA button URL
    /// </summary>
    public string PrimaryCtaUrl { get; set; } = "/Work";

    /// <summary>
    /// Secondary call-to-action button text
    /// </summary>
    public string SecondaryCta { get; set; } = "Get In Touch";

    /// <summary>
    /// Secondary CTA button URL
    /// </summary>
    public string SecondaryCtaUrl { get; set; } = "/Contact";

    /// <summary>
    /// Background image or video URL
    /// </summary>
    public string BackgroundMedia { get; set; } = string.Empty;

    /// <summary>
    /// Type of background media (image, video, etc.)
    /// </summary>
    public HeroMediaType MediaType { get; set; } = HeroMediaType.Image;

    /// <summary>
    /// Featured work item to highlight in hero
    /// </summary>
    public Project? FeaturedWork { get; set; }

    /// <summary>
    /// Social proof elements to display
    /// </summary>
    public List<string> SocialProofItems { get; set; } = new();

    /// <summary>
    /// Whether to show availability status in hero
    /// </summary>
    public bool ShowAvailability { get; set; } = true;

    /// <summary>
    /// Custom CSS classes for styling
    /// </summary>
    public string CssClasses { get; set; } = string.Empty;
}

/// <summary>
/// View model for portfolio statistics
/// </summary>
public class PortfolioStatsViewModel
{
    /// <summary>
    /// Total number of completed projects
    /// </summary>
    public int TotalProjects { get; set; }

    /// <summary>
    /// Number of satisfied clients
    /// </summary>
    public int SatisfiedClients { get; set; }

    /// <summary>
    /// Years of experience
    /// </summary>
    public int YearsOfExperience { get; set; }

    /// <summary>
    /// Total video views (if applicable)
    /// </summary>
    public long TotalViews { get; set; }

    /// <summary>
    /// Average client satisfaction rating
    /// </summary>
    public double AverageRating { get; set; }

    /// <summary>
    /// Number of awards or recognitions
    /// </summary>
    public int Awards { get; set; }

    /// <summary>
    /// Custom statistics as key-value pairs
    /// </summary>
    public Dictionary<string, string> CustomStats { get; set; } = new();

    /// <summary>
    /// Gets the formatted stats for display
    /// </summary>
    public List<StatItem> DisplayStats
    {
        get
        {
            var stats = new List<StatItem>();

            if (TotalProjects > 0)
                stats.Add(new StatItem("Projects Completed", TotalProjects.ToString(), "📁"));

            if (SatisfiedClients > 0)
                stats.Add(new StatItem("Happy Clients", SatisfiedClients.ToString(), "😊"));

            if (YearsOfExperience > 0)
                stats.Add(new StatItem("Years Experience", YearsOfExperience.ToString(), "🏆"));

            if (TotalViews > 0)
                stats.Add(new StatItem("Total Views", FormatNumber(TotalViews), "👀"));

            if (AverageRating > 0)
                stats.Add(new StatItem("Avg Rating", $"{AverageRating:F1}/5", "⭐"));

            // Add custom stats
            foreach (var customStat in CustomStats)
            {
                stats.Add(new StatItem(customStat.Key, customStat.Value, "📊"));
            }

            return stats;
        }
    }

    /// <summary>
    /// Formats large numbers for display (1.2K, 1.5M, etc.)
    /// </summary>
    private static string FormatNumber(long number)
    {
        return number switch
        {
            >= 1000000 => $"{number / 1000000.0:F1}M",
            >= 1000 => $"{number / 1000.0:F1}K",
            _ => number.ToString()
        };
    }
}

/// <summary>
/// Represents a single statistic item for display
/// </summary>
public class StatItem
{
    public string Label { get; set; }
    public string Value { get; set; }
    public string Icon { get; set; }

    public StatItem(string label, string value, string icon)
    {
        Label = label;
        Value = value;
        Icon = icon;
    }
}

/// <summary>
/// View model for service overview on homepage
/// </summary>
public class ServiceOverviewViewModel
{
    /// <summary>
    /// Service name/title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Brief service description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Service icon or image URL
    /// </summary>
    public string Icon { get; set; } = string.Empty;

    /// <summary>
    /// Link to detailed service page
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Service category
    /// </summary>
    public ServiceCategory Category { get; set; }

    /// <summary>
    /// Key features or deliverables
    /// </summary>
    public List<string> KeyFeatures { get; set; } = new();

    /// <summary>
    /// Starting price range (optional)
    /// </summary>
    public string PriceRange { get; set; } = string.Empty;

    /// <summary>
    /// Whether this service is currently being offered
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display order for sorting
    /// </summary>
    public int SortOrder { get; set; }
}

/// <summary>
/// View model for current availability status
/// </summary>
public class AvailabilityViewModel
{
    /// <summary>
    /// Current availability status
    /// </summary>
    public AvailabilityStatus Status { get; set; } = AvailabilityStatus.Available;

    /// <summary>
    /// Custom availability message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Next available date for new projects
    /// </summary>
    public DateTime? NextAvailableDate { get; set; }

    /// <summary>
    /// Current capacity (percentage)
    /// </summary>
    public int CurrentCapacity { get; set; } = 100;

    /// <summary>
    /// Whether to show availability on the homepage
    /// </summary>
    public bool ShowOnHomepage { get; set; } = true;

    /// <summary>
    /// Gets the status as a display-friendly string
    /// </summary>
    public string StatusDisplay => Status switch
    {
        AvailabilityStatus.Available => "Available for new projects",
        AvailabilityStatus.Limited => "Limited availability",
        AvailabilityStatus.Booked => "Currently booked",
        AvailabilityStatus.OnBreak => "Taking a break",
        _ => "Status unknown"
    };

    /// <summary>
    /// Gets the CSS class for styling availability status
    /// </summary>
    public string StatusCssClass => Status switch
    {
        AvailabilityStatus.Available => "availability-available",
        AvailabilityStatus.Limited => "availability-limited",
        AvailabilityStatus.Booked => "availability-booked",
        AvailabilityStatus.OnBreak => "availability-break",
        _ => "availability-unknown"
    };

    /// <summary>
    /// Gets the appropriate call-to-action based on availability
    /// </summary>
    public string CallToAction => Status switch
    {
        AvailabilityStatus.Available => "Let's work together",
        AvailabilityStatus.Limited => "Join the waitlist",
        AvailabilityStatus.Booked => "Get notified when available",
        AvailabilityStatus.OnBreak => "Send a message",
        _ => "Get in touch"
    };
}

/// <summary>
/// Enumeration of hero media types
/// </summary>
public enum HeroMediaType
{
    None = 1,
    Image = 2,
    Video = 3,
    Animation = 4
}

/// <summary>
/// Enumeration of availability statuses
/// </summary>
public enum AvailabilityStatus
{
    Available = 1,
    Limited = 2,
    Booked = 3,
    OnBreak = 4
}