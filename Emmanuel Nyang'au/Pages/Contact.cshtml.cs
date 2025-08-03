using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using PortfolioSite.Models.Entities;
using PortfolioSite.Models.Enums;
using PortfolioSite.Models.ViewModels;
using PortfolioSite.Services.Interfaces;
using PortfolioSite.Utilities;
using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Pages;

public class ContactModel : PageModel
{
    private readonly IContactService _contactService;
    private readonly IEmailService _emailService;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ContactModel> _logger;

    [BindProperty]
    public ContactViewModel ContactForm { get; set; } = new();

    public ContactModel(
        IContactService contactService,
        IEmailService emailService,
        IMemoryCache cache,
        ILogger<ContactModel> logger)
    {
        _contactService = contactService;
        _emailService = emailService;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        // Initialize form with timestamp for security validation
        ContactForm.FormTimestamp = DateTime.UtcNow.Ticks.ToString();

        // Track page visit for analytics
        _logger.LogInformation("Contact page visited from IP: {IpAddress}, UserAgent: {UserAgent}",
            GetClientIpAddress(), Request.Headers["User-Agent"].ToString());

        return Page();
    }

    public async Task<IActionResult> OnPostSubmitContactAsync()
    {
        try
        {
            // Security validations
            if (!IsValidSubmission())
            {
                _logger.LogWarning("Invalid contact form submission detected from IP: {IpAddress}", GetClientIpAddress());
                return Page();
            }

            // Rate limiting check
            if (!await IsWithinRateLimitsAsync())
            {
                ModelState.AddModelError("", "Too many submissions. Please wait before submitting again.");
                return Page();
            }

            // Validate model
            if (!ModelState.IsValid)
            {
                _logger.LogInformation("Contact form validation failed: {ValidationErrors}",
                    string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return Page();
            }

            // Create contact request entity
            var contactRequest = new ContactRequest
            {
                Name = ContactForm.Name.Trim(),
                Email = ContactForm.Email.Trim().ToLowerInvariant(),
                Phone = ContactForm.Phone?.Trim() ?? string.Empty,
                Company = ContactForm.Company?.Trim() ?? string.Empty,
                JobTitle = ContactForm.JobTitle?.Trim() ?? string.Empty,
                ProjectType = ContactForm.ProjectType,
                BudgetRange = ContactForm.BudgetRange,
                Timeline = ContactForm.Timeline,
                Subject = ContactForm.Subject.Trim(),
                Message = ContactForm.Message.Trim(),
                ReferralSource = ContactForm.ReferralSource?.Trim() ?? string.Empty,
                SubscribeToNewsletter = ContactForm.SubscribeToNewsletter,
                MarketingConsent = ContactForm.MarketingConsent,

                // System fields
                IpAddress = GetClientIpAddress(),
                UserAgent = Request.Headers["User-Agent"].ToString(),
                Referrer = Request.Headers["Referer"].ToString(),
                Source = "Contact Form",
                SubmittedAt = DateTime.UtcNow,

                // Priority calculation
                Priority = CalculatePriority(ContactForm),

                // Lead scoring
                LeadScore = CalculateLeadScore(ContactForm),

                // UTM parameters (if available)
                UtmParameters = ExtractUtmParameters()
            };

            // Save contact request
            var savedRequest = await _contactService.CreateContactRequestAsync(contactRequest);

            if (savedRequest == null)
            {
                ModelState.AddModelError("", "Sorry, there was an error processing your request. Please try again.");
                return Page();
            }

            // Send notification email to site owner
            var notificationSent = await _emailService.SendContactNotificationAsync(savedRequest);
            if (!notificationSent)
            {
                _logger.LogError("Failed to send contact notification email for request ID: {RequestId}", savedRequest.Id);
            }

            // Send auto-reply to user
            var autoReplySent = await _emailService.SendAutoReplyAsync(savedRequest);
            if (autoReplySent)
            {
                savedRequest.AutoReplySent = true;
                await _contactService.UpdateContactRequestAsync(savedRequest);
            }

            _logger.LogInformation("Contact form submitted successfully. Request ID: {RequestId}, Email: {Email}, ProjectType: {ProjectType}",
                savedRequest.Id, savedRequest.Email, savedRequest.ProjectType);

            // Redirect to success page to prevent resubmission
            return RedirectToPage("/ContactSuccess", new
            {
                name = ContactForm.Name,
                email = ContactForm.Email,
                projectType = ContactForm.ProjectType.ToString()
            });
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning("Contact form validation error: {Error}", ex.Message);
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing contact form submission");
            ModelState.AddModelError("", "Sorry, there was an unexpected error. Please try again or contact us directly.");
            return Page();
        }
    }

    #region Private Methods

    /// <summary>
    /// Validates the submission for security (honeypot, timing, etc.)
    /// </summary>
    private bool IsValidSubmission()
    {
        // Check honeypot field
        if (!string.IsNullOrEmpty(ContactForm.HoneypotField))
        {
            _logger.LogWarning("Honeypot field filled - potential spam from IP: {IpAddress}", GetClientIpAddress());
            return false;
        }

        // Check form timing (prevent too-fast submissions)
        if (long.TryParse(ContactForm.FormTimestamp, out long formTimestamp))
        {
            var submissionTime = DateTime.UtcNow;
            var formLoadTime = new DateTime(formTimestamp);
            var timeDifference = submissionTime - formLoadTime;

            // Form must be open for at least 5 seconds (human interaction time)
            if (timeDifference.TotalSeconds < 5)
            {
                _logger.LogWarning("Form submitted too quickly - potential bot from IP: {IpAddress}", GetClientIpAddress());
                return false;
            }

            // Form shouldn't be open for more than 2 hours (prevent stale submissions)
            if (timeDifference.TotalHours > 2)
            {
                ModelState.AddModelError("", "This form has expired. Please refresh the page and try again.");
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Checks if the submission is within rate limits
    /// </summary>
    private async Task<bool> IsWithinRateLimitsAsync()
    {
        var clientIp = GetClientIpAddress();
        var email = ContactForm.Email.ToLowerInvariant();

        // Check IP-based rate limiting (5 submissions per hour)
        var ipCacheKey = $"contact_rate_limit_ip_{clientIp}";
        var ipSubmissions = _cache.Get<List<DateTime>>(ipCacheKey) ?? new List<DateTime>();
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);

        // Remove old submissions
        ipSubmissions.RemoveAll(dt => dt < oneHourAgo);

        if (ipSubmissions.Count >= 5)
        {
            _logger.LogWarning("IP rate limit exceeded for {IpAddress}", clientIp);
            return false;
        }

        // Check email-based rate limiting (3 submissions per day)
        var emailCacheKey = $"contact_rate_limit_email_{email}";
        var emailSubmissions = _cache.Get<List<DateTime>>(emailCacheKey) ?? new List<DateTime>();
        var oneDayAgo = DateTime.UtcNow.AddDays(-1);

        // Remove old submissions
        emailSubmissions.RemoveAll(dt => dt < oneDayAgo);

        if (emailSubmissions.Count >= 3)
        {
            _logger.LogWarning("Email rate limit exceeded for {Email}", email);
            return false;
        }

        // Update cache with new submission
        ipSubmissions.Add(DateTime.UtcNow);
        emailSubmissions.Add(DateTime.UtcNow);

        _cache.Set(ipCacheKey, ipSubmissions, TimeSpan.FromHours(1));
        _cache.Set(emailCacheKey, emailSubmissions, TimeSpan.FromDays(1));

        return true;
    }

    /// <summary>
    /// Calculates the priority level based on form data
    /// </summary>
    private ContactPriority CalculatePriority(ContactViewModel form)
    {
        var score = 0;

        // Budget-based priority
        score += form.BudgetRange switch
        {
            BudgetRange.FiftyKPlus => 4,
            BudgetRange.TwentyFiveToFiftyK => 3,
            BudgetRange.TenToTwentyFiveK => 2,
            BudgetRange.FiveToTenK => 1,
            _ => 0
        };

        // Timeline-based priority
        score += form.Timeline switch
        {
            ProjectTimeline.ASAP => 3,
            ProjectTimeline.OneWeek => 2,
            ProjectTimeline.OneMonth => 1,
            _ => 0
        };

        // Company presence indicates serious inquiry
        if (!string.IsNullOrEmpty(form.Company))
            score += 1;

        // Phone number indicates serious inquiry
        if (!string.IsNullOrEmpty(form.Phone))
            score += 1;

        return score switch
        {
            >= 6 => ContactPriority.Urgent,
            >= 4 => ContactPriority.High,
            >= 2 => ContactPriority.Normal,
            _ => ContactPriority.Low
        };
    }

    /// <summary>
    /// Calculates lead score (1-100) for lead qualification
    /// </summary>
    private int CalculateLeadScore(ContactViewModel form)
    {
        var score = 50; // Base score

        // Budget scoring (30 points possible)
        score += form.BudgetRange switch
        {
            BudgetRange.FiftyKPlus => 30,
            BudgetRange.TwentyFiveToFiftyK => 25,
            BudgetRange.TenToTwentyFiveK => 20,
            BudgetRange.FiveToTenK => 15,
            BudgetRange.OneToFiveK => 10,
            BudgetRange.Under1K => 5,
            _ => 0
        };

        // Timeline scoring (15 points possible)
        score += form.Timeline switch
        {
            ProjectTimeline.ASAP => 15,
            ProjectTimeline.OneWeek => 12,
            ProjectTimeline.OneMonth => 10,
            ProjectTimeline.OneToThreeMonths => 8,
            ProjectTimeline.ThreeToSixMonths => 5,
            _ => 2
        };

        // Completeness scoring (10 points possible)
        if (!string.IsNullOrEmpty(form.Company)) score += 3;
        if (!string.IsNullOrEmpty(form.Phone)) score += 3;
        if (!string.IsNullOrEmpty(form.JobTitle)) score += 2;
        if (!string.IsNullOrEmpty(form.ReferralSource)) score += 2;

        // Message quality scoring (5 points possible)
        if (form.Message.Length > 100) score += 2;
        if (form.Message.Length > 300) score += 2;
        if (form.Message.Contains("deadline") || form.Message.Contains("urgent")) score += 1;

        return Math.Min(100, Math.Max(1, score));
    }

    /// <summary>
    /// Extracts UTM parameters from the request
    /// </summary>
    private UtmParameters? ExtractUtmParameters()
    {
        var utmSource = Request.Query["utm_source"].FirstOrDefault();
        var utmMedium = Request.Query["utm_medium"].FirstOrDefault();
        var utmCampaign = Request.Query["utm_campaign"].FirstOrDefault();
        var utmTerm = Request.Query["utm_term"].FirstOrDefault();
        var utmContent = Request.Query["utm_content"].FirstOrDefault();

        if (string.IsNullOrEmpty(utmSource) && string.IsNullOrEmpty(utmMedium) && string.IsNullOrEmpty(utmCampaign))
            return null;

        return new UtmParameters
        {
            Source = utmSource ?? string.Empty,
            Medium = utmMedium ?? string.Empty,
            Campaign = utmCampaign ?? string.Empty,
            Term = utmTerm ?? string.Empty,
            Content = utmContent ?? string.Empty
        };
    }

    /// <summary>
    /// Gets the client's IP address, handling proxies and load balancers
    /// </summary>
    private string GetClientIpAddress()
    {
        // Check for X-Forwarded-For header (common with proxies/load balancers)
        var forwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            // Take the first IP if there are multiple
            return forwardedFor.Split(',')[0].Trim();
        }

        // Check for X-Real-IP header (Nginx)
        var realIp = Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIp))
        {
            return realIp;
        }

        // Fallback to connection remote IP
        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }

    #endregion
}