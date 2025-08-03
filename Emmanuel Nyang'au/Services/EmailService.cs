using Microsoft.Extensions.Options;
using PortfolioSite.Configuration;
using PortfolioSite.Models.Entities;
using PortfolioSite.Models.Enums;
using PortfolioSite.Models.ViewModels;
using PortfolioSite.Services.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Net.Mail;
using System.Text;

namespace PortfolioSite.Services;

/// <summary>
/// Service for handling email operations using SendGrid
/// </summary>
public class EmailService : IEmailService
{
    private readonly EmailOptions _emailOptions;
    private readonly ISendGridClient _sendGridClient;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<EmailOptions> emailOptions,
        ILogger<EmailService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _emailOptions = emailOptions.Value;
        _logger = logger;

        // Initialize SendGrid client
        _sendGridClient = new SendGridClient(httpClientFactory.CreateClient(), _emailOptions.SendGridApiKey);
    }

    /// <inheritdoc />
    public async Task<bool> SendContactNotificationAsync(ContactRequest contactRequest)
    {
        try
        {
            _logger.LogInformation("Sending contact notification for request from {Email}", contactRequest.Email);

            var subject = $"{_emailOptions.ContactSubjectPrefix} {contactRequest.Subject}";
            var htmlContent = GenerateContactNotificationHtml(contactRequest);
            var plainTextContent = GenerateContactNotificationText(contactRequest);

            var message = new SendGridMessage
            {
                From = new EmailAddress(_emailOptions.FromEmail, _emailOptions.FromName),
                Subject = subject,
                HtmlContent = htmlContent,
                PlainTextContent = plainTextContent
            };

            message.AddTo(_emailOptions.ContactEmail);

            // Add reply-to header so you can reply directly to the sender
            message.ReplyTo = new EmailAddress(contactRequest.Email, contactRequest.Name);

            // Add tracking categories for analytics
            message.AddCategory("contact-form");
            message.AddCategory($"priority-{contactRequest.Priority.ToString().ToLower()}");
            message.AddCategory($"type-{contactRequest.ProjectType.ToString().ToLower()}");

            // Add custom headers for filtering
            message.AddHeader("X-Contact-Source", contactRequest.Source);
            message.AddHeader("X-Contact-Budget", contactRequest.BudgetRange.ToString());
            message.AddHeader("X-Contact-Timeline", contactRequest.Timeline.ToString());

            var response = await _sendGridClient.SendEmailAsync(message);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Contact notification sent successfully for {Email}", contactRequest.Email);
                return true;
            }
            else
            {
                var errorBody = await response.Body.ReadAsStringAsync();
                _logger.LogError("Failed to send contact notification. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, errorBody);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while sending contact notification for {Email}", contactRequest.Email);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> SendAutoReplyAsync(ContactRequest contactRequest)
    {
        try
        {
            if (!_emailOptions.AutoReply.Enabled)
            {
                _logger.LogDebug("Auto-reply is disabled, skipping for {Email}", contactRequest.Email);
                return true;
            }

            _logger.LogInformation("Sending auto-reply to {Email}", contactRequest.Email);

            var subject = _emailOptions.AutoReply.Subject;
            var htmlContent = GenerateAutoReplyHtml(contactRequest);
            var plainTextContent = GenerateAutoReplyText(contactRequest);

            var message = new SendGridMessage
            {
                From = new EmailAddress(_emailOptions.FromEmail, _emailOptions.FromName),
                Subject = subject,
                HtmlContent = htmlContent,
                PlainTextContent = plainTextContent
            };

            message.AddTo(contactRequest.Email, contactRequest.Name);

            // Add tracking categories
            message.AddCategory("auto-reply");
            message.AddCategory("contact-form");

            // Add unsubscribe link if marketing consent was given
            if (contactRequest.MarketingConsent)
            {
                message.SetClickTracking(true, true);
                message.SetOpenTracking(true);
            }

            var response = await _sendGridClient.SendEmailAsync(message);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Auto-reply sent successfully to {Email}", contactRequest.Email);
                return true;
            }
            else
            {
                var errorBody = await response.Body.ReadAsStringAsync();
                _logger.LogError("Failed to send auto-reply. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, errorBody);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while sending auto-reply to {Email}", contactRequest.Email);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> SendCustomEmailAsync(string toEmail, string toName, string subject, string htmlContent, string? plainTextContent = null)
    {
        try
        {
            _logger.LogInformation("Sending custom email to {Email} with subject: {Subject}", toEmail, subject);

            var message = new SendGridMessage
            {
                From = new EmailAddress(_emailOptions.FromEmail, _emailOptions.FromName),
                Subject = subject,
                HtmlContent = htmlContent,
                PlainTextContent = plainTextContent ?? ConvertHtmlToPlainText(htmlContent)
            };

            message.AddTo(toEmail, toName);

            // Add tracking category
            message.AddCategory("custom-email");

            var response = await _sendGridClient.SendEmailAsync(message);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Custom email sent successfully to {Email}", toEmail);
                return true;
            }
            else
            {
                var errorBody = await response.Body.ReadAsStringAsync();
                _logger.LogError("Failed to send custom email. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, errorBody);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while sending custom email to {Email}", toEmail);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> SendBulkEmailAsync(List<EmailRecipient> recipients, string subject, string htmlContent, string? plainTextContent = null)
    {
        try
        {
            _logger.LogInformation("Sending bulk email to {RecipientCount} recipients", recipients.Count);

            var message = new SendGridMessage
            {
                From = new EmailAddress(_emailOptions.FromEmail, _emailOptions.FromName),
                Subject = subject,
                HtmlContent = htmlContent,
                PlainTextContent = plainTextContent ?? ConvertHtmlToPlainText(htmlContent)
            };

            // Add all recipients
            foreach (var recipient in recipients)
            {
                message.AddTo(recipient.Email, recipient.Name);
            }

            // Add tracking category
            message.AddCategory("bulk-email");

            var response = await _sendGridClient.SendEmailAsync(message);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Bulk email sent successfully to {RecipientCount} recipients", recipients.Count);
                return true;
            }
            else
            {
                var errorBody = await response.Body.ReadAsStringAsync();
                _logger.LogError("Failed to send bulk email. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, errorBody);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred while sending bulk email to {RecipientCount} recipients", recipients.Count);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            _logger.LogInformation("Testing SendGrid connection");

            // Send a test email to the configured contact email
            var message = new SendGridMessage
            {
                From = new EmailAddress(_emailOptions.FromEmail, _emailOptions.FromName),
                Subject = "Portfolio Site - Email Service Test",
                HtmlContent = "<p>This is a test email to verify the email service is working correctly.</p>",
                PlainTextContent = "This is a test email to verify the email service is working correctly."
            };

            message.AddTo(_emailOptions.ContactEmail);
            message.AddCategory("test-email");

            var response = await _sendGridClient.SendEmailAsync(message);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Email service test successful");
                return true;
            }
            else
            {
                var errorBody = await response.Body.ReadAsStringAsync();
                _logger.LogError("Email service test failed. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, errorBody);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception occurred during email service test");
            return false;
        }
    }

    #region Private Methods

    /// <summary>
    /// Generates HTML content for contact notification email
    /// </summary>
    private string GenerateContactNotificationHtml(ContactRequest contactRequest)
    {
        var template = _emailOptions.Templates.ContactNotificationTemplate;

        if (string.IsNullOrEmpty(template))
        {
            // Fallback template
            template = @"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <h2 style='color: #333; border-bottom: 2px solid #007acc; padding-bottom: 10px;'>New Contact Form Submission</h2>
                    
                    <div style='background: #f9f9f9; padding: 20px; border-radius: 5px; margin: 20px 0;'>
                        <p><strong>Name:</strong> {Name}</p>
                        <p><strong>Email:</strong> <a href='mailto:{Email}'>{Email}</a></p>
                        {PhoneSection}
                        {CompanySection}
                        <p><strong>Project Type:</strong> {ProjectType}</p>
                        <p><strong>Budget Range:</strong> {BudgetRange}</p>
                        <p><strong>Timeline:</strong> {Timeline}</p>
                        {ReferralSection}
                    </div>
                    
                    <div style='background: white; padding: 20px; border-left: 4px solid #007acc; margin: 20px 0;'>
                        <h3 style='margin-top: 0; color: #333;'>Message:</h3>
                        <p style='line-height: 1.6; color: #555;'>{Message}</p>
                    </div>
                    
                    <div style='background: #f0f0f0; padding: 15px; border-radius: 5px; font-size: 12px; color: #666;'>
                        <p><strong>Submission Details:</strong></p>
                        <p>Submitted: {SubmittedAt}</p>
                        <p>IP Address: {IpAddress}</p>
                        <p>Source: {Source}</p>
                        {UtmSection}
                    </div>
                </div>";
        }

        // Replace placeholders
        var html = template
            .Replace("{Name}", contactRequest.Name)
            .Replace("{Email}", contactRequest.Email)
            .Replace("{ProjectType}", contactRequest.ProjectType.GetDescription())
            .Replace("{BudgetRange}", contactRequest.BudgetRange.GetDescription())
            .Replace("{Timeline}", contactRequest.Timeline.GetDescription())
            .Replace("{Message}", contactRequest.Message.Replace("\n", "<br>"))
            .Replace("{SubmittedAt}", contactRequest.SubmittedAt.ToString("yyyy-MM-dd HH:mm:ss UTC"))
            .Replace("{IpAddress}", contactRequest.IpAddress)
            .Replace("{Source}", contactRequest.Source);

        // Add optional sections
        html = html.Replace("{PhoneSection}",
            !string.IsNullOrEmpty(contactRequest.Phone) ? $"<p><strong>Phone:</strong> <a href='tel:{contactRequest.Phone}'>{contactRequest.Phone}</a></p>" : "");

        html = html.Replace("{CompanySection}",
            !string.IsNullOrEmpty(contactRequest.Company) ? $"<p><strong>Company:</strong> {contactRequest.Company}</p>" : "");

        html = html.Replace("{ReferralSection}",
            !string.IsNullOrEmpty(contactRequest.ReferralSource) ? $"<p><strong>Referral Source:</strong> {contactRequest.ReferralSource}</p>" : "");

        // Add UTM parameters if available
        var utmSection = "";
        if (contactRequest.UtmParameters != null)
        {
            utmSection = $@"
                <p><strong>UTM Parameters:</strong></p>
                <ul style='margin: 5px 0; padding-left: 20px;'>
                    <li>Source: {contactRequest.UtmParameters.Source}</li>
                    <li>Medium: {contactRequest.UtmParameters.Medium}</li>
                    <li>Campaign: {contactRequest.UtmParameters.Campaign}</li>
                </ul>";
        }
        html = html.Replace("{UtmSection}", utmSection);

        return html;
    }

    /// <summary>
    /// Generates plain text content for contact notification email
    /// </summary>
    private string GenerateContactNotificationText(ContactRequest contactRequest)
    {
        var sb = new StringBuilder();
        sb.AppendLine("NEW CONTACT FORM SUBMISSION");
        sb.AppendLine("==============================");
        sb.AppendLine();
        sb.AppendLine($"Name: {contactRequest.Name}");
        sb.AppendLine($"Email: {contactRequest.Email}");

        if (!string.IsNullOrEmpty(contactRequest.Phone))
            sb.AppendLine($"Phone: {contactRequest.Phone}");

        if (!string.IsNullOrEmpty(contactRequest.Company))
            sb.AppendLine($"Company: {contactRequest.Company}");

        sb.AppendLine($"Project Type: {contactRequest.ProjectType.GetDescription()}");
        sb.AppendLine($"Budget Range: {contactRequest.BudgetRange.GetDescription()}");
        sb.AppendLine($"Timeline: {contactRequest.Timeline.GetDescription()}");

        if (!string.IsNullOrEmpty(contactRequest.ReferralSource))
            sb.AppendLine($"Referral Source: {contactRequest.ReferralSource}");

        sb.AppendLine();
        sb.AppendLine("MESSAGE:");
        sb.AppendLine("--------");
        sb.AppendLine(contactRequest.Message);
        sb.AppendLine();
        sb.AppendLine("SUBMISSION DETAILS:");
        sb.AppendLine("------------------");
        sb.AppendLine($"Submitted: {contactRequest.SubmittedAt:yyyy-MM-dd HH:mm:ss UTC}");
        sb.AppendLine($"IP Address: {contactRequest.IpAddress}");
        sb.AppendLine($"Source: {contactRequest.Source}");

        return sb.ToString();
    }

    /// <summary>
    /// Generates HTML content for auto-reply email
    /// </summary>
    private string GenerateAutoReplyHtml(ContactRequest contactRequest)
    {
        var template = _emailOptions.AutoReply.BodyTemplate;

        if (string.IsNullOrEmpty(template))
        {
            template = @"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <h2 style='color: #333;'>Thanks for reaching out, {Name}!</h2>
                    
                    <p>I've received your inquiry about <strong>{ProjectType}</strong> and will get back to you within 24-48 hours.</p>
                    
                    <p>In the meantime, feel free to:</p>
                    <ul>
                        <li><a href='{WebsiteUrl}/Work'>Browse my latest work</a></li>
                        <li><a href='{WebsiteUrl}/Services'>Learn more about my services</a></li>
                        <li>Connect with me on <a href='#'>LinkedIn</a></li>
                    </ul>
                    
                    <p>Thanks again for your interest!</p>
                    
                    <p>Best regards,<br>{MyName}</p>
                    
                    <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;'>
                    <p style='font-size: 12px; color: #666;'>
                        This is an automated response. If you need immediate assistance, please call me directly.
                    </p>
                </div>";
        }

        // Replace placeholders
        var html = template
            .Replace("{Name}", contactRequest.Name)
            .Replace("{ProjectType}", contactRequest.ProjectType.GetDescription())
            .Replace("{WebsiteUrl}", "https://yoursite.com") // TODO: Get this from configuration
            .Replace("{MyName}", _emailOptions.FromName);

        return html;
    }

    /// <summary>
    /// Generates plain text content for auto-reply email
    /// </summary>
    private string GenerateAutoReplyText(ContactRequest contactRequest)
    {
        return $@"Hi {contactRequest.Name},

Thank you for contacting me! I've received your inquiry about {contactRequest.ProjectType.GetDescription()} and will get back to you within 24-48 hours.

In the meantime, feel free to browse my latest work and learn more about my services on my website.

Thanks again for your interest!

Best regards,
{_emailOptions.FromName}

---
This is an automated response. If you need immediate assistance, please call me directly.";
    }

    /// <summary>
    /// Converts HTML content to plain text (basic implementation)
    /// </summary>
    private static string ConvertHtmlToPlainText(string html)
    {
        if (string.IsNullOrEmpty(html))
            return string.Empty;

        // Basic HTML to text conversion
        var text = html
            .Replace("<br>", "\n")
            .Replace("<br/>", "\n")
            .Replace("<br />", "\n")
            .Replace("</p>", "\n\n")
            .Replace("</div>", "\n")
            .Replace("</h1>", "\n\n")
            .Replace("</h2>", "\n\n")
            .Replace("</h3>", "\n\n")
            .Replace("</li>", "\n");

        // Remove all HTML tags
        text = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]*>", "");

        // Clean up extra whitespace
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\n\s*\n", "\n\n");
        text = text.Trim();

        return text;
    }

    #endregion
}