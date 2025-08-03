using FluentValidation;
using Microsoft.AspNetCore.Identity;
using PortfolioSite.Configuration;
using PortfolioSite.Data.Repositories;
using PortfolioSite.Data.Repositories.Interfaces;
using PortfolioSite.Extensions;
using PortfolioSite.Middleware;
using PortfolioSite.Services;
using PortfolioSite.Services.Interfaces;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/portfolio-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddRazorPages(options =>
{
    options.Conventions.ConfigureFilter(new Filters.ModelValidationFilter());
});

// Configure strongly typed settings
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
builder.Services.Configure<SeoOptions>(builder.Configuration.GetSection("Seo"));

// Add custom services
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<ISeoService, SeoService>();
builder.Services.AddScoped<IFileService, FileService>();

// Add repositories
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITestimonialRepository, TestimonialRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();

// Add FluentValidation
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

// Add memory caching
builder.Services.AddMemoryCache();

// Add response compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
});

// Add HTTP client for external API calls
builder.Services.AddHttpClient();

// Configure security headers
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// Add HSTS and other security features
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseResponseCompression();
}
else
{
    app.UseDeveloperExceptionPage();
}

// Custom middleware
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // Cache static files for 30 days
        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=2592000");

        // Add security headers for static files
        ctx.Context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    }
});

app.UseRouting();

app.UseAntiforgery();

app.MapRazorPages();

// Custom route for project details with SEO-friendly URLs
app.MapGet("/work/{slug}", async (string slug, IProjectService projectService) =>
{
    var project = await projectService.GetProjectBySlugAsync(slug);
    if (project == null)
    {
        return Results.NotFound();
    }
    return Results.Redirect($"/Work/Detail?slug={slug}");
});

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

// Sitemap endpoint for SEO
app.MapGet("/sitemap.xml", async (ISeoService seoService) =>
{
    var sitemap = await seoService.GenerateSitemapAsync();
    return Results.Content(sitemap, "application/xml");
});

// Robots.txt endpoint
app.MapGet("/robots.txt", (ISeoService seoService) =>
{
    var robotsTxt = seoService.GenerateRobotsTxt();
    return Results.Content(robotsTxt, "text/plain");
});

try
{
    Log.Information("Starting Portfolio Site application");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}