namespace PortfolioSite.Configuration;

/// <summary>
/// Configuration options for email services
/// </summary>
public class EmailOptions
{
    public const string SectionName = "Email";

    /// <summary>
    /// SendGrid API key for sending emails
    /// </summary>
    public string SendGridApiKey { get; set; } = string.Empty;

    /// <summary>
    /// From email address for outgoing emails
    /// </summary>
    public string FromEmail { get; set; } = string.Empty;

    /// <summary>
    /// Display name for the from email
    /// </summary>
    public string FromName { get; set; } = string.Empty;

    /// <summary>
    /// Email address to receive contact form submissions
    /// </summary>
    public string ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// Subject prefix for contact form emails
    /// </summary>
    public string ContactSubjectPrefix { get; set; } = "[Portfolio Contact]";

    /// <summary>
    /// Auto-reply template settings
    /// </summary>
    public AutoReplySettings AutoReply { get; set; } = new();

    /// <summary>
    /// Email template settings
    /// </summary>
    public EmailTemplateSettings Templates { get; set; } = new();

    /// <summary>
    /// Rate limiting settings for contact form
    /// </summary>
    public EmailRateLimitSettings RateLimit { get; set; } = new();
}

public class AutoReplySettings
{
    /// <summary>
    /// Whether to send auto-reply emails
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Subject line for auto-reply emails
    /// </summary>
    public string Subject { get; set; } = "Thanks for reaching out!";

    /// <summary>
    /// Auto-reply email body template
    /// </summary>
    public string BodyTemplate { get; set; } = @"
        Hi {Name},

        Thank you for contacting me! I've received your message and will get back to you within 24-48 hours.

        In the meantime, feel free to check out my latest work at {WebsiteUrl} or connect with me on social media.

        Best regards,
        {MyName}
    ";
}

public class EmailTemplateSettings
{
    /// <summary>
    /// Contact form notification template
    /// </summary>
    public string ContactNotificationTemplate { get; set; } = @"
        <h2>New Contact Form Submission</h2>
        <p><strong>Name:</strong> {Name}</p>
        <p><strong>Email:</strong> {Email}</p>
        <p><strong>Project Type:</strong> {ProjectType}</p>
        <p><strong>Budget Range:</strong> {BudgetRange}</p>
        <p><strong>Message:</strong></p>
        <blockquote>{Message}</blockquote>
        <p><small>Submitted at: {SubmittedAt}</small></p>
    ";

    /// <summary>
    /// Newsletter subscription template (future use)
    /// </summary>
    public string NewsletterTemplate { get; set; } = string.Empty;
}

public class EmailRateLimitSettings
{
    /// <summary>
    /// Maximum emails per IP address per hour
    /// </summary>
    public int MaxEmailsPerHour { get; set; } = 5;

    /// <summary>
    /// Maximum emails per email address per day
    /// </summary>
    public int MaxEmailsPerDay { get; set; } = 3;

    /// <summary>
    /// Cooldown period between emails from same IP (in minutes)
    /// </summary>
    public int CooldownMinutes { get; set; } = 10;
}