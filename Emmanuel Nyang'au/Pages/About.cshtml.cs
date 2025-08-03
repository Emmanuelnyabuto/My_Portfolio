using Microsoft.AspNetCore.Mvc.RazorPages;
using PortfolioSite.Data.Repositories.Interfaces;
using PortfolioSite.Models.Entities;

namespace PortfolioSite.Pages;

public class AboutModel : PageModel
{
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<AboutModel> _logger;

    /// <summary>
    /// Personal information and bio
    /// </summary>
    public PersonalInfo PersonalInfo { get; set; } = new();

    /// <summary>
    /// Professional story narrative
    /// </summary>
    public string Story { get; set; } = string.Empty;

    /// <summary>
    /// Skills organized by category
    /// </summary>
    public List<SkillCategory> Skills { get; set; } = new();

    /// <summary>
    /// Professional experience timeline
    /// </summary>
    public List<WorkExperience> Experience { get; set; } = new();

    /// <summary>
    /// Education background
    /// </summary>
    public List<Education> Education { get; set; } = new();

    /// <summary>
    /// Professional certifications
    /// </summary>
    public List<Certification> Certifications { get; set; } = new();

    /// <summary>
    /// Awards and recognition
    /// </summary>
    public List<Award> Awards { get; set; } = new();

    /// <summary>
    /// Personal interests and hobbies
    /// </summary>
    public List<PersonalInterest> PersonalInterests { get; set; } = new();

    /// <summary>
    /// Professional statistics
    /// </summary>
    public AboutStats Stats { get; set; } = new();

    public AboutModel(
        IProjectRepository projectRepository,
        ILogger<AboutModel> logger)
    {
        _projectRepository = projectRepository;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        try
        {
            LoadPersonalInfo();
            LoadStory();
            LoadSkills();
            LoadExperience();
            LoadEducation();
            LoadCertifications();
            LoadAwards();
            LoadPersonalInterests();
            await LoadStatsAsync();

            _logger.LogInformation("About page loaded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading about page");

            // Initialize with default data to prevent page errors
            PersonalInfo = new PersonalInfo();
            Skills = new List<SkillCategory>();
            Experience = new List<WorkExperience>();
        }
    }

    #region Data Loading Methods

    /// <summary>
    /// Loads personal information and contact details
    /// </summary>
    private void LoadPersonalInfo()
    {
        PersonalInfo = new PersonalInfo
        {
            FirstName = "Your",
            LastName = "Name",
            FullName = "Your Full Name",
            Title = "Creative Director & Digital Strategist",
            Tagline = "I bring stories to life through compelling video content, thoughtful design, and innovative digital solutions.",
            Bio = "With over 5 years of experience in creative industries, I specialize in transforming ideas into engaging visual experiences that connect with audiences and drive results. My multidisciplinary approach combines technical expertise with creative vision to deliver projects that exceed expectations.",
            Location = "Nairobi, Kenya",
            ProfileImage = "/images/about/profile-photo.jpg",
            SocialLinks = new Dictionary<string, string>
            {
                ["LinkedIn"] = "https://linkedin.com/in/yourprofile",
                ["Twitter"] = "https://twitter.com/yourhandle",
                ["Instagram"] = "https://instagram.com/yourhandle",
                ["YouTube"] = "https://youtube.com/channel/yourchannel",
                ["Behance"] = "https://behance.net/yourprofile"
            }
        };
    }

    /// <summary>
    /// Loads the professional story narrative
    /// </summary>
    private void LoadStory()
    {
        Story = @"My journey into creative industries began during university, where I discovered my passion for visual storytelling through a film production course. What started as a curiosity about how movies were made quickly evolved into a deep appreciation for the entire creative process—from initial concept to final delivery.

After graduating, I dove headfirst into freelance work, taking on projects that challenged me to grow and expand my skill set. Early projects taught me that great creative work isn't just about technical proficiency—it's about understanding the story you're trying to tell and the audience you're trying to reach.

Over the years, I've had the privilege of working with diverse clients, from local startups to international organizations. Each project has been a learning experience, helping me refine my approach and develop a methodology that consistently delivers results. I've learned that the best creative solutions come from deep collaboration with clients, understanding their vision, and translating that into compelling visual experiences.

Today, I focus on projects that allow me to combine my technical skills with strategic thinking. Whether I'm producing a brand video, designing a website, or developing a custom application, my goal is always the same: create something that not only looks great but also serves a purpose and drives meaningful results.

What excites me most about this work is the constant evolution. Technology changes, trends shift, and new opportunities emerge. This dynamic environment keeps me learning, growing, and pushing the boundaries of what's possible in creative storytelling.";
    }

    /// <summary>
    /// Loads skills organized by category
    /// </summary>
    private void LoadSkills()
    {
        Skills = new List<SkillCategory>
        {
            new SkillCategory
            {
                CategoryName = "Video Production",
                Icon = GetVideoIcon(),
                Items = new List<Skill>
                {
                    new Skill("DaVinci Resolve", 5),
                    new Skill("Adobe Premiere Pro", 4),
                    new Skill("After Effects", 4),
                    new Skill("Color Grading", 5),
                    new Skill("Audio Production", 4),
                    new Skill("Motion Graphics", 3)
                }
            },
            new SkillCategory
            {
                CategoryName = "Design & Creative",
                Icon = GetDesignIcon(),
                Items = new List<Skill>
                {
                    new Skill("Adobe Creative Suite", 4),
                    new Skill("Figma", 5),
                    new Skill("Brand Identity", 4),
                    new Skill("UI/UX Design", 4),
                    new Skill("Typography", 4),
                    new Skill("Print Design", 3)
                }
            },
            new SkillCategory
            {
                CategoryName = "Development",
                Icon = GetDevelopmentIcon(),
                Items = new List<Skill>
                {
                    new Skill("C# / .NET", 5),
                    new Skill("JavaScript", 4),
                    new Skill("HTML/CSS", 5),
                    new Skill("React", 3),
                    new Skill("SQL Server", 4),
                    new Skill("Azure", 3)
                }
            }
        };
    }

    /// <summary>
    /// Loads professional experience timeline
    /// </summary>
    private void LoadExperience()
    {
        Experience = new List<WorkExperience>
        {
            new WorkExperience
            {
                Position = "Senior Creative Developer",
                Company = "Freelance",
                StartDate = new DateTime(2022, 1, 1),
                EndDate = null, // Current position
                Description = "Providing comprehensive creative services including video production, web development, and brand design for clients across various industries.",
                Achievements = new List<string>
                {
                    "Delivered 50+ successful projects with 98% client satisfaction rate",
                    "Increased client retention by 40% through exceptional service delivery",
                    "Expanded service offerings to include full-stack development",
                    "Built long-term partnerships with 5 recurring enterprise clients"
                },
                Technologies = new List<string> { "DaVinci Resolve", "C#", ".NET", "Azure", "Figma", "Adobe CC" }
            },
            new WorkExperience
            {
                Position = "Video Producer & Editor",
                Company = "Dawn of Faith TV",
                StartDate = new DateTime(2020, 6, 1),
                EndDate = new DateTime(2021, 12, 31),
                Description = "Led video production and post-production for a Christian television network, managing multiple concurrent projects and ensuring broadcast-quality output.",
                Achievements = new List<string>
                {
                    "Produced and edited 200+ hours of broadcast content",
                    "Implemented new color grading workflow, improving visual consistency by 60%",
                    "Trained 3 junior editors on professional video production techniques",
                    "Reduced post-production time by 30% through workflow optimization"
                },
                Technologies = new List<string> { "DaVinci Resolve", "Adobe Premiere", "After Effects", "Blackmagic cameras" }
            },
            new WorkExperience
            {
                Position = "Creative Assistant",
                Company = "Seine Arts",
                StartDate = new DateTime(2019, 3, 1),
                EndDate = new DateTime(2020, 5, 31),
                Description = "Supported creative projects across video production, graphic design, and digital marketing for a creative agency specializing in faith-based content.",
                Achievements = new List<string>
                {
                    "Assisted in production of 15 major client campaigns",
                    "Developed proficiency in industry-standard creative software",
                    "Contributed to award-winning social media campaign",
                    "Maintained 100% on-time delivery record for assigned projects"
                },
                Technologies = new List<string> { "Adobe Creative Suite", "Final Cut Pro", "Canva", "Social Media Platforms" }
            }
        };
    }

    /// <summary>
    /// Loads education background
    /// </summary>
    private void LoadEducation()
    {
        Education = new List<Education>
        {
            new Education
            {
                Degree = "Bachelor of Science in Computer Science",
                Institution = "University of Nairobi",
                Year = "2019",
                Description = "Specialized in software development with a focus on web technologies and database systems. Completed capstone project in full-stack web development."
            },
            new Education
            {
                Degree = "Certificate in Video Production",
                Institution = "Kenya Institute of Mass Communication",
                Year = "2018",
                Description = "Comprehensive program covering all aspects of video production, from pre-production planning through post-production and distribution."
            }
        };
    }

    /// <summary>
    /// Loads professional certifications
    /// </summary>
    private void LoadCertifications()
    {
        Certifications = new List<Certification>
        {
            new Certification
            {
                Name = "Microsoft Azure Fundamentals",
                Issuer = "Microsoft",
                IssueDate = new DateTime(2023, 3, 15),
                ExpiryDate = null, // Doesn't expire
                CredentialUrl = "https://www.credly.com/badges/your-badge-id"
            },
            new Certification
            {
                Name = "Adobe Certified Expert - Premiere Pro",
                Issuer = "Adobe",
                IssueDate = new DateTime(2022, 8, 20),
                ExpiryDate = new DateTime(2025, 8, 20),
                CredentialUrl = "https://www.credly.com/badges/your-badge-id"
            },
            new Certification
            {
                Name = "Google Analytics Individual Qualification",
                Issuer = "Google",
                IssueDate = new DateTime(2023, 1, 10),
                ExpiryDate = new DateTime(2024, 1, 10),
                CredentialUrl = "https://skillshop.exceedlms.com/student/path/your-path-id"
            }
        };
    }

    /// <summary>
    /// Loads awards and recognition
    /// </summary>
    private void LoadAwards()
    {
        Awards = new List<Award>
        {
            new Award
            {
                Title = "Best Corporate Video",
                Organization = "Kenya Video Awards",
                Year = "2023",
                Description = "Recognized for excellence in corporate video production for ADRA Kenya annual report video."
            },
            new Award
            {
                Title = "Rising Creative Professional",
                Organization = "Nairobi Creative Awards",
                Year = "2022",
                Description = "Awarded for outstanding work and potential in the creative industries."
            },
            new Award
            {
                Title = "Client Choice Award",
                Organization = "Freelancer Platform",
                Year = "2021",
                Description = "Recognized for exceptional client satisfaction and project delivery."
            }
        };
    }

    /// <summary>
    /// Loads personal interests and hobbies
    /// </summary>
    private void LoadPersonalInterests()
    {
        PersonalInterests = new List<PersonalInterest>
        {
            new PersonalInterest
            {
                Title = "Photography",
                Description = "I love capturing moments and exploring the world through the lens. Street photography and landscapes are my favorite subjects.",
                Icon = GetPhotographyIcon()
            },
            new PersonalInterest
            {
                Title = "Technology",
                Description = "Always excited about the latest tech trends, gadgets, and innovations that can improve creative workflows and daily life.",
                Icon = GetTechnologyIcon()
            },
            new PersonalInterest
            {
                Title = "Travel",
                Description = "Exploring new places and cultures provides endless inspiration for creative projects and personal growth.",
                Icon = GetTravelIcon()
            }
        };
    }

    /// <summary>
    /// Loads professional statistics from project data
    /// </summary>
    private async Task LoadStatsAsync()
    {
        try
        {
            var statistics = await _projectRepository.GetStatisticsAsync();
            var allProjects = await _projectRepository.GetAllAsync();

            Stats = new AboutStats
            {
                YearsExperience = CalculateYearsExperience(allProjects.ToList()),
                ProjectsCompleted = statistics.PublishedProjects,
                HappyClients = allProjects.Select(p => p.Client.Id).Distinct().Count()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading statistics for about page");
            Stats = new AboutStats
            {
                YearsExperience = 5,
                ProjectsCompleted = 50,
                HappyClients = 25
            };
        }
    }

    /// <summary>
    /// Calculates years of experience based on earliest project
    /// </summary>
    private int CalculateYearsExperience(List<Project> projects)
    {
        if (!projects.Any()) return 5; // Default fallback

        var earliestProject = projects.Min(p => p.StartDate);
        var yearsActive = Math.Max(1, (int)Math.Ceiling((DateTime.Now - earliestProject).TotalDays / 365.25));

        return yearsActive;
    }

    #endregion

    #region Icon Methods

    private string GetVideoIcon()
    {
        return @"<svg class=""w-6 h-6 text-blue-600"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M15 10l4.553-2.276A1 1 0 0121 8.618v6.764a1 1 0 01-1.447.894L15 14M5 18h8a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z"" />
                </svg>";
    }

    private string GetDesignIcon()
    {
        return @"<svg class=""w-6 h-6 text-blue-600"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M7 21a4 4 0 01-4-4V5a2 2 0 012-2h4a2 2 0 012 2v12a4 4 0 01-4 4zM21 5a2 2 0 00-2-2h-4a2 2 0 00-2 2v12a4 4 0 004 4h4a2 2 0 002-2V5z"" />
                </svg>";
    }

    private string GetDevelopmentIcon()
    {
        return @"<svg class=""w-6 h-6 text-blue-600"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M10 20l4-16m4 4l4 4-4 4M6 16l-4-4 4-4"" />
                </svg>";
    }

    private string GetPhotographyIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M3 9a2 2 0 012-2h.93a2 2 0 001.664-.89l.812-1.22A2 2 0 0110.07 4h3.86a2 2 0 011.664.89l.812 1.22A2 2 0 0018.07 7H19a2 2 0 012 2v9a2 2 0 01-2 2H5a2 2 0 01-2-2V9z"" />
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M15 13a3 3 0 11-6 0 3 3 0 016 0z"" />
                </svg>";
    }

    private string GetTechnologyIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M9.75 17L9 20l-1 1h8l-1-1-.75-3M3 13h18M5 17h14a2 2 0 002-2V5a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"" />
                </svg>";
    }

    private string GetTravelIcon()
    {
        return @"<svg class=""w-8 h-8 text-blue-600"" fill=""none"" stroke=""currentColor"" viewBox=""0 0 24 24"">
                    <path stroke-linecap=""round"" stroke-linejoin=""round"" stroke-width=""2"" d=""M3.055 11H5a2 2 0 012 2v1a2 2 0 002 2 2 2 0 012 2v2.945M8 3.935V5.5A2.5 2.5 0 0010.5 8h.5a2 2 0 012 2 2 2 0 104 0 2 2 0 012-2h1.064M15 20.488V18a2 2 0 012-2h3.064M21 12a9 9 0 11-18 0 9 9 0 0118 0z"" />
                </svg>";
    }

    #endregion
}

#region Supporting Classes

public class PersonalInfo
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Tagline { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ProfileImage { get; set; } = string.Empty;
    public Dictionary<string, string> SocialLinks { get; set; } = new();
}

public class SkillCategory
{
    public string CategoryName { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public List<Skill> Items { get; set; } = new();
}

public class Skill
{
    public string Name { get; set; }
    public int Level { get; set; } // 1-5 scale

    public Skill(string name, int level)
    {
        Name = name;
        Level = Math.Max(1, Math.Min(5, level)); // Ensure level is between 1-5
    }
}

public class WorkExperience
{
    public string Position { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<string> Achievements { get; set; } = new();
    public List<string> Technologies { get; set; } = new();
}

public class Education
{
    public string Degree { get; set; } = string.Empty;
    public string Institution { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class Certification
{
    public string Name { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string CredentialUrl { get; set; } = string.Empty;
}

public class Award
{
    public string Title { get; set; } = string.Empty;
    public string Organization { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class PersonalInterest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

public class AboutStats
{
    public int YearsExperience { get; set; }
    public int ProjectsCompleted { get; set; }
    public int HappyClients { get; set; }
}

#endregion