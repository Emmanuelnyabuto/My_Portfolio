using Microsoft.AspNetCore.Mvc.RazorPages;
using PortfolioSite.Data.Repositories.Interfaces;
using PortfolioSite.Models.Entities;
using PortfolioSite.Models.Enums;

namespace PortfolioSite.Pages;

public class ServicesModel : PageModel
{
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<ServicesModel> _logger;

    /// <summary>
    /// Service categories with their offerings
    /// </summary>
    public List<ServiceCategory> ServiceCategories { get; set; } = new();

    /// <summary>
    /// Pricing tiers for packaged services
    /// </summary>
    public List<PricingTier> PricingTiers { get; set; } = new();

    /// <summary>
    /// Service statistics for credibility
    /// </summary>
    public ServiceStats Stats { get; set; } = new();

    /// <summary>
    /// Current availability status
    /// </summary>
    public string AvailabilityStatus { get; set; } = "Currently available for new projects";

    public ServicesModel(
        IProjectRepository projectRepository,
        ILogger<ServicesModel> logger)
    {
        _projectRepository = projectRepository;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        try
        {
            await LoadServiceCategoriesAsync();
            await LoadPricingTiersAsync();
            await LoadServiceStatsAsync();
            LoadAvailabilityStatus();

            _logger.LogInformation("Services page loaded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading services page");

            // Initialize with empty data to prevent page errors
            ServiceCategories = new List<ServiceCategory>();
            PricingTiers = new List<PricingTier>();
            Stats = new ServiceStats();
        }
    }

    #region Private Methods

    /// <summary>
    /// Loads service categories with example projects
    /// </summary>
    private async Task LoadServiceCategoriesAsync()
    {
        ServiceCategories = new List<ServiceCategory>
        {
            new ServiceCategory
            {
                Title = "Video & Film Production",
                Description = "Complete video production services from concept to final delivery, specializing in corporate videos, commercials, and brand storytelling.",
                Services = new List<ServiceOffering>
                {
                    new ServiceOffering
                    {
                        Title = "Video Production",
                        Description = "Full-service video production including pre-production planning, filming, and post-production editing.",
                        Features = new List<string>
                        {
                            "Pre-production consultation and planning",
                            "Professional filming with high-end equipment",
                            "Complete post-production editing",
                            "Color correction and audio mixing",
                            "Multiple format delivery (web, social, broadcast)"
                        },
                        StartingPrice = "$2,500",
                        Slug = "video-production",
                        IconSvg = GetVideoProductionIcon()
                    },
                    new ServiceOffering
                    {
                        Title = "Color Grading",
                        Description = "Professional color grading and correction to enhance the visual impact and consistency of your video content.",
                        Features = new List<string>
                        {
                            "Professional color correction",
                            "Creative color grading and look development",
                            "Consistency across multiple clips",
                            "HDR and broadcast-safe delivery",
                            "DaVinci Resolve workflow"
                        },
                        StartingPrice = "$150",
                        Slug = "color-grading",
                        IconSvg = GetColorGradingIcon()
                    },
                    new ServiceOffering
                    {
                        Title = "Live Streaming",
                        Description = "Professional live streaming setup and management for events, webinars, and broadcasts.",
                        Features = new List<string>
                        {
                            "Multi-camera live streaming setup",
                            "Professional audio and video switching",
                            "Real-time graphics and overlays",
                            "Stream to multiple platforms simultaneously",
                            "Technical support and monitoring"
                        },
                        StartingPrice = "$800",
                        Slug = "live-streaming",
                        IconSvg = GetLiveStreamingIcon()
                    }
                },
                ExampleProjects = await GetProjectsByCategory(Models.Enums.ServiceCategory.VideoFilm)
            },

            new ServiceCategory
            {
                Title = "Design & Branding",
                Description = "Comprehensive visual identity and design solutions that communicate your brand message effectively across all touchpoints.",
                Services = new List<ServiceOffering>
                {
                    new ServiceOffering
                    {
                        Title = "Brand Identity Design",
                        Description = "Complete brand identity development including logo design, color palette, typography, and brand guidelines.",
                        Features = new List<string>
                        {
                            "Logo design and variations",
                            "Color palette and typography selection",
                            "Brand guidelines and style guide",
                            "Business card and letterhead design",
                            "Brand application examples"
                        },
                        StartingPrice = "$1,500",
                        Slug = "brand-identity",
                        IconSvg = GetBrandIdentityIcon()
                    },
                    new ServiceOffering
                    {
                        Title = "Web Design",
                        Description = "Modern, responsive web design that combines aesthetics with user experience and conversion optimization.",
                        Features = new List<string>
                        {
                            "Custom responsive web design",
                            "User experience (UX) optimization",
                            "Mobile-first design approach",
                            "Conversion-focused layouts",
                            "Design system and style guide"
                        },
                        StartingPrice = "$2,000",
                        Slug = "web-design",
                        IconSvg = GetWebDesignIcon()
                    },
                    new ServiceOffering
                    {
                        Title = "Print Design",
                        Description = "Professional print design for marketing materials, publications, and branded collateral.",
                        Features = new List<string>
                        {
                            "Brochures and flyers",
                            "Annual reports and publications",
                            "Packaging and label design",
                            "Trade show and event materials",
                            "Print-ready file preparation"
                        },
                        StartingPrice = "$300",
                        Slug = "print-design",
                        IconSvg = GetPrintDesignIcon()
                    }
                },
                ExampleProjects = await GetProjectsByCategory(Models.Enums.ServiceCategory.DesignBranding)
            },

            new ServiceCategory
            {
                Title = "Web Development",
                Description = "Custom web applications and websites built with modern technologies, focusing on performance, security, and scalability.",
                Services = new List<ServiceOffering>
                {
                    new ServiceOffering
                    {
                        Title = "Custom Web Development",
                        Description = "Full-stack web development using modern frameworks and technologies tailored to your specific needs.",
                        Features = new List<string>
                        {
                            "Custom web application development",
                            "Responsive and mobile-optimized",
                            "Database design and integration",
                            "API development and integration",
                            "Performance optimization and SEO"
                        },
                        StartingPrice = "$3,500",
                        Slug = "web-development",
                        IconSvg = GetWebDevelopmentIcon()
                    },
                    new ServiceOffering
                    {
                        Title = "E-commerce Solutions",
                        Description = "Complete e-commerce platforms with payment processing, inventory management, and customer analytics.",
                        Features = new List<string>
                        {
                            "Custom e-commerce platform development",
                            "Payment gateway integration",
                            "Inventory and order management",
                            "Customer account and analytics",
                            "Mobile commerce optimization"
                        },
                        StartingPrice = "$5,000",
                        Slug = "ecommerce-development",
                        IconSvg = GetEcommerceIcon()
                    },
                    new ServiceOffering
                    {
                        Title = "Automation & Integration",
                        Description = "Business process automation and third-party system integrations to improve efficiency and productivity.",
                        Features = new List<string>
                        {
                            "Workflow automation solutions",
                            "API integrations and webhooks",
                            "Database synchronization",
                            "Custom reporting and analytics",
                            "System optimization and monitoring"
                        },
                        StartingPrice = "$1,200",
                        Slug = "automation-integration",
                        IconSvg = GetAutomationIcon()
                    }
                },
                ExampleProjects = await GetProjectsByCategory(Models.Enums.ServiceCategory.WebDevelopment)
            }
        };
    }

    /// <summary>
    /// Loads pricing tier packages
    /// </summary>
    private async Task LoadPricingTiersAsync()
    {
        PricingTiers = new List<PricingTier>
        {
            new PricingTier
            {
                Name = "Starter",
                Description = "Perfect for small businesses and startups getting started",
                Price = "$1,500",
                PriceUnit = "project",
                Features = new List<string>
                {
                    "Single service (video OR design OR basic website)",
                    "2 rounds of revisions included",
                    "Standard delivery timeline",
                    "Email support during project",
                    "Final files in standard formats"
                },
                CtaText = "Get Started",
                Slug = "starter",
                IsPopular = false
            },
            new PricingTier
            {
                Name = "Professional",
                Description = "Comprehensive solution for established businesses",
                Price = "$3,500",
                PriceUnit = "project",
                Features = new List<string>
                {
                    "Multi-service package (2-3 services combined)",
                    "3 rounds of revisions included",
                    "Priority support and communication",
                    "Rush delivery available",
                    "Source files and project documentation",
                    "3 months of minor updates included"
                },
                CtaText = "Most Popular",
                Slug = "professional",
                IsPopular = true
            },
            new PricingTier
            {
                Name = "Enterprise",
                Description = "Complete solution for large organizations and ongoing partnerships",
                Price = "$7,500",
                PriceUnit = "project",
                Features = new List<string>
                {
                    "Comprehensive multi-service solution",
                    "Unlimited revisions during development",
                    "Dedicated project manager",
                    "24/7 priority support",
                    "Complete source files and documentation",
                    "6 months of maintenance and updates",
                    "Training and knowledge transfer"
                },
                CtaText = "Contact Sales",
                Slug = "enterprise",
                IsPopular = false,
                Note = "Custom pricing available for long-term partnerships"
            }
        };
    }

    /// <summary>
    /// Loads service statistics from project data
    /// </summary>
    private async Task LoadServiceStatsAsync()
    {
        try
        {
            var statistics = await _projectRepository.GetStatisticsAsync();
            var allProjects = await _projectRepository.GetAllAsync();

            Stats = new ServiceStats
            {
                ProjectsCompleted = statistics.PublishedProjects,
                SatisfiedClients = allProjects.Select(p => p.Client.Id).Distinct().Count(),
                YearsExperience = CalculateYearsExperience(allProjects.ToList())
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading service statistics");
            Stats = new ServiceStats
            {
                ProjectsCompleted = 50,
                SatisfiedClients = 25,
                YearsExperience = 5
            };
        }
    }

    /// <summary>
    /// Sets availability status based on current capacity
    /// </summary>
    private void LoadAvailabilityStatus()
    {
        // This could be configurable or based on current project load
        // For now, using a simple static status
        var currentDate = DateTime.Now;
        var dayOfWeek = currentDate.DayOfWeek;

        if (dayOfWeek == DayOfWeek.Saturday || dayOfWeek == DayOfWeek.Sunday)
        {
            AvailabilityStatus = "Available Monday - inquiries answered within 24 hours";
        }
        else
        {
            AvailabilityStatus = "Currently available for new projects";
        }
    }

    /// <summary>
    /// Gets example projects for a service category
    /// </summary>
    private async Task<List<Project>> GetProjectsByCategory(Models.Enums.ServiceCategory category)
    {
        try
        {
            var projects = await _projectRepository.GetByCategoryAsync(category);
            return projects
                .Where(p => p.IsFeatured && p.IsPublished)
                .OrderByDescending(p => p.CompletionDate ?? p.StartDate)
                .Take(3)
                .ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading projects for category: {Category}", category);
            return new List<Project>();
        }
    }

    /// <summary>
    /// Calculates years of experience based on project dates
    /// </summary>
    private int CalculateYearsExperience(List<Project> projects)
    {
        if (!projects.Any()) return 5; // Default fallback

        var earliestProject = projects.Min(p => p.StartDate);
        var yearsActive = Math.Max(1, (int)Math.Ceiling((DateTime.Now - earliestProject).TotalDays / 365.25));

        return yearsActive;
    }

    #endregion

    #region Icon SVG Methods

    private string GetVideoProductionIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M15 10l4.553-2.276A1 1 0 0121 8.618v6.764a1 1 0 01-1.447.894L15 14M5 18h8a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z"" />
                </svg>";
    }

    private string GetColorGradingIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M7 4V2a1 1 0 011-1h8a1 1 0 011 1v2m-9 0h10m-9 0a2 2 0 00-2 2v14a2 2 0 002 2h10a2 2 0 002-2V6a2 2 0 00-2-2M7 4h10"" />
                </svg>";
    }

    private string GetLiveStreamingIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M15.232 5.232l3.536 3.536m-2.036-5.036a2.5 2.5 0 113.536 3.536L6.5 21.036H3v-3.572L16.732 3.732z"" />
                </svg>";
    }

    private string GetBrandIdentityIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M9.663 17h4.673M12 3v1m6.364 1.636l-.707.707M21 12h-1M4 12H3m3.343-5.657l-.707-.707m2.828 9.9a5 5 0 117.072 0l-.548.547A3.374 3.374 0 0014 18.469V19a2 2 0 11-4 0v-.531c0-.895-.356-1.754-.988-2.386l-.548-.547z"" />
                </svg>";
    }

    private string GetWebDesignIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"" />
                </svg>";
    }

    private string GetPrintDesignIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M17 17h2a2 2 0 002-2v-4a2 2 0 00-2-2H5a2 2 0 00-2 2v4a2 2 0 002 2h2m2 4h6a2 2 0 002-2v-4a2 2 0 00-2-2H9a2 2 0 00-2 2v4a2 2 0 002 2zm8-12V5a2 2 0 00-2-2H9a2 2 0 00-2 2v4h10z"" />
                </svg>";
    }

    private string GetWebDevelopmentIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M10 20l4-16m4 4l4 4-4 4M6 16l-4-4 4-4"" />
                </svg>";
    }

    private string GetEcommerceIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M16 11V7a4 4 0 00-8 0v4M5 9h14l1 12H4L5 9z"" />
                </svg>";
    }

    private string GetAutomationIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600 group-hover:text-white transition-colors"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z"" />
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M15 12a3 3 0 11-6 0 3 3 0 016 0z"" />
                </svg>";
    }

    #endregion
}

#region Supporting Classes

public class ServiceCategory
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<ServiceOffering> Services { get; set; } = new();
    public List<Project> ExampleProjects { get; set; } = new();
}

public class ServiceOffering
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Features { get; set; } = new();
    public string StartingPrice { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    public string IconSvg { get; set; } = string.Empty;
}

public class PricingTier
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string PriceUnit { get; set; } = string.Empty;
    public List<string> Features { get; set; } = new();
    public string CtaText { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsPopular { get; set; }
    public string Note { get; set; } = string.Empty;
}

public class ServiceStats
{
    public int ProjectsCompleted { get; set; }
    public int SatisfiedClients { get; set; }
    public int YearsExperience { get; set; }
}

#endregion