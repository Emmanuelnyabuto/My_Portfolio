using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PortfolioSite.Configuration;
using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;
using PortfolioSite.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PortfolioSite.Pages.Shared.Components.Navigation;

/// <summary>
/// View component for site navigation
/// </summary>
public class NavigationViewComponent : ViewComponent
{
    private readonly IProjectService _projectService;
    private readonly ILogger<NavigationViewComponent> _logger;
    private readonly IConfiguration _configuration;
    private readonly SeoOptions _seoOptions;

    public NavigationViewComponent(
        IProjectService projectService,
        ILogger<NavigationViewComponent> logger,
        IConfiguration configuration,
        IOptions<SeoOptions> seoOptions)
    {
        _projectService = projectService;
        _logger = logger;
        _configuration = configuration;
        _seoOptions = seoOptions.Value;
    }

    /// <summary>
    /// Invoke the navigation component
    /// </summary>
    /// <param name="navigationType">Type of navigation (main, footer, mobile, breadcrumb)</param>
    /// <param name="currentPage">Current page identifier</param>
    /// <param name="showLogo">Whether to show the logo</param>
    /// <param name="showCta">Whether to show call-to-action button</param>
    /// <param name="ctaText">Custom CTA button text</param>
    /// <param name="ctaUrl">Custom CTA button URL</param>
    /// <param name="enableAnalytics">Whether to enable click tracking</param>
    /// <param name="stickyBehavior">Sticky navigation behavior (none, always, scroll)</param>
    /// <param name="theme">Navigation theme (light, dark, auto)</param>
    /// <param name="cssClass">Additional CSS classes</param>
    /// <returns>Navigation view</returns>
    public async Task<IViewComponentResult> InvokeAsync(
        string navigationType = "main",
        string currentPage = "",
        bool showLogo = true,
        bool showCta = true,
        string ctaText = "Let's Work Together",
        string ctaUrl = "/Contact",
        bool enableAnalytics = true,
        string stickyBehavior = "scroll",
        string theme = "auto",
        string cssClass = "")
    {
        try
        {
            var navigationItems = await BuildNavigationItems(navigationType);
            var currentPageInfo = DetermineCurrentPage(currentPage);

            var viewModel = new NavigationViewModel
            {
                NavigationType = navigationType,
                NavigationItems = navigationItems,
                CurrentPage = currentPageInfo,
                Configuration = BuildNavigationConfiguration(navigationType, showLogo, showCta, ctaText, ctaUrl, stickyBehavior, theme, cssClass),
                BrandInfo = BuildBrandInfo(),
                ProjectCategories = await GetProjectCategories(),
                EnableAnalytics = enableAnalytics,
                ComponentId = $"navigation-{navigationType}-{Guid.NewGuid():N[..8]}"
            };

            // Add breadcrumb support
            if (navigationType == "breadcrumb")
            {
                viewModel.Breadcrumbs = BuildBreadcrumbs(currentPageInfo);
            }

            // Add mobile menu support
            if (navigationType == "main" || navigationType == "mobile")
            {
                viewModel.MobileMenuItems = BuildMobileMenuItems();
            }

            _logger.LogDebug("Navigation component invoked: Type={NavigationType}, CurrentPage={CurrentPage}",
                navigationType, currentPageInfo.PageName);

            return View(GetViewName(navigationType), viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error invoking Navigation component: Type={NavigationType}", navigationType);

            // Return minimal fallback navigation
            var fallbackModel = new NavigationViewModel
            {
                NavigationType = "error",
                NavigationItems = GetFallbackNavigationItems(),
                Configuration = new NavigationConfiguration { ErrorMessage = "Navigation temporarily unavailable" },
                BrandInfo = BuildBrandInfo()
            };

            return View("Error", fallbackModel);
        }
    }

    /// <summary>
    /// Build navigation items based on type
    /// </summary>
    private async Task<List<NavigationItem>> BuildNavigationItems(string navigationType)
    {
        var items = new List<NavigationItem>();

        switch (navigationType.ToLower())
        {
            case "main":
            case "mobile":
                items = await BuildMainNavigationItems();
                break;
            case "footer":
                items = BuildFooterNavigationItems();
                break;
            case "breadcrumb":
                // Breadcrumbs are built separately
                break;
            case "sidebar":
                items = await BuildSidebarNavigationItems();
                break;
            default:
                items = await BuildMainNavigationItems();
                break;
        }

        return items;
    }

    /// <summary>
    /// Build main navigation items
    /// </summary>
    private async Task<List<NavigationItem>> BuildMainNavigationItems()
    {
        var items = new List<NavigationItem>
        {
            new NavigationItem
            {
                Title = "Home",
                Url = "/",
                Icon = "fas fa-home",
                IsActive = false,
                Order = 1,
                Description = "Homepage"
            },
            new NavigationItem
            {
                Title = "Work",
                Url = "/Work",
                Icon = "fas fa-briefcase",
                IsActive = false,
                Order = 2,
                Description = "Portfolio and case studies",
                HasSubmenu = true,
                Submenu = await BuildWorkSubmenu()
            },
            new NavigationItem
            {
                Title = "Services",
                Url = "/Services",
                Icon = "fas fa-cogs",
                IsActive = false,
                Order = 3,
                Description = "Services we offer"
            },
            new NavigationItem
            {
                Title = "About",
                Url = "/About",
                Icon = "fas fa-user",
                IsActive = false,
                Order = 4,
                Description = "About us and our story"
            },
            new NavigationItem
            {
                Title = "Contact",
                Url = "/Contact",
                Icon = "fas fa-envelope",
                IsActive = false,
                Order = 5,
                Description = "Get in touch",
                IsCta = true
            }
        };

        return items.OrderBy(i => i.Order).ToList();
    }

    /// <summary>
    /// Build work submenu items
    /// </summary>
    private async Task<List<NavigationItem>> BuildWorkSubmenu()
    {
        var submenuItems = new List<NavigationItem>
        {
            new NavigationItem
            {
                Title = "All Projects",
                Url = "/Work",
                Icon = "fas fa-th",
                Description = "View all projects"
            }
        };

        try
        {
            var projectTypes = await _projectService.GetProjectTypesWithCountsAsync();

            foreach (var type in projectTypes.Where(pt => pt.Value > 0).Take(6))
            {
                submenuItems.Add(new NavigationItem
                {
                    Title = type.Key.GetDisplayName(),
                    Url = $"/Work?type={type.Key}",
                    Icon = GetProjectTypeIcon(type.Key),
                    Description = $"{type.Value} projects",
                    Badge = type.Value.ToString()
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load project types for navigation submenu");
        }

        return submenuItems;
    }

    /// <summary>
    /// Build footer navigation items
    /// </summary>
    private List<NavigationItem> BuildFooterNavigationItems()
    {
        return new List<NavigationItem>
        {
            new NavigationItem { Title = "Home", Url = "/", Order = 1 },
            new NavigationItem { Title = "Work", Url = "/Work", Order = 2 },
            new NavigationItem { Title = "Services", Url = "/Services", Order = 3 },
            new NavigationItem { Title = "About", Url = "/About", Order = 4 },
            new NavigationItem { Title = "Contact", Url = "/Contact", Order = 5 },
            new NavigationItem { Title = "Privacy Policy", Url = "/Privacy", Order = 6 },
            new NavigationItem { Title = "Terms", Url = "/Terms", Order = 7, IsExternal = false }
        };
    }

    /// <summary>
    /// Build sidebar navigation items
    /// </summary>
    private async Task<List<NavigationItem>> BuildSidebarNavigationItems()
    {
        var items = await BuildMainNavigationItems();

        // Add additional sidebar-specific items
        items.AddRange(new List<NavigationItem>
        {
            new NavigationItem
            {
                Title = "Blog",
                Url = "/Blog",
                Icon = "fas fa-blog",
                Order = 10,
                IsVisible = _configuration.GetValue<bool>("Features:EnableBlogSection", false)
            },
            new NavigationItem
            {
                Title = "Resources",
                Url = "/Resources",
                Icon = "fas fa-download",
                Order = 11
            }
        });

        return items.Where(i => i.IsVisible).OrderBy(i => i.Order).ToList();
    }

    /// <summary>
    /// Build mobile menu items
    /// </summary>
    private List<NavigationItem> BuildMobileMenuItems()
    {
        return new List<NavigationItem>
        {
            new NavigationItem
            {
                Title = "Call Now",
                Url = "tel:+254700000000",
                Icon = "fas fa-phone",
                IsExternal = true,
                CssClass = "mobile-action-call"
            },
            new NavigationItem
            {
                Title = "Email",
                Url = "mailto:hello@yoursite.com",
                Icon = "fas fa-envelope",
                IsExternal = true,
                CssClass = "mobile-action-email"
            },
            new NavigationItem
            {
                Title = "WhatsApp",
                Url = "https://wa.me/254700000000",
                Icon = "fab fa-whatsapp",
                IsExternal = true,
                CssClass = "mobile-action-whatsapp"
            }
        };
    }

    /// <summary>
    /// Determine current page information
    /// </summary>
    private CurrentPageInfo DetermineCurrentPage(string currentPage)
    {
        var routeData = ViewContext.RouteData.Values;
        var requestPath = ViewContext.HttpContext.Request.Path.Value?.ToLower() ?? "";

        // Use provided currentPage or detect from route
        var pageName = !string.IsNullOrEmpty(currentPage) ? currentPage :
                      routeData["page"]?.ToString() ??
                      DeterminePageFromPath(requestPath);

        return new CurrentPageInfo
        {
            PageName = pageName,
            PageTitle = GetPageTitle(pageName),
            PageUrl = requestPath,
            RouteData = routeData.ToDictionary(kvp => kvp.Key, kvp => kvp.Value?.ToString() ?? "")
        };
    }

    /// <summary>
    /// Build breadcrumbs for current page
    /// </summary>
    private List<BreadcrumbItem> BuildBreadcrumbs(CurrentPageInfo currentPage)
    {
        var breadcrumbs = new List<BreadcrumbItem>
        {
            new BreadcrumbItem { Title = "Home", Url = "/", IsActive = false }
        };

        var path = currentPage.PageUrl.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var urlBuilder = "";

        foreach (var segment in path)
        {
            urlBuilder += "/" + segment;
            var isLast = segment == path.Last();

            breadcrumbs.Add(new BreadcrumbItem
            {
                Title = GetBreadcrumbTitle(segment, currentPage),
                Url = isLast ? "" : urlBuilder,
                IsActive = isLast
            });
        }

        return breadcrumbs;
    }

    /// <summary>
    /// Build navigation configuration
    /// </summary>
    private NavigationConfiguration BuildNavigationConfiguration(
        string navigationType,
        bool showLogo,
        bool showCta,
        string ctaText,
        string ctaUrl,
        string stickyBehavior,
        string theme,
        string cssClass)
    {
        return new NavigationConfiguration
        {
            NavigationType = navigationType,
            ShowLogo = showLogo,
            ShowCta = showCta,
            CtaText = ctaText,
            CtaUrl = ctaUrl,
            StickyBehavior = stickyBehavior,
            Theme = theme,
            CssClass = cssClass,
            EnableSearch = _configuration.GetValue<bool>("Features:EnableAdvancedSearch", true),
            EnableMobileMenu = true,
            EnableKeyboardShortcuts = true,
            ShowAvailabilityStatus = _configuration.GetValue<bool>("Customization:Layout:ShowAvailabilityStatus", true)
        };
    }

    /// <summary>
    /// Build brand information
    /// </summary>
    private BrandInfo BuildBrandInfo()
    {
        return new BrandInfo
        {
            SiteName = _seoOptions.SiteTitle,
            LogoUrl = "/images/brand/logo.svg",
            LogoAlt = $"{_seoOptions.AuthorName} Logo",
            HomeUrl = "/",
            Tagline = "Creative Professional",
            AuthorName = _seoOptions.AuthorName
        };
    }

    /// <summary>
    /// Get project categories for navigation
    /// </summary>
    private async Task<List<ProjectCategoryInfo>> GetProjectCategories()
    {
        try
        {
            var projectTypes = await _projectService.GetProjectTypesWithCountsAsync();
            return projectTypes.Select(pt => new ProjectCategoryInfo
            {
                Name = pt.Key.GetDisplayName(),
                Slug = pt.Key.ToString(),
                Count = pt.Value,
                Icon = GetProjectTypeIcon(pt.Key),
                Url = $"/Work?type={pt.Key}"
            }).ToList();
        }
        catch
        {
            return new List<ProjectCategoryInfo>();
        }
    }

    /// <summary>
    /// Get fallback navigation items for error state
    /// </summary>
    private List<NavigationItem> GetFallbackNavigationItems()
    {
        return new List<NavigationItem>
        {
            new NavigationItem { Title = "Home", Url = "/", Order = 1 },
            new NavigationItem { Title = "Work", Url = "/Work", Order = 2 },
            new NavigationItem { Title = "Contact", Url = "/Contact", Order = 3 }
        };
    }

    /// <summary>
    /// Helper methods
    /// </summary>
    private string GetViewName(string navigationType) => navigationType.ToLower() switch
    {
        "main" => "Default",
        "footer" => "Footer",
        "mobile" => "Mobile",
        "breadcrumb" => "Breadcrumb",
        "sidebar" => "Sidebar",
        "error" => "Error",
        _ => "Default"
    };

    private string DeterminePageFromPath(string path) => path switch
    {
        "/" => "Home",
        "/work" => "Work",
        "/services" => "Services",
        "/about" => "About",
        "/contact" => "Contact",
        _ when path.StartsWith("/work/") => "WorkDetail",
        _ => "Unknown"
    };

    private string GetPageTitle(string pageName) => pageName switch
    {
        "Home" => "Home",
        "Work" => "Portfolio",
        "WorkDetail" => "Project Details",
        "Services" => "Services",
        "About" => "About",
        "Contact" => "Contact",
        _ => pageName
    };

    private string GetBreadcrumbTitle(string segment, CurrentPageInfo currentPage) => segment.ToLower() switch
    {
        "work" => "Portfolio",
        "services" => "Services",
        "about" => "About",
        "contact" => "Contact",
        _ => segment.Replace("-", " ").Replace("_", " ")
    };

    private string GetProjectTypeIcon(ProjectType projectType) => projectType switch
    {
        ProjectType.VideoProduction => "fas fa-video",
        ProjectType.VideoEditing => "fas fa-cut",
        ProjectType.ColorGrading => "fas fa-palette",
        ProjectType.MotionGraphics => "fas fa-play-circle",
        ProjectType.BrandIdentity => "fas fa-paint-brush",
        ProjectType.WebDesign => "fas fa-desktop",
        ProjectType.WebDevelopment => "fas fa-code",
        ProjectType.MobileApp => "fas fa-mobile-alt",
        ProjectType.PrintDesign => "fas fa-print",
        ProjectType.SocialMedia => "fas fa-share-alt",
        ProjectType.DigitalMarketing => "fas fa-bullhorn",
        ProjectType.ContentStrategy => "fas fa-lightbulb",
        _ => "fas fa-folder"
    };
}