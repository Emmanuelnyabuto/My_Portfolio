using Microsoft.AspNetCore.Mvc;
using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;
using PortfolioSite.Models.ViewModels;
using PortfolioSite.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PortfolioSite.Pages.Shared.Components.ContactForm;

/// <summary>
/// View component for rendering contact forms throughout the site
/// </summary>
public class ContactFormViewComponent : ViewComponent
{
    private readonly IContactService _contactService;
    private readonly ILogger<ContactFormViewComponent> _logger;
    private readonly IConfiguration _configuration;

    public ContactFormViewComponent(
        IContactService contactService,
        ILogger<ContactFormViewComponent> logger,
        IConfiguration configuration)
    {
        _contactService = contactService;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Invoke the contact form component
    /// </summary>
    /// <param name="formType">Type of contact form (default, inline, modal, etc.)</param>
    /// <param name="source">Source page or context</param>
    /// <param name="prefilledData">Pre-filled form data</param>
    /// <param name="showFields">Comma-separated list of fields to show</param>
    /// <param name="title">Custom form title</param>
    /// <param name="description">Custom form description</param>
    /// <param name="submitText">Custom submit button text</param>
    /// <param name="cssClass">Additional CSS classes</param>
    /// <param name="enableAnalytics">Whether to enable form analytics</param>
    /// <returns>Contact form view</returns>
    public async Task<IViewComponentResult> InvokeAsync(
        string formType = "default",
        string source = "",
        CreateContactRequestDto? prefilledData = null,
        string showFields = "",
        string title = "",
        string description = "",
        string submitText = "Send Message",
        string cssClass = "",
        bool enableAnalytics = true)
    {
        try
        {
            var viewModel = new ContactFormViewModel
            {
                FormType = formType,
                Source = !string.IsNullOrEmpty(source) ? source : ViewContext.RouteData.Values["page"]?.ToString() ?? "Unknown",
                ContactRequest = prefilledData ?? new CreateContactRequestDto(),
                Configuration = await BuildFormConfiguration(formType, showFields, title, description, submitText, cssClass),
                ProjectTypes = GetProjectTypeOptions(),
                BudgetRanges = GetBudgetRangeOptions(),
                Timelines = GetTimelineOptions(),
                ReferralSources = GetReferralSourceOptions(),
                EnableAnalytics = enableAnalytics,
                FormId = $"contact-form-{Guid.NewGuid():N}",
                AntiForgeryToken = GetAntiForgeryToken()
            };

            // Set UTM parameters if available
            viewModel.ContactRequest.UtmParameters = ExtractUtmParameters();

            // Set visitor information
            SetVisitorInformation(viewModel.ContactRequest);

            _logger.LogDebug("ContactForm component invoked: Type={FormType}, Source={Source}", formType, viewModel.Source);

            return View(GetViewName(formType), viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invoking ContactForm component: FormType={FormType}, Source={Source}", formType, source);

            // Return minimal fallback form
            var fallbackModel = new ContactFormViewModel
            {
                FormType = "error",
                Source = source,
                ContactRequest = new CreateContactRequestDto(),
                Configuration = new ContactFormConfiguration
                {
                    Title = "Contact Us",
                    Description = "Get in touch with us.",
                    SubmitText = "Send Message"
                }
            };

            return View("Error", fallbackModel);
        }
    }

    /// <summary>
    /// Build form configuration based on parameters
    /// </summary>
    private async Task<ContactFormConfiguration> BuildFormConfiguration(
        string formType,
        string showFields,
        string title,
        string description,
        string submitText,
        string cssClass)
    {
        var config = new ContactFormConfiguration
        {
            FormType = formType,
            Title = !string.IsNullOrEmpty(title) ? title : GetDefaultTitle(formType),
            Description = !string.IsNullOrEmpty(description) ? description : GetDefaultDescription(formType),
            SubmitText = submitText,
            CssClass = cssClass,
            ShowProgressBar = _configuration.GetValue<bool>("Customization:ContactForm:ShowProgressBar", true),
            ShowCharacterCounter = _configuration.GetValue<bool>("Customization:ContactForm:ShowCharacterCounter", true),
            EnableFileUploads = _configuration.GetValue<bool>("Customization:ContactForm:EnableFileUploads", false),
            RequirePhoneNumber = _configuration.GetValue<bool>("Customization:ContactForm:RequirePhoneNumber", false),
            RequireCompanyName = _configuration.GetValue<bool>("Customization:ContactForm:RequireCompanyName", false),
            ShowBudgetField = _configuration.GetValue<bool>("Customization:ContactForm:ShowBudgetField", true),
            ShowTimelineField = _configuration.GetValue<bool>("Customization:ContactForm:ShowTimelineField", true),
            ShowReferralSource = _configuration.GetValue<bool>("Customization:ContactForm:ShowReferralSource", true)
        };

        // Parse show fields parameter
        if (!string.IsNullOrEmpty(showFields))
        {
            var fields = showFields.Split(',').Select(f => f.Trim().ToLower()).ToList();
            config.VisibleFields = new ContactFormFields
            {
                Name = fields.Contains("name"),
                Email = fields.Contains("email"),
                Phone = fields.Contains("phone"),
                Company = fields.Contains("company"),
                JobTitle = fields.Contains("jobtitle"),
                ProjectType = fields.Contains("projecttype"),
                Budget = fields.Contains("budget"),
                Timeline = fields.Contains("timeline"),
                Subject = fields.Contains("subject"),
                Message = fields.Contains("message"),
                ReferralSource = fields.Contains("referralsource"),
                Newsletter = fields.Contains("newsletter"),
                Marketing = fields.Contains("marketing")
            };
        }
        else
        {
            config.VisibleFields = GetDefaultVisibleFields(formType);
        }

        return config;
    }

    /// <summary>
    /// Get default form title based on type
    /// </summary>
    private string GetDefaultTitle(string formType) => formType switch
    {
        "inline" => "Let's Work Together",
        "modal" => "Get In Touch",
        "consultation" => "Schedule a Consultation",
        "quote" => "Request a Quote",
        "callback" => "Request a Callback",
        "newsletter" => "Stay Updated",
        _ => "Contact Us"
    };

    /// <summary>
    /// Get default form description based on type
    /// </summary>
    private string GetDefaultDescription(string formType) => formType switch
    {
        "inline" => "Ready to bring your vision to life? Let's discuss your project.",
        "modal" => "Have a question or want to work together? Drop us a message.",
        "consultation" => "Schedule a free consultation to discuss your project needs.",
        "quote" => "Tell us about your project and we'll provide a detailed quote.",
        "callback" => "Leave your details and we'll call you back within 24 hours.",
        "newsletter" => "Subscribe to get updates on our latest work and insights.",
        _ => "We'd love to hear from you. Send us a message and we'll respond as soon as possible."
    };

    /// <summary>
    /// Get default visible fields based on form type
    /// </summary>
    private ContactFormFields GetDefaultVisibleFields(string formType) => formType switch
    {
        "inline" => new ContactFormFields
        {
            Name = true,
            Email = true,
            ProjectType = true,
            Budget = true,
            Message = true,
            Newsletter = true
        },
        "modal" => new ContactFormFields
        {
            Name = true,
            Email = true,
            Subject = true,
            Message = true
        },
        "consultation" => new ContactFormFields
        {
            Name = true,
            Email = true,
            Phone = true,
            Company = true,
            ProjectType = true,
            Timeline = true,
            Message = true
        },
        "quote" => new ContactFormFields
        {
            Name = true,
            Email = true,
            Phone = true,
            Company = true,
            ProjectType = true,
            Budget = true,
            Timeline = true,
            Subject = true,
            Message = true,
            ReferralSource = true
        },
        "callback" => new ContactFormFields
        {
            Name = true,
            Email = true,
            Phone = true,
            ProjectType = true,
            Message = true
        },
        "newsletter" => new ContactFormFields
        {
            Name = true,
            Email = true,
            Newsletter = true
        },
        _ => new ContactFormFields
        {
            Name = true,
            Email = true,
            Phone = true,
            Company = true,
            JobTitle = true,
            ProjectType = true,
            Budget = true,
            Timeline = true,
            Subject = true,
            Message = true,
            ReferralSource = true,
            Newsletter = true,
            Marketing = true
        }
    };

    /// <summary>
    /// Get view name based on form type
    /// </summary>
    private string GetViewName(string formType) => formType switch
    {
        "inline" => "Inline",
        "modal" => "Modal",
        "consultation" => "Consultation",
        "quote" => "Quote",
        "callback" => "Callback",
        "newsletter" => "Newsletter",
        "error" => "Error",
        _ => "Default"
    };

    /// <summary>
    /// Get project type options for dropdown
    /// </summary>
    private List<SelectOption> GetProjectTypeOptions()
    {
        return Enum.GetValues<ProjectType>()
            .Select(pt => new SelectOption
            {
                Value = ((int)pt).ToString(),
                Text = pt.GetDisplayName(),
                Group = GetProjectTypeGroup(pt)
            })
            .ToList();
    }

    /// <summary>
    /// Get budget range options for dropdown
    /// </summary>
    private List<SelectOption> GetBudgetRangeOptions()
    {
        return Enum.GetValues<BudgetRange>()
            .Select(br => new SelectOption
            {
                Value = ((int)br).ToString(),
                Text = br.GetDisplayName(),
                CssClass = br.GetCssClass()
            })
            .ToList();
    }

    /// <summary>
    /// Get timeline options for dropdown
    /// </summary>
    private List<SelectOption> GetTimelineOptions()
    {
        return Enum.GetValues<ProjectTimeline>()
            .Select(tl => new SelectOption
            {
                Value = ((int)tl).ToString(),
                Text = tl.GetDisplayName(),
                CssClass = tl.GetCssClass()
            })
            .ToList();
    }

    /// <summary>
    /// Get referral source options
    /// </summary>
    private List<SelectOption> GetReferralSourceOptions()
    {
        return new List<SelectOption>
        {
            new() { Value = "Google Search", Text = "Google Search" },
            new() { Value = "Social Media", Text = "Social Media" },
            new() { Value = "Referral", Text = "Referral from Friend/Colleague" },
            new() { Value = "LinkedIn", Text = "LinkedIn" },
            new() { Value = "YouTube", Text = "YouTube" },
            new() { Value = "Instagram", Text = "Instagram" },
            new() { Value = "Facebook", Text = "Facebook" },
            new() { Value = "Twitter", Text = "Twitter" },
            new() { Value = "Portfolio Website", Text = "Another Portfolio Site" },
            new() { Value = "Event/Conference", Text = "Event or Conference" },
            new() { Value = "Advertisement", Text = "Advertisement" },
            new() { Value = "Other", Text = "Other" }
        };
    }

    /// <summary>
    /// Get project type group for organization
    /// </summary>
    private string GetProjectTypeGroup(ProjectType projectType) => projectType switch
    {
        ProjectType.VideoProduction or
        ProjectType.VideoEditing or
        ProjectType.ColorGrading or
        ProjectType.MotionGraphics or
        ProjectType.LiveStreaming => "Video Services",

        ProjectType.BrandIdentity or
        ProjectType.WebDesign or
        ProjectType.PrintDesign => "Design Services",

        ProjectType.WebDevelopment or
        ProjectType.MobileApp or
        ProjectType.DesktopApp => "Development Services",

        ProjectType.SocialMedia or
        ProjectType.DigitalMarketing or
        ProjectType.ContentStrategy => "Marketing Services",

        _ => "Other Services"
    };

    /// <summary>
    /// Extract UTM parameters from request
    /// </summary>
    private UtmParametersDto? ExtractUtmParameters()
    {
        var query = ViewContext.HttpContext.Request.Query;

        if (query.ContainsKey("utm_source") || query.ContainsKey("utm_medium") || query.ContainsKey("utm_campaign"))
        {
            return new UtmParametersDto
            {
                Source = query["utm_source"].FirstOrDefault() ?? "",
                Medium = query["utm_medium"].FirstOrDefault() ?? "",
                Campaign = query["utm_campaign"].FirstOrDefault() ?? "",
                Term = query["utm_term"].FirstOrDefault() ?? "",
                Content = query["utm_content"].FirstOrDefault() ?? ""
            };
        }

        return null;
    }

    /// <summary>
    /// Set visitor information from request context
    /// </summary>
    private void SetVisitorInformation(CreateContactRequestDto contactRequest)
    {
        var httpContext = ViewContext.HttpContext;

        contactRequest.IpAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "";
        contactRequest.UserAgent = httpContext.Request.Headers.UserAgent.FirstOrDefault() ?? "";
        contactRequest.Referrer = httpContext.Request.Headers.Referer.FirstOrDefault() ?? "";
    }

    /// <summary>
    /// Get anti-forgery token for form security
    /// </summary>
    private string GetAntiForgeryToken()
    {
        // This would typically be handled by the anti-forgery token helper
        // For now, return a placeholder
        return ViewContext.HttpContext.TraceIdentifier;
    }
}

/// <summary>
/// Configuration for contact form display and behavior
/// </summary>
public class ContactFormConfiguration
{
    public string FormType { get; set; } = "default";
    public string Title { get; set; } = "Contact Us";
    public string Description { get; set; } = "";
    public string SubmitText { get; set; } = "Send Message";
    public string CssClass { get; set; } = "";
    public bool ShowProgressBar { get; set; } = true;
    public bool ShowCharacterCounter { get; set; } = true;
    public bool EnableFileUploads { get; set; } = false;
    public bool RequirePhoneNumber { get; set; } = false;
    public bool RequireCompanyName { get; set; } = false;
    public bool ShowBudgetField { get; set; } = true;
    public bool ShowTimelineField { get; set; } = true;
    public bool ShowReferralSource { get; set; } = true;
    public ContactFormFields VisibleFields { get; set; } = new();
}

/// <summary>
/// Defines which fields are visible in the form
/// </summary>
public class ContactFormFields
{
    public bool Name { get; set; } = true;
    public bool Email { get; set; } = true;
    public bool Phone { get; set; } = false;
    public bool Company { get; set; } = false;
    public bool JobTitle { get; set; } = false;
    public bool ProjectType { get; set; } = true;
    public bool Budget { get; set; } = false;
    public bool Timeline { get; set; } = false;
    public bool Subject { get; set; } = true;
    public bool Message { get; set; } = true;
    public bool ReferralSource { get; set; } = false;
    public bool Newsletter { get; set; } = false;
    public bool Marketing { get; set; } = false;
}

/// <summary>
/// Select option for dropdowns
/// </summary>
public class SelectOption
{
    public string Value { get; set; } = "";
    public string Text { get; set; } = "";
    public string Group { get; set; } = "";
    public string CssClass { get; set; } = "";
    public bool Selected { get; set; } = false;
    public bool Disabled { get; set; } = false;
}

/// <summary>
/// ViewModel for contact form component
/// </summary>
public class ContactFormViewModel
{
    public string FormType { get; set; } = "default";
    public string Source { get; set; } = "";
    public string FormId { get; set; } = "";
    public CreateContactRequestDto ContactRequest { get; set; } = new();
    public ContactFormConfiguration Configuration { get; set; } = new();
    public List<SelectOption> ProjectTypes { get; set; } = new();
    public List<SelectOption> BudgetRanges { get; set; } = new();
    public List<SelectOption> Timelines { get; set; } = new();
    public List<SelectOption> ReferralSources { get; set; } = new();
    public bool EnableAnalytics { get; set; } = true;
    public string AntiForgeryToken { get; set; } = "";
    public Dictionary<string, string> ValidationErrors { get; set; } = new();
    public bool IsSubmitted { get; set; } = false;
    public bool IsSuccess { get; set; } = false;
    public string SuccessMessage { get; set; } = "";
    public string ErrorMessage { get; set; } = "";
}