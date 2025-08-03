using PortfolioSite.Models.Entities;

namespace PortfolioSite.Services.Interfaces;

/// <summary>
/// Interface for email service operations
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends a contact form notification email to the site owner
    /// </summary>
    /// <param name="contactRequest">Contact request details</param>
    /// <returns>True if email was sent successfully</returns>
    Task<bool> SendContactNotificationAsync(ContactRequest contactRequest);

    /// <summary>
    /// Sends an auto-reply email to the person who submitted the contact form
    /// </summary>
    /// <param name="contactRequest">Contact request details</param>
    /// <returns>True if auto-reply was sent successfully</returns>
    Task<bool> SendAutoReplyAsync(ContactRequest contactRequest);

    /// <summary>
    /// Sends a custom email to a specific recipient
    /// </summary>
    /// <param name="toEmail">Recipient email address</param>
    /// <param name="toName">Recipient name</param>
    /// <param name="subject">Email subject</param>
    /// <param name="htmlContent">HTML email content</param>
    /// <param name="plainTextContent">Plain text content (optional, will be generated from HTML if not provided)</param>
    /// <returns>True if email was sent successfully</returns>
    Task<bool> SendCustomEmailAsync(string toEmail, string toName, string subject, string htmlContent, string? plainTextContent = null);

    /// <summary>
    /// Sends the same email to multiple recipients
    /// </summary>
    /// <param name="recipients">List of email recipients</param>
    /// <param name="subject">Email subject</param>
    /// <param name="htmlContent">HTML email content</param>
    /// <param name="plainTextContent">Plain text content (optional)</param>
    /// <returns>True if bulk email was sent successfully</returns>
    Task<bool> SendBulkEmailAsync(List<EmailRecipient> recipients, string subject, string htmlContent, string? plainTextContent = null);

    /// <summary>
    /// Tests the email service connection and configuration
    /// </summary>
    /// <returns>True if the email service is working correctly</returns>
    Task<bool> TestConnectionAsync();
}

/// <summary>
/// Represents an email recipient for bulk email operations
/// </summary>
public class EmailRecipient
{
    /// <summary>
    /// Recipient's email address
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Recipient's name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Additional data for email personalization
    /// </summary>
    public Dictionary<string, string> CustomData { get; set; } = new();

    /// <summary>
    /// Creates a new email recipient
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="name">Recipient name</param>
    public EmailRecipient(string email, string name = "")
    {
        Email = email;
        Name = name;
    }

    /// <summary>
    /// Creates a new email recipient with custom data
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="name">Recipient name</param>
    /// <param name="customData">Custom data for personalization</param>
    public EmailRecipient(string email, string name, Dictionary<string, string> customData)
    {
        Email = email;
        Name = name;
        CustomData = customData;
    }
}

/// <summary>
/// Email template data for personalized emails
/// </summary>
public class EmailTemplateData
{
    /// <summary>
    /// Template identifier or name
    /// </summary>
    public string TemplateId { get; set; } = string.Empty;

    /// <summary>
    /// Dynamic data to replace placeholders in the template
    /// </summary>
    public Dictionary<string, object> Data { get; set; } = new();

    /// <summary>
    /// Email subject (can contain placeholders)
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Additional email headers
    /// </summary>
    public Dictionary<string, string> Headers { get; set; } = new();

    /// <summary>
    /// Categories for email tracking and analytics
    /// </summary>
    public List<string> Categories { get; set; } = new();
}

/// <summary>
/// Email sending result with detailed information
/// </summary>
public class EmailResult
{
    /// <summary>
    /// Whether the email was sent successfully
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Error message if sending failed
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Email service provider's message ID
    /// </summary>
    public string? MessageId { get; set; }

    /// <summary>
    /// HTTP status code from the email service
    /// </summary>
    public int? StatusCode { get; set; }

    /// <summary>
    /// Timestamp when the email was sent
    /// </summary>
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Additional metadata from the email service
    /// </summary>
    public Dictionary<string, object> Metadata { get; set; } = new();

    /// <summary>
    /// Creates a successful email result
    /// </summary>
    /// <param name="messageId">Message ID from email service</param>
    /// <returns>Successful email result</returns>
    public static EmailResult Success(string? messageId = null)
    {
        return new EmailResult
        {
            IsSuccess = true,
            MessageId = messageId,
            StatusCode = 200
        };
    }

    /// <summary>
    /// Creates a failed email result
    /// </summary>
    /// <param name="errorMessage">Error description</param>
    /// <param name="statusCode">HTTP status code</param>
    /// <returns>Failed email result</returns>
    public static EmailResult Failure(string errorMessage, int? statusCode = null)
    {
        return new EmailResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            StatusCode = statusCode
        };
    }
}

/// <summary>
/// Advanced email service interface with additional features
/// </summary>
public interface IAdvancedEmailService : IEmailService
{
    /// <summary>
    /// Sends an email using a template with dynamic data
    /// </summary>
    /// <param name="recipient">Email recipient</param>
    /// <param name="templateData">Template and personalization data</param>
    /// <returns>Detailed email sending result</returns>
    Task<EmailResult> SendTemplatedEmailAsync(EmailRecipient recipient, EmailTemplateData templateData);

    /// <summary>
    /// Sends templated emails to multiple recipients with personalized data
    /// </summary>
    /// <param name="recipients">List of recipients with their personalized data</param>
    /// <param name="templateData">Base template data</param>
    /// <returns>List of results for each recipient</returns>
    Task<List<EmailResult>> SendBulkTemplatedEmailAsync(List<EmailRecipient> recipients, EmailTemplateData templateData);

    /// <summary>
    /// Schedules an email to be sent at a specific time
    /// </summary>
    /// <param name="recipient">Email recipient</param>
    /// <param name="subject">Email subject</param>
    /// <param name="htmlContent">HTML content</param>
    /// <param name="scheduledTime">When to send the email</param>
    /// <param name="plainTextContent">Plain text content (optional)</param>
    /// <returns>Scheduling result with job ID</returns>
    Task<EmailResult> ScheduleEmailAsync(EmailRecipient recipient, string subject, string htmlContent, DateTime scheduledTime, string? plainTextContent = null);

    /// <summary>
    /// Cancels a scheduled email
    /// </summary>
    /// <param name="jobId">Scheduled email job ID</param>
    /// <returns>True if cancellation was successful</returns>
    Task<bool> CancelScheduledEmailAsync(string jobId);

    /// <summary>
    /// Gets email delivery statistics
    /// </summary>
    /// <param name="startDate">Start date for statistics</param>
    /// <param name="endDate">End date for statistics</param>
    /// <param name="categories">Specific categories to filter by (optional)</param>
    /// <returns>Email delivery statistics</returns>
    Task<EmailStatistics> GetEmailStatisticsAsync(DateTime startDate, DateTime endDate, List<string>? categories = null);

    /// <summary>
    /// Validates an email address format and deliverability
    /// </summary>
    /// <param name="email">Email address to validate</param>
    /// <returns>Email validation result</returns>
    Task<EmailValidationResult> ValidateEmailAsync(string email);

    /// <summary>
    /// Manages email suppression list (bounces, spam complaints, etc.)
    /// </summary>
    /// <param name="email">Email address</param>
    /// <param name="action">Action to take (add, remove, check)</param>
    /// <param name="reason">suppression reason</param>
    /// <returns>Result of suppression management</returns>
    Task<SuppressionResult> ManageSuppressionAsync(string email, SuppressionAction action, string? reason = null);
}

/// <summary>
/// Email delivery statistics
/// </summary>
public class EmailStatistics
{
    /// <summary>
    /// Total emails sent
    /// </summary>
    public int TotalSent { get; set; }

    /// <summary>
    /// Successfully delivered emails
    /// </summary>
    public int Delivered { get; set; }

    /// <summary>
    /// Bounced emails
    /// </summary>
    public int Bounced { get; set; }

    /// <summary>
    /// Emails marked as spam
    /// </summary>
    public int SpamReports { get; set; }

    /// <summary>
    /// Emails opened by recipients
    /// </summary>
    public int Opens { get; set; }

    /// <summary>
    /// Unique opens (same recipient counted once)
    /// </summary>
    public int UniqueOpens { get; set; }

    /// <summary>
    /// Links clicked in emails
    /// </summary>
    public int Clicks { get; set; }

    /// <summary>
    /// Unique clicks (same recipient counted once)
    /// </summary>
    public int UniqueClicks { get; set; }

    /// <summary>
    /// Unsubscribe requests
    /// </summary>
    public int Unsubscribes { get; set; }

    /// <summary>
    /// Delivery rate percentage
    /// </summary>
    public double DeliveryRate => TotalSent > 0 ? (double)Delivered / TotalSent * 100 : 0;

    /// <summary>
    /// Open rate percentage
    /// </summary>
    public double OpenRate => Delivered > 0 ? (double)UniqueOpens / Delivered * 100 : 0;

    /// <summary>
    /// Click-through rate percentage
    /// </summary>
    public double ClickThroughRate => Delivered > 0 ? (double)UniqueClicks / Delivered * 100 : 0;

    /// <summary>
    /// Bounce rate percentage
    /// </summary>
    public double BounceRate => TotalSent > 0 ? (double)Bounced / TotalSent * 100 : 0;
}

/// <summary>
/// Email validation result
/// </summary>
public class EmailValidationResult
{
    /// <summary>
    /// Whether the email address is valid
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Email address that was validated
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Validation error message if invalid
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Whether the email is deliverable
    /// </summary>
    public bool IsDeliverable { get; set; }

    /// <summary>
    /// Risk score (0-100, higher = more risky)
    /// </summary>
    public int RiskScore { get; set; }

    /// <summary>
    /// Suggested correction if email has typos
    /// </summary>
    public string? SuggestedCorrection { get; set; }
}

/// <summary>
/// Email suppression management result
/// </summary>
public class SuppressionResult
{
    /// <summary>
    /// Whether the operation was successful
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Email address that was managed
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Whether the email is currently suppressed
    /// </summary>
    public bool IsSuppressed { get; set; }

    /// <summary>
    /// Reason for suppression
    /// </summary>
    public string? SuppressionReason { get; set; }

    /// <summary>
    /// When the suppression was added
    /// </summary>
    public DateTime? SuppressedAt { get; set; }
}

/// <summary>
/// Email suppression actions
/// </summary>
public enum SuppressionAction
{
    Check = 1,    // Check if email is suppressed
    Add = 2,      // Add email to suppression list
    Remove = 3    // Remove email from suppression list
}