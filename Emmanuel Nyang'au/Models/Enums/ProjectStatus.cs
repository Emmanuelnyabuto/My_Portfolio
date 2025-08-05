namespace PortfolioSite.Models.Enums;

/// <summary>
/// Enumeration of project statuses
/// </summary>
public enum ProjectStatus
{
    /// <summary>
    /// Project is in planning phase
    /// </summary>
    Planning = 1,

    /// <summary>
    /// Project is currently in progress
    /// </summary>
    InProgress = 2,

    /// <summary>
    /// Project is in review phase
    /// </summary>
    Review = 3,

    /// <summary>
    /// Project has been completed
    /// </summary>
    Completed = 4,

    /// <summary>
    /// Project has been delivered to client
    /// </summary>
    Delivered = 5,

    /// <summary>
    /// Project is on hold
    /// </summary>
    OnHold = 6,

    /// <summary>
    /// Project has been cancelled
    /// </summary>
    Cancelled = 7,

    /// <summary>
    /// Project is archived (not visible in main portfolio)
    /// </summary>
    Archived = 8
}

/// <summary>
/// Extension methods for ProjectStatus enum
/// </summary>
public static class ProjectStatusExtensions
{
    /// <summary>
    /// Gets display-friendly text for ProjectStatus enum
    /// </summary>
    public static string GetDisplayName(this ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Planning => "Planning",
            ProjectStatus.InProgress => "In Progress",
            ProjectStatus.Review => "Under Review",
            ProjectStatus.Completed => "Completed",
            ProjectStatus.Delivered => "Delivered",
            ProjectStatus.OnHold => "On Hold",
            ProjectStatus.Cancelled => "Cancelled",
            ProjectStatus.Archived => "Archived",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// Gets CSS class for ProjectStatus styling
    /// </summary>
    public static string GetCssClass(this ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Planning => "status-planning",
            ProjectStatus.InProgress => "status-progress",
            ProjectStatus.Review => "status-review",
            ProjectStatus.Completed => "status-completed",
            ProjectStatus.Delivered => "status-delivered",
            ProjectStatus.OnHold => "status-hold",
            ProjectStatus.Cancelled => "status-cancelled",
            ProjectStatus.Archived => "status-archived",
            _ => "status-unknown"
        };
    }

    /// <summary>
    /// Gets color code for ProjectStatus
    /// </summary>
    public static string GetColorCode(this ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Planning => "#3b82f6",      // Blue
            ProjectStatus.InProgress => "#f59e0b",    // Amber
            ProjectStatus.Review => "#8b5cf6",        // Purple
            ProjectStatus.Completed => "#10b981",     // Green
            ProjectStatus.Delivered => "#059669",     // Emerald
            ProjectStatus.OnHold => "#6b7280",        // Gray
            ProjectStatus.Cancelled => "#ef4444",     // Red
            ProjectStatus.Archived => "#9ca3af",      // Light Gray
            _ => "#6b7280"
        };
    }

    /// <summary>
    /// Gets icon class for ProjectStatus
    /// </summary>
    public static string GetIconClass(this ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Planning => "fas fa-clipboard-list",
            ProjectStatus.InProgress => "fas fa-spinner fa-spin",
            ProjectStatus.Review => "fas fa-search",
            ProjectStatus.Completed => "fas fa-check-circle",
            ProjectStatus.Delivered => "fas fa-shipping-fast",
            ProjectStatus.OnHold => "fas fa-pause-circle",
            ProjectStatus.Cancelled => "fas fa-times-circle",
            ProjectStatus.Archived => "fas fa-archive",
            _ => "fas fa-question-circle"
        };
    }

    /// <summary>
    /// Determines if the project status indicates an active project
    /// </summary>
    public static bool IsActive(this ProjectStatus status)
    {
        return status is ProjectStatus.Planning or
                        ProjectStatus.InProgress or
                        ProjectStatus.Review;
    }

    /// <summary>
    /// Determines if the project status indicates completion
    /// </summary>
    public static bool IsComplete(this ProjectStatus status)
    {
        return status is ProjectStatus.Completed or
                        ProjectStatus.Delivered;
    }

    /// <summary>
    /// Determines if the project should be shown in public portfolio
    /// </summary>
    public static bool IsPubliclyVisible(this ProjectStatus status)
    {
        return status is ProjectStatus.Completed or
                        ProjectStatus.Delivered;
    }

    /// <summary>
    /// Gets the progress percentage for the status
    /// </summary>
    public static int GetProgressPercentage(this ProjectStatus status)
    {
        return status switch
        {
            ProjectStatus.Planning => 10,
            ProjectStatus.InProgress => 50,
            ProjectStatus.Review => 80,
            ProjectStatus.Completed => 95,
            ProjectStatus.Delivered => 100,
            ProjectStatus.OnHold => 50,  // Maintain current progress
            ProjectStatus.Cancelled => 0,
            ProjectStatus.Archived => 100,
            _ => 0
        };
    }
}