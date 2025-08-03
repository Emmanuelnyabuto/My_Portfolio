using FluentValidation;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using PortfolioSite.Configuration;
using PortfolioSite.Data.Repositories;
using PortfolioSite.Data.Repositories.Interfaces;
using PortfolioSite.Filters;
using PortfolioSite.Services;
using PortfolioSite.Services.Interfaces;
using PortfolioSite.Validators;
using System.IO.Compression;

namespace PortfolioSite.Extensions
{
    /// <summary>
    /// Extension methods for IServiceCollection to configure application services
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds and configures all application services
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="configuration">The configuration</param>
        /// <returns>The service collection for chaining</returns>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Configure application settings
            services.ConfigureAppSettings(configuration);

            // Add repositories
            services.AddRepositories();

            // Add business services
            services.AddBusinessServices();

            // Add validation services
            services.AddValidationServices();

            // Add caching services
            services.AddCachingServices(configuration);

            // Add compression services
            services.AddCompressionServices(configuration);

            // Add security services
            services.AddSecurityServices(configuration);

            // Add email services
            services.AddEmailServices(configuration);

            // Add background services
            services.AddBackgroundServices();

            return services;
        }

        /// <summary>
        /// Configures application settings from configuration
        /// </summary>
        private static IServiceCollection ConfigureAppSettings(this IServiceCollection services, IConfiguration configuration)
        {
            // Bind main app settings
            services.Configure<AppSettings>(configuration.GetSection("AppSettings"));

            // Bind individual settings sections for easier injection
            services.Configure<EmailOptions>(configuration.GetSection("AppSettings:Email"));
            services.Configure<SeoOptions>(configuration.GetSection("AppSettings:Seo"));
            services.Configure<SecurityConfig>(configuration.GetSection("AppSettings:Security"));
            services.Configure<PerformanceConfig>(configuration.GetSection("AppSettings:Performance"));
            services.Configure<ContactConfig>(configuration.GetSection("AppSettings:Contact"));
            services.Configure<AnalyticsConfig>(configuration.GetSection("AppSettings:Analytics"));

            return services;
        }

        /// <summary>
        /// Adds repository services
        /// </summary>
        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<ITestimonialRepository, TestimonialRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();

            return services;
        }

        /// <summary>
        /// Adds business service layer
        /// </summary>
        private static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<ITestimonialService, TestimonialService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ISeoService, SeoService>();
            services.AddScoped<IFileService, FileService>();

            return services;
        }

        /// <summary>
        /// Adds validation services using FluentValidation
        /// </summary>
        private static IServiceCollection AddValidationServices(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<ContactRequestValidator>();
            services.AddScoped<IValidator<Models.Entities.ContactRequest>, ContactRequestValidator>();
            services.AddScoped<IValidator<Models.Entities.Project>, ProjectValidator>();

            return services;
        }

        /// <summary>
        /// Configures caching services
        /// </summary>
        private static IServiceCollection AddCachingServices(this IServiceCollection services, IConfiguration configuration)
        {
            var performanceConfig = configuration.GetSection("AppSettings:Performance:Caching").Get<CachingConfig>();

            if (performanceConfig?.Enabled == true)
            {
                services.AddMemoryCache(options =>
                {
                    options.SizeLimit = performanceConfig.MemoryCacheSizeLimitMB * 1024 * 1024; // Convert MB to bytes
                });

                // Add response caching
                if (performanceConfig.EnableResponseCaching)
                {
                    services.AddResponseCaching(options =>
                    {
                        options.MaximumBodySize = 64 * 1024; // 64KB
                        options.UseCaseSensitivePaths = false;
                    });
                }
            }

            return services;
        }

        /// <summary>
        /// Configures response compression
        /// </summary>
        private static IServiceCollection AddCompressionServices(this IServiceCollection services, IConfiguration configuration)
        {
            var compressionConfig = configuration.GetSection("AppSettings:Performance:Compression").Get<CompressionConfig>();

            if (compressionConfig?.Enabled == true)
            {
                services.AddResponseCompression(options =>
                {
                    options.EnableForHttps = true;
                    options.Providers.Add<BrotliCompressionProvider>();
                    options.Providers.Add<GzipCompressionProvider>();

                    // Add MIME types from configuration
                    if (compressionConfig.MimeTypes?.Any() == true)
                    {
                        options.MimeTypes = compressionConfig.MimeTypes;
                    }
                });

                services.Configure<BrotliCompressionProviderOptions>(options =>
                {
                    options.Level = GetCompressionLevel(compressionConfig.Level);
                });

                services.Configure<GzipCompressionProviderOptions>(options =>
                {
                    options.Level = GetCompressionLevel(compressionConfig.Level);
                });
            }

            return services;
        }

        /// <summary>
        /// Adds security-related services
        /// </summary>
        private static IServiceCollection AddSecurityServices(this IServiceCollection services, IConfiguration configuration)
        {
            var securityConfig = configuration.GetSection("AppSettings:Security").Get<SecurityConfig>();

            if (securityConfig != null)
            {
                // Add HSTS
                if (securityConfig.Hsts?.Enabled == true)
                {
                    services.AddHsts(options =>
                    {
                        options.MaxAge = TimeSpan.FromSeconds(securityConfig.Hsts.MaxAgeInSeconds);
                        options.IncludeSubDomains = securityConfig.Hsts.IncludeSubDomains;
                        options.Preload = securityConfig.Hsts.Preload;
                    });
                }

                // Add CORS if configured
                if (securityConfig.Cors?.Enabled == true)
                {
                    services.AddCors(options =>
                    {
                        options.AddDefaultPolicy(builder =>
                        {
                            if (securityConfig.Cors.AllowedOrigins?.Any() == true)
                            {
                                builder.WithOrigins(securityConfig.Cors.AllowedOrigins.ToArray());
                            }

                            if (securityConfig.Cors.AllowedMethods?.Any() == true)
                            {
                                builder.WithMethods(securityConfig.Cors.AllowedMethods.ToArray());
                            }

                            if (securityConfig.Cors.AllowedHeaders?.Any() == true)
                            {
                                builder.WithHeaders(securityConfig.Cors.AllowedHeaders.ToArray());
                            }

                            if (securityConfig.Cors.AllowCredentials)
                            {
                                builder.AllowCredentials();
                            }
                        });
                    });
                }
            }

            return services;
        }

        /// <summary>
        /// Configures email services
        /// </summary>
        private static IServiceCollection AddEmailServices(this IServiceCollection services, IConfiguration configuration)
        {
            var emailConfig = configuration.GetSection("AppSettings:Email").Get<EmailOptions>();

            if (emailConfig != null)
            {
                // Configure email service based on provider
                switch (emailConfig.Provider?.ToLowerInvariant())
                {
                    case "smtp":
                        services.AddScoped<IEmailService, SmtpEmailService>();
                        break;
                    case "sendgrid":
                        services.AddScoped<IEmailService, SendGridEmailService>();
                        break;
                    case "mailgun":
                        services.AddScoped<IEmailService, MailgunEmailService>();
                        break;
                    default:
                        services.AddScoped<IEmailService, EmailService>(); // Default implementation
                        break;
                }
            }
            else
            {
                services.AddScoped<IEmailService, EmailService>();
            }

            return services;
        }

        /// <summary>
        /// Adds background services
        /// </summary>
        private static IServiceCollection AddBackgroundServices(this IServiceCollection services)
        {
            // Add background services for maintenance tasks
            services.AddHostedService<ContactCleanupService>();
            services.AddHostedService<TestimonialMaintenanceService>();
            services.AddHostedService<CacheWarmupService>();

            return services;
        }

        /// <summary>
        /// Adds custom filters and middleware
        /// </summary>
        public static IServiceCollection AddCustomFilters(this IServiceCollection services)
        {
            services.AddScoped<ValidateAntiForgeryTokenAttribute>();
            services.AddScoped<ModelValidationFilter>();

            return services;
        }

        /// <summary>
        /// Adds health checks for the application
        /// </summary>
        public static IServiceCollection AddApplicationHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            var healthChecksBuilder = services.AddHealthChecks();

            // Add basic health checks
            healthChecksBuilder.AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

            // Add memory health check
            healthChecksBuilder.AddCheck<MemoryHealthCheck>("memory");

            // Add file system health check
            healthChecksBuilder.AddCheck<FileSystemHealthCheck>("filesystem");

            // Add email service health check
            healthChecksBuilder.AddCheck<EmailHealthCheck>("email");

            return services;
        }

        /// <summary>
        /// Configures API services (if API endpoints are enabled)
        /// </summary>
        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            var apiConfig = configuration.GetSection("AppSettings:Api").Get<ApiConfig>();

            if (apiConfig?.EnableSwagger == true)
            {
                services.AddEndpointsApiExplorer();
                services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                    {
                        Title = apiConfig.SwaggerTitle,
                        Version = apiConfig.SwaggerVersion,
                        Description = "Portfolio Website API"
                    });

                    // Include XML comments if available
                    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                    if (File.Exists(xmlPath))
                    {
                        c.IncludeXmlComments(xmlPath);
                    }
                });
            }

            if (apiConfig?.EnableApiVersioning == true)
            {
                services.AddApiVersioning(options =>
                {
                    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
                    options.AssumeDefaultVersionWhenUnspecified = true;
                    options.ApiVersionReader = Microsoft.AspNetCore.Mvc.ApiVersionReader.Combine(
                        new Microsoft.AspNetCore.Mvc.QueryStringApiVersionReader("version"),
                        new Microsoft.AspNetCore.Mvc.HeaderApiVersionReader("X-API-Version")
                    );
                });
            }

            return services;
        }

        /// <summary>
        /// Adds application insights and monitoring
        /// </summary>
        public static IServiceCollection AddApplicationMonitoring(this IServiceCollection services, IConfiguration configuration)
        {
            var analyticsConfig = configuration.GetSection("AppSettings:Analytics").Get<AnalyticsConfig>();

            if (analyticsConfig?.GoogleAnalytics?.Enabled == true)
            {
                // Add Application Insights if configured
                var instrumentationKey = configuration["ApplicationInsights:InstrumentationKey"];
                if (!string.IsNullOrEmpty(instrumentationKey))
                {
                    services.AddApplicationInsightsTelemetry(instrumentationKey);
                }
            }

            return services;
        }

        /// <summary>
        /// Adds localization services
        /// </summary>
        public static IServiceCollection AddLocalizationServices(this IServiceCollection services, IConfiguration configuration)
        {
            var contentConfig = configuration.GetSection("AppSettings:Content").Get<ContentConfig>();

            if (contentConfig?.SupportedLanguages?.Count > 1)
            {
                services.AddLocalization(options => options.ResourcesPath = "Resources");

                services.Configure<RequestLocalizationOptions>(options =>
                {
                    var supportedCultures = contentConfig.SupportedLanguages.ToArray();
                    options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(contentConfig.DefaultLanguage);
                    options.SupportedCultures = supportedCultures.Select(c => new System.Globalization.CultureInfo(c)).ToList();
                    options.SupportedUICultures = supportedCultures.Select(c => new System.Globalization.CultureInfo(c)).ToList();
                });
            }

            return services;
        }

        /// <summary>
        /// Helper method to convert compression level string to CompressionLevel enum
        /// </summary>
        private static CompressionLevel GetCompressionLevel(string? level)
        {
            return level?.ToLowerInvariant() switch
            {
                "optimal" => CompressionLevel.Optimal,
                "fastest" => CompressionLevel.Fastest,
                "nocompression" => CompressionLevel.NoCompression,
                "smallestsize" => CompressionLevel.SmallestSize,
                _ => CompressionLevel.Optimal
            };
        }
    }

    /// <summary>
    /// Health check for memory usage
    /// </summary>
    public class MemoryHealthCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var allocated = GC.GetTotalMemory(forceFullCollection: false);
            var data = new Dictionary<string, object>()
            {
                ["AllocatedBytes"] = allocated,
                ["AllocatedMB"] = allocated / 1024 / 1024
            };

            // Consider unhealthy if using more than 1GB
            var status = allocated < 1024 * 1024 * 1024 ? HealthCheckStatus.Healthy : HealthCheckStatus.Degraded;

            return Task.FromResult(new HealthCheckResult(status, "Memory usage check", data: data));
        }
    }

    /// <summary>
    /// Health check for file system access
    /// </summary>
    public class FileSystemHealthCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var testFile = Path.Combine(Path.GetTempPath(), $"healthcheck_{Guid.NewGuid()}.tmp");
                File.WriteAllText(testFile, "test");
                File.Delete(testFile);

                return Task.FromResult(HealthCheckResult.Healthy("File system is accessible"));
            }
            catch (Exception ex)
            {
                return Task.FromResult(HealthCheckResult.Unhealthy("File system is not accessible", ex));
            }
        }
    }

    /// <summary>
    /// Health check for email service
    /// </summary>
    public class EmailHealthCheck : IHealthCheck
    {
        private readonly IEmailService _emailService;

        public EmailHealthCheck(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check if email service is configured and accessible
                var isHealthy = await _emailService.IsHealthyAsync(cancellationToken);

                return isHealthy
                    ? HealthCheckResult.Healthy("Email service is working")
                    : HealthCheckResult.Degraded("Email service may have issues");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Email service is not working", ex);
            }
        }
    }

    /// <summary>
    /// Background service for contact cleanup
    /// </summary>
    public class ContactCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ContactCleanupService> _logger;

        public ContactCleanupService(IServiceProvider serviceProvider, ILogger<ContactCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var contactRepository = scope.ServiceProvider.GetRequiredService<IContactRepository>();

                    // Run cleanup tasks
                    var archivedCount = await contactRepository.ArchiveOldRequestsAsync(365, cancellationToken: stoppingToken);
                    var purgedCount = await contactRepository.PurgeArchivedRequestsAsync(1095, stoppingToken);

                    if (archivedCount > 0 || purgedCount > 0)
                    {
                        _logger.LogInformation("Contact cleanup completed: {ArchivedCount} archived, {PurgedCount} purged",
                            archivedCount, purgedCount);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during contact cleanup");
                }

                // Run daily
                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
            }
        }
    }

    /// <summary>
    /// Background service for testimonial maintenance
    /// </summary>
    public class TestimonialMaintenanceService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<TestimonialMaintenanceService> _logger;

        public TestimonialMaintenanceService(IServiceProvider serviceProvider, ILogger<TestimonialMaintenanceService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var testimonialRepository = scope.ServiceProvider.GetRequiredService<ITestimonialRepository>();

                    // Archive old testimonials (keep featured ones)
                    var archivedCount = await testimonialRepository.ArchiveOldTestimonialsAsync(730, true, stoppingToken);

                    if (archivedCount > 0)
                    {
                        _logger.LogInformation("Testimonial maintenance completed: {ArchivedCount} testimonials archived",
                            archivedCount);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during testimonial maintenance");
                }

                // Run weekly
                await Task.Delay(TimeSpan.FromDays(7), stoppingToken);
            }
        }
    }

    /// <summary>
    /// Background service for cache warmup
    /// </summary>
    public class CacheWarmupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CacheWarmupService> _logger;

        public CacheWarmupService(IServiceProvider serviceProvider, ILogger<CacheWarmupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Wait a bit before starting cache warmup
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();

                    // Warm up frequently accessed data
                    var projectRepository = scope.ServiceProvider.GetRequiredService<IProjectRepository>();
                    var testimonialRepository = scope.ServiceProvider.GetRequiredService<ITestimonialRepository>();

                    // Load featured projects and testimonials to warm cache
                    await projectRepository.GetFeaturedAsync(5, stoppingToken);
                    await testimonialRepository.GetFeaturedAsync(5, stoppingToken);

                    _logger.LogDebug("Cache warmup completed");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during cache warmup");
                }

                // Run every hour
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}