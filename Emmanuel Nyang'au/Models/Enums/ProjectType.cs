using System.ComponentModel;

namespace PortfolioSite.Models.Enums;

/// <summary>
/// Enumeration of project types for portfolio categorization
/// </summary>
public enum ProjectType
{
    [Description("Video Production")]
    VideoProduction = 1,

    [Description("Video Editing")]
    VideoEditing = 2,

    [Description("Color Grading")]
    ColorGrading = 3,

    [Description("Motion Graphics")]
    MotionGraphics = 4,

    [Description("Brand Identity")]
    BrandIdentity = 5,

    [Description("Web Design")]
    WebDesign = 6,

    [Description("Print Design")]
    PrintDesign = 7,

    [Description("UI/UX Design")]
    UiUxDesign = 8,

    [Description("Web Development")]
    WebDevelopment = 9,

    [Description("Mobile App")]
    MobileApp = 10,

    [Description("Desktop App")]
    DesktopApp = 11,

    [Description("API Development")]
    ApiDevelopment = 12,

    [Description("Social Media")]
    SocialMedia = 13,

    [Description("Digital Marketing")]
    DigitalMarketing = 14,

    [Description("Content Strategy")]
    ContentStrategy = 15,

    [Description("SEO Optimization")]
    SeoOptimization = 16,

    [Description("Audio Production")]
    AudioProduction = 17,

    [Description("Sound Design")]
    SoundDesign = 18,

    [Description("Voiceover")]
    Voiceover = 19,

    [Description("Live Streaming")]
    LiveStreaming = 20,

    [Description("Event Coverage")]
    EventCoverage = 21,

    [Description("Photography")]
    Photography = 22,

    [Description("Consulting")]
    Consulting = 23,

    [Description("Training")]
    Training = 24,

    [Description("Other")]
    Other = 99
}

/// <summary>
/// Enumeration of project statuses
/// </summary>
public enum ProjectStatus
{
    [Description("Planning")]
    Planning = 1,

    [Description("In Progress")]
    InProgress = 2,

    [Description("Under Review")]
    UnderReview = 3,

    [Description("Revisions")]
    Revisions = 4,

    [Description("Completed")]
    Completed = 5,

    [Description("Delivered")]
    Delivered = 6,

    [Description("Cancelled")]
    Cancelled = 7,

    [Description("On Hold")]
    OnHold = 8,

    [Description("Archived")]
    Archived = 9
}

/// <summary>
/// Enumeration of project priorities
/// </summary>
public enum ProjectPriority
{
    [Description("Low")]
    Low = 1,

    [Description("Medium")]
    Medium = 2,

    [Description("High")]
    High = 3,

    [Description("Urgent")]
    Urgent = 4,

    [Description("Critical")]
    Critical = 5
}

/// <summary>
/// Enumeration of project complexity levels
/// </summary>
public enum ProjectComplexity
{
    [Description("Simple")]
    Simple = 1,

    [Description("Standard")]
    Standard = 2,

    [Description("Complex")]
    Complex = 3,

    [Description("Advanced")]
    Advanced = 4,

    [Description("Expert")]
    Expert = 5
}

/// <summary>
/// Enumeration of project budget ranges
/// </summary>
public enum BudgetRange
{
    [Description("Under $500")]
    Under500 = 1,

    [Description("$500 - $1,000")]
    Range500To1000 = 2,

    [Description("$1,000 - $2,500")]
    Range1000To2500 = 3,

    [Description("$2,500 - $5,000")]
    Range2500To5000 = 4,

    [Description("$5,000 - $10,000")]
    Range5000To10000 = 5,

    [Description("$10,000 - $25,000")]
    Range10000To25000 = 6,

    [Description("$25,000 - $50,000")]
    Range25000To50000 = 7,

    [Description("$50,000+")]
    Over50000 = 8,

    [Description("TBD")]
    ToBeDiscussed = 9
}

/// <summary>
/// Enumeration of contact request priorities
/// </summary>
public enum ContactPriority
{
    [Description("General Inquiry")]
    GeneralInquiry = 1,

    [Description("Project Quote")]
    ProjectQuote = 2,

    [Description("Urgent Request")]
    UrgentRequest = 3,

    [Description("Partnership")]
    Partnership = 4,

    [Description("Media Interview")]
    MediaInterview = 5,

    [Description("Speaking Engagement")]
    SpeakingEngagement = 6,

    [Description("Collaboration")]
    Collaboration = 7,

    [Description("Technical Support")]
    TechnicalSupport = 8
}

/// <summary>
/// Extension methods for enum descriptions
/// </summary>
public static class EnumExtensions
{
    /// <summary>
    /// Gets the description attribute value for an enum
    /// </summary>
    /// <param name="value">The enum value</param>
    /// <returns>The description or the enum name if no description exists</returns>
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        if (field == null) return value.ToString();

        var attribute = (DescriptionAttribute?)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
        return attribute?.Description ?? value.ToString();
    }

    /// <summary>
    /// Gets all enum values with their descriptions as a dictionary
    /// </summary>
    /// <typeparam name="T">The enum type</typeparam>
    /// <returns>Dictionary with enum value as key and description as value</returns>
    public static Dictionary<T, string> GetDescriptions<T>() where T : Enum
    {
        return Enum.GetValues<T>()
            .ToDictionary(value => value, value => value.GetDescription());
    }

    /// <summary>
    /// Gets enum values suitable for dropdown lists
    /// </summary>
    /// <typeparam name="T">The enum type</typeparam>
    /// <returns>List of key-value pairs for dropdowns</returns>
    public static List<KeyValuePair<int, string>> GetSelectListItems<T>() where T : Enum
    {
        return Enum.GetValues<T>()
            .Select(value => new KeyValuePair<int, string>(
                Convert.ToInt32(value),
                value.GetDescription()))
            .ToList();
    }

    /// <summary>
    /// Gets project types grouped by category for better UI organization
    /// </summary>
    /// <returns>Dictionary with category names and their project types</returns>
    public static Dictionary<string, List<ProjectType>> GetProjectTypesByCategory()
    {
        return new Dictionary<string, List<ProjectType>>
        {
            ["Video & Motion"] = new List<ProjectType>
            {
                ProjectType.VideoProduction,
                ProjectType.VideoEditing,
                ProjectType.ColorGrading,
                ProjectType.MotionGraphics,
                ProjectType.LiveStreaming,
                ProjectType.EventCoverage
            },
            ["Design"] = new List<ProjectType>
            {
                ProjectType.BrandIdentity,
                ProjectType.WebDesign,
                ProjectType.PrintDesign,
                ProjectType.UiUxDesign,
                ProjectType.Photography
            },
            ["Development"] = new List<ProjectType>
            {
                ProjectType.WebDevelopment,
                ProjectType.MobileApp,
                ProjectType.DesktopApp,
                ProjectType.ApiDevelopment
            },
            ["Marketing"] = new List<ProjectType>
            {
                ProjectType.SocialMedia,
                ProjectType.DigitalMarketing,
                ProjectType.ContentStrategy,
                Projectype.SeoOptimization
            },
            ["Audio"] = new List<ProjectType>
            {
                ProjectType.AudioProduction,
                ProjectType.SoundDesign,
                ProjectType.Voiceover
            },
            ["Services"] = new List<ProjectType>
            {
                ProjectType.Consulting,
                ProjectType.Training,
                ProjectType.Other
            }
        };
    }

    /// <summary>
    /// Gets active project statuses (excluding cancelled and archived)
    /// </summary>
    /// <returns>List of active project statuses</returns>
    public static List<ProjectStatus> GetActiveStatuses()
    {
        return new List<ProjectStatus>
        {
            ProjectStatus.Planning,
            ProjectStatus.InProgress,
            ProjectStatus.UnderReview,
            ProjectStatus.Revisions,
            ProjectStatus.Completed,
            ProjectStatus.Delivered,
            ProjectStatus.OnHold
        };
    }

    /// <summary>
    /// Gets completed project statuses for portfolio display
    /// </summary>
    /// <returns>List of completed project statuses</returns>
    public static List<ProjectStatus> GetCompletedStatuses()
    {
        return new List<ProjectStatus>
        {
            ProjectStatus.Completed,
            ProjectStatus.Delivered
        };
    }

    /// <summary>
    /// Determines if a project status indicates the project is complete
    /// </summary>
    /// <param name="status">The project status to check</param>
    /// <returns>True if the project is complete</returns>
    public static bool IsCompleted(this ProjectStatus status)
    {
        return status == ProjectStatus.Completed || status == ProjectStatus.Delivered;
    }

    /// <summary>
    /// Determines if a project status indicates the project is active
    /// </summary>
    /// <param name="status">The project status to check</param>
    /// <returns>True if the project is active</returns>
    public static bool IsActive(this ProjectStatus status)
    {
        return GetActiveStatuses().Contains(status);
    }

    /// <summary>
    /// Gets the CSS class name for a project status (for styling)
    /// </summary>
    /// <param name="status">The project status</param>
    /// <returns>CSS class name</returns>
    public static string GetCssClass(this ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Planning => "status-planning",
            ProjectStatus.InProgress => "status-in-progress",
            ProjectStatus.UnderReview => "status-under-review",
            ProjectStatus.Revisions => "status-revisions",
            ProjectStatus.Completed => "status-completed",
            ProjectStatus.Delivered => "status-delivered",
            ProjectStatus.Cancelled => "status-cancelled",
            ProjectStatus.OnHold => "status-on-hold",
            ProjectStatus.Archived => "status-archived",
            _ => "status-unknown"
        };
    }
}