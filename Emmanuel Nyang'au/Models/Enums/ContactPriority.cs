namespace PortfolioSite.Models.Enums;

/// <summary>
/// Enumeration of contact request priority levels
/// </summary>
public enum ContactPriority
{
    /// <summary>
    /// Low priority inquiry
    /// </summary>
    Low = 1,

    /// <summary>
    /// Normal priority inquiry (default)
    /// </summary>
    Normal = 2,

    /// <summary>
    /// High priority inquiry
    /// </summary>
    High = 3,

    /// <summary>
    /// Urgent inquiry requiring immediate attention
    /// </summary>
    Urgent = 4
}

/// <summary>
/// Extension methods for ContactPriority enum
/// </summary>
public static class ContactPriorityExtensions
{
    /// <summary>
    /// Gets display-friendly text for ContactPriority enum
    /// </summary>
    public static string GetDisplayName(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => "Low",
            ContactPriority.Normal => "Normal",
            ContactPriority.High => "High",
            ContactPriority.Urgent => "Urgent",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// Gets CSS class for ContactPriority styling
    /// </summary>
    public static string GetCssClass(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => "priority-low",
            ContactPriority.Normal => "priority-normal",
            ContactPriority.High => "priority-high",
            ContactPriority.Urgent => "priority-urgent",
            _ => "priority-unknown"
        };
    }

    /// <summary>
    /// Gets color code for ContactPriority
    /// </summary>
    public static string GetColorCode(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => "#10b981",      // Green
            ContactPriority.Normal => "#3b82f6",   // Blue
            ContactPriority.High => "#f59e0b",     // Amber
            ContactPriority.Urgent => "#ef4444",   // Red
            _ => "#6b7280"                          // Gray
        };
    }

    /// <summary>
    /// Gets background color for ContactPriority
    /// </summary>
    public static string GetBackgroundColor(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => "#d1fae5",      // Light Green
            ContactPriority.Normal => "#dbeafe",   // Light Blue
            ContactPriority.High => "#fef3c7",     // Light Amber
            ContactPriority.Urgent => "#fee2e2",   // Light Red
            _ => "#f3f4f6"                          // Light Gray
        };
    }

    /// <summary>
    /// Gets icon class for ContactPriority
    /// </summary>
    public static string GetIconClass(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => "fas fa-arrow-down",
            ContactPriority.Normal => "fas fa-minus",
            ContactPriority.High => "fas fa-arrow-up",
            ContactPriority.Urgent => "fas fa-exclamation-triangle",
            _ => "fas fa-question-circle"
        };
    }

    /// <summary>
    /// Gets priority weight for sorting (higher number = higher priority)
    /// </summary>
    public static int GetWeight(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => 1,
            ContactPriority.Normal => 2,
            ContactPriority.High => 3,
            ContactPriority.Urgent => 4,
            _ => 0
        };
    }

    /// <summary>
    /// Gets target response time in hours for this priority level
    /// </summary>
    public static int GetTargetResponseHours(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => 72,       // 3 days
            ContactPriority.Normal => 24,    // 1 day
            ContactPriority.High => 8,       // 8 hours
            ContactPriority.Urgent => 2,     // 2 hours
            _ => 24
        };
    }

    /// <summary>
    /// Determines if this priority level requires immediate notification
    /// </summary>
    public static bool RequiresImmediateNotification(this ContactPriority priority)
    {
        return priority is ContactPriority.High or ContactPriority.Urgent;
    }

    /// <summary>
    /// Gets the email notification template type for this priority
    /// </summary>
    public static string GetNotificationTemplate(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => "standard-inquiry",
            ContactPriority.Normal => "standard-inquiry",
            ContactPriority.High => "high-priority-inquiry",
            ContactPriority.Urgent => "urgent-inquiry",
            _ => "standard-inquiry"
        };
    }

    /// <summary>
    /// Gets the lead score boost for this priority level
    /// </summary>
    public static int GetLeadScoreBoost(this ContactPriority priority)
    {
        return priority switch
        {
            ContactPriority.Low => 0,
            ContactPriority.Normal => 5,
            ContactPriority.High => 15,
            ContactPriority.Urgent => 25,
            _ => 0
        };
    }
}