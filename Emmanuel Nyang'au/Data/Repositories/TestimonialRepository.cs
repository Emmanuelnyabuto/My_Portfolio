using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using PortfolioSite.Data.Repositories.Interfaces;
using PortfolioSite.Models.Entities;
using PortfolioSite.Models.DTOs;
using System.Text.Json;
using System.Text;
using System.Globalization;

namespace PortfolioSite.Data.Repositories
{
    /// <summary>
    /// Repository implementation for managing testimonial data operations
    /// Uses in-memory storage with JSON persistence for demonstration purposes
    /// In production, this would typically use Entity Framework or another ORM
    /// </summary>
    public class TestimonialRepository : ITestimonialRepository
    {
        private readonly ILogger<TestimonialRepository> _logger;
        private readonly IMemoryCache _cache;
        private readonly string _dataFilePath;
        private readonly List<Testimonial> _testimonials;
        private readonly SemaphoreSlim _semaphore;
        private readonly Random _random;

        // Cache keys
        private const string CACHE_KEY_ALL_TESTIMONIALS = "all_testimonials";
        private const string CACHE_KEY_FEATURED = "featured_testimonials";
        private const string CACHE_KEY_STATISTICS = "testimonial_statistics";
        private const string CACHE_KEY_RATING_DISTRIBUTION = "rating_distribution";
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(10);

        public TestimonialRepository(ILogger<TestimonialRepository> logger, IMemoryCache cache)
        {
            _logger = logger;
            _cache = cache;
            _dataFilePath = Path.Combine("Data", "SeedData", "testimonials.json");
            _testimonials = new List<Testimonial>();
            _semaphore = new SemaphoreSlim(1, 1);
            _random = new Random();

            InitializeAsync().GetAwaiter().GetResult();
        }

        #region Initialization

        /// <summary>
        /// Initialize repository with seed data
        /// </summary>
        private async Task InitializeAsync()
        {
            try
            {
                await LoadDataAsync();
                _logger.LogInformation("TestimonialRepository initialized with {Count} testimonials", _testimonials.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize TestimonialRepository");
                // Initialize with empty data if file loading fails
                await SeedInitialDataAsync();
            }
        }

        /// <summary>
        /// Load testimonial data from JSON file
        /// </summary>
        private async Task LoadDataAsync()
        {
            if (File.Exists(_dataFilePath))
            {
                var json = await File.ReadAllTextAsync(_dataFilePath);
                var testimonials = JsonSerializer.Deserialize<List<Testimonial>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (testimonials != null)
                {
                    _testimonials.Clear();
                    _testimonials.AddRange(testimonials);
                }
                else
                {
                    await SeedInitialDataAsync();
                }
            }
            else
            {
                await SeedInitialDataAsync();
            }
        }

        /// <summary>
        /// Create initial seed data if no data exists
        /// </summary>
        private async Task SeedInitialDataAsync()
        {
            var seedTestimonials = new List<Testimonial>
            {
                new Testimonial
                {
                    Id = 1,
                    ClientName = "Sarah Johnson",
                    ClientTitle = "CTO",
                    ClientCompany = "TechStart Inc.",
                    ClientEmail = "sarah.johnson@techstart.com",
                    ClientImage = "/images/testimonials/sarah-johnson.jpg",
                    Content = "Working with this developer was an absolute pleasure. They delivered our e-commerce platform ahead of schedule and exceeded all our expectations. The attention to detail and technical expertise were outstanding.",
                    Rating = 5,
                    ProjectName = "E-commerce Platform",
                    ProjectType = "Web Development",
                    IsApproved = true,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-45),
                    ApprovedAt = DateTime.UtcNow.AddDays(-44),
                    Tags = new List<string> { "E-commerce", "React", "Node.js", "MongoDB" },
                    ClientId = 1
                },
                new Testimonial
                {
                    Id = 2,
                    ClientName = "Michael Chen",
                    ClientTitle = "Founder & CEO",
                    ClientCompany = "DataFlow Solutions",
                    ClientEmail = "michael@dataflow.io",
                    ClientImage = "/images/testimonials/michael-chen.jpg",
                    Content = "The mobile app development was exceptional. Clean code, intuitive design, and seamless performance across all devices. Our user engagement increased by 300% after launch!",
                    Rating = 5,
                    ProjectName = "DataFlow Mobile App",
                    ProjectType = "Mobile Development",
                    IsApproved = true,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-60),
                    ApprovedAt = DateTime.UtcNow.AddDays(-59),
                    Tags = new List<string> { "Mobile", "React Native", "iOS", "Android" },
                    ClientId = 2
                },
                new Testimonial
                {
                    Id = 3,
                    ClientName = "Emily Rodriguez",
                    ClientTitle = "Marketing Director",
                    ClientCompany = "Creative Agency Co.",
                    ClientEmail = "emily@creativeagency.com",
                    ClientImage = "/images/testimonials/emily-rodriguez.jpg",
                    Content = "Our company website transformation was incredible. The new design is modern, responsive, and perfectly represents our brand. We've seen a 250% increase in lead generation.",
                    Rating = 5,
                    ProjectName = "Creative Agency Website",
                    ProjectType = "Web Design & Development",
                    IsApproved = true,
                    IsFeatured = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    ApprovedAt = DateTime.UtcNow.AddDays(-29),
                    Tags = new List<string> { "Web Design", "Branding", "WordPress", "SEO" },
                    ClientId = 3
                },
                new Testimonial
                {
                    Id = 4,
                    ClientName = "David Thompson",
                    ClientTitle = "Operations Manager",
                    ClientCompany = "LogiTech Systems",
                    ClientEmail = "david@logitech-sys.com",
                    ClientImage = "/images/testimonials/david-thompson.jpg",
                    Content = "The custom CRM solution streamlined our entire sales process. Integration was smooth, training was comprehensive, and the ongoing support has been fantastic.",
                    Rating = 4,
                    ProjectName = "Custom CRM System",
                    ProjectType = "Enterprise Software",
                    IsApproved = true,
                    IsFeatured = false,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-75),
                    ApprovedAt = DateTime.UtcNow.AddDays(-74),
                    Tags = new List<string> { "CRM", "Enterprise", "Integration", "SQL Server" },
                    ClientId = 4
                },
                new Testimonial
                {
                    Id = 5,
                    ClientName = "Lisa Park",
                    ClientTitle = "Product Manager",
                    ClientCompany = "InnovateLab",
                    ClientEmail = "lisa@innovatelab.co",
                    ClientImage = "/images/testimonials/lisa-park.jpg",
                    Content = "Outstanding work on our SaaS platform. The architecture is robust, scalable, and maintainable. Perfect blend of technical excellence and business understanding.",
                    Rating = 5,
                    ProjectName = "InnovateLab SaaS Platform",
                    ProjectType = "SaaS Development",
                    IsApproved = true,
                    IsFeatured = false,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    ApprovedAt = DateTime.UtcNow.AddDays(-19),
                    Tags = new List<string> { "SaaS", "Cloud", "Microservices", "Azure" },
                    ClientId = 5
                },
                new Testimonial
                {
                    Id = 6,
                    ClientName = "Robert Wilson",
                    ClientTitle = "IT Director",
                    ClientCompany = "Healthcare Plus",
                    ClientEmail = "robert@healthcareplus.org",
                    ClientImage = "/images/testimonials/robert-wilson.jpg",
                    Content = "The healthcare management system exceeded our expectations. HIPAA compliance, intuitive interface, and robust reporting capabilities. Highly recommended!",
                    Rating = 5,
                    ProjectName = "Healthcare Management System",
                    ProjectType = "Healthcare Software",
                    IsApproved = true,
                    IsFeatured = false,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-90),
                    ApprovedAt = DateTime.UtcNow.AddDays(-89),
                    Tags = new List<string> { "Healthcare", "HIPAA", "Compliance", "Management System" },
                    ClientId = 6
                },
                new Testimonial
                {
                    Id = 7,
                    ClientName = "Amanda Foster",
                    ClientTitle = "Startup Founder",
                    ClientCompany = "GreenTech Innovations",
                    ClientEmail = "amanda@greentech.start",
                    ClientImage = "/images/testimonials/amanda-foster.jpg",
                    Content = "As a non-technical founder, I appreciated the clear communication and educational approach. The MVP was delivered on time and helped us secure Series A funding.",
                    Rating = 4,
                    ProjectName = "GreenTech MVP",
                    ProjectType = "Startup MVP",
                    IsApproved = true,
                    IsFeatured = false,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    ApprovedAt = DateTime.UtcNow.AddDays(-14),
                    Tags = new List<string> { "MVP", "Startup", "Funding", "Agile" },
                    ClientId = 7
                },
                new Testimonial
                {
                    Id = 8,
                    ClientName = "James Mitchell",
                    ClientTitle = "E-commerce Manager",
                    ClientCompany = "RetailMax",
                    ClientEmail = "james@retailmax.com",
                    ClientImage = "/images/testimonials/james-mitchell.jpg",
                    Content = "The marketplace integration project was complex, but handled expertly. Multi-vendor support, payment processing, and inventory management all work flawlessly.",
                    Rating = 4,
                    ProjectName = "Multi-Vendor Marketplace",
                    ProjectType = "E-commerce Platform",
                    IsApproved = false,
                    IsFeatured = false,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    Tags = new List<string> { "Marketplace", "Multi-vendor", "E-commerce", "Integration" },
                    ClientId = 8
                }
            };

            _testimonials.AddRange(seedTestimonials);
            await SaveDataAsync();
        }

        /// <summary>
        /// Save testimonial data to JSON file
        /// </summary>
        private async Task SaveDataAsync()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_dataFilePath)!);
                var json = JsonSerializer.Serialize(_testimonials, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                await File.WriteAllTextAsync(_dataFilePath, json);

                // Clear cache when data changes
                ClearCache();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save testimonial data to file");
            }
        }

        /// <summary>
        /// Clear all cached data
        /// </summary>
        private void ClearCache()
        {
            _cache.Remove(CACHE_KEY_ALL_TESTIMONIALS);
            _cache.Remove(CACHE_KEY_FEATURED);
            _cache.Remove(CACHE_KEY_STATISTICS);
            _cache.Remove(CACHE_KEY_RATING_DISTRIBUTION);
        }

        #endregion

        #region Read Operations

        public async Task<PagedResult<TestimonialDto>> GetAllAsync(
            bool? isActive = null,
            bool? isFeatured = null,
            string? clientName = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _testimonials.AsQueryable();

                // Apply filters
                if (isActive.HasValue)
                    query = query.Where(t => t.IsActive == isActive.Value);

                if (isFeatured.HasValue)
                    query = query.Where(t => t.IsFeatured == isFeatured.Value);

                if (!string.IsNullOrWhiteSpace(clientName))
                {
                    var searchTerm = clientName.ToLowerInvariant();
                    query = query.Where(t =>
                        t.ClientName.ToLowerInvariant().Contains(searchTerm) ||
                        (t.ClientCompany != null && t.ClientCompany.ToLowerInvariant().Contains(searchTerm)));
                }

                // Order by featured first, then by creation date
                query = query.OrderByDescending(t => t.IsFeatured)
                            .ThenByDescending(t => t.CreatedAt);

                var totalCount = query.Count();
                var items = query.Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .Select(MapToDto)
                                .ToList();

                return new PagedResult<TestimonialDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<TestimonialDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var testimonial = _testimonials.FirstOrDefault(t => t.Id == id);
                return testimonial != null ? MapToDto(testimonial) : null;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<TestimonialDto>> GetByClientIdAsync(int clientId, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _testimonials.Where(t => t.ClientId == clientId && t.IsActive)
                                   .OrderByDescending(t => t.CreatedAt)
                                   .Select(MapToDto)
                                   .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<TestimonialDto>> GetFeaturedAsync(int count = 5, CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrCreateAsync($"{CACHE_KEY_FEATURED}_{count}", async factory =>
            {
                factory.SetAbsoluteExpiration(_cacheExpiration);

                await _semaphore.WaitAsync(cancellationToken);
                try
                {
                    return _testimonials.Where(t => t.IsFeatured && t.IsActive && t.IsApproved)
                                       .OrderByDescending(t => t.Rating)
                                       .ThenByDescending(t => t.CreatedAt)
                                       .Take(count)
                                       .Select(MapToDto)
                                       .ToList();
                }
                finally
                {
                    _semaphore.Release();
                }
            }) ?? Enumerable.Empty<TestimonialDto>();
        }

        public async Task<IEnumerable<TestimonialDto>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _testimonials.Where(t => t.IsActive && t.IsApproved)
                                   .OrderByDescending(t => t.CreatedAt)
                                   .Take(count)
                                   .Select(MapToDto)
                                   .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<TestimonialDto>> GetHighestRatedAsync(int minRating = 4, int count = 10, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _testimonials.Where(t => t.IsActive && t.IsApproved && t.Rating >= minRating)
                                   .OrderByDescending(t => t.Rating)
                                   .ThenByDescending(t => t.CreatedAt)
                                   .Take(count)
                                   .Select(MapToDto)
                                   .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<TestimonialDto>> GetRandomAsync(int count = 3, IEnumerable<int>? excludeIds = null, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var excludeList = excludeIds?.ToList() ?? new List<int>();
                var availableTestimonials = _testimonials.Where(t =>
                    t.IsActive &&
                    t.IsApproved &&
                    !excludeList.Contains(t.Id))
                    .ToList();

                if (!availableTestimonials.Any())
                    return Enumerable.Empty<TestimonialDto>();

                // Fisher-Yates shuffle algorithm for true randomness
                for (int i = availableTestimonials.Count - 1; i > 0; i--)
                {
                    int j = _random.Next(i + 1);
                    (availableTestimonials[i], availableTestimonials[j]) = (availableTestimonials[j], availableTestimonials[i]);
                }

                return availableTestimonials.Take(count)
                                           .Select(MapToDto)
                                           .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<PagedResult<TestimonialDto>> SearchAsync(
            string searchTerm,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return await GetAllAsync(isActive: true, pageNumber: pageNumber, pageSize: pageSize, cancellationToken: cancellationToken);

                var searchLower = searchTerm.ToLowerInvariant();
                var query = _testimonials.Where(t => t.IsActive && (
                    t.ClientName.ToLowerInvariant().Contains(searchLower) ||
                    (t.ClientCompany != null && t.ClientCompany.ToLowerInvariant().Contains(searchLower)) ||
                    t.Content.ToLowerInvariant().Contains(searchLower) ||
                    (t.ProjectName != null && t.ProjectName.ToLowerInvariant().Contains(searchLower)) ||
                    (t.ProjectType != null && t.ProjectType.ToLowerInvariant().Contains(searchLower)) ||
                    (t.Tags != null && t.Tags.Any(tag => tag.ToLowerInvariant().Contains(searchLower)))
                ));

                query = query.OrderByDescending(t => t.Rating)
                            .ThenByDescending(t => t.CreatedAt);

                var totalCount = query.Count();
                var items = query.Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .Select(MapToDto)
                                .ToList();

                return new PagedResult<TestimonialDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Write Operations

        public async Task<TestimonialDto> CreateAsync(Testimonial testimonial, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                // Generate new ID
                testimonial.Id = _testimonials.Any() ? _testimonials.Max(t => t.Id) + 1 : 1;
                testimonial.CreatedAt = DateTime.UtcNow;
                testimonial.UpdatedAt = DateTime.UtcNow;

                // Set default values
                if (!testimonial.IsActive)
                    testimonial.IsActive = true;

                if (testimonial.Rating < 1 || testimonial.Rating > 5)
                    testimonial.Rating = 5;

                _testimonials.Add(testimonial);
                await SaveDataAsync();

                _logger.LogInformation("Created new testimonial with ID {Id} from client {ClientName}",
                    testimonial.Id, testimonial.ClientName);

                return MapToDto(testimonial);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<TestimonialDto> UpdateAsync(Testimonial testimonial, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var existingIndex = _testimonials.FindIndex(t => t.Id == testimonial.Id);
                if (existingIndex == -1)
                    throw new ArgumentException($"Testimonial with ID {testimonial.Id} not found");

                testimonial.UpdatedAt = DateTime.UtcNow;
                _testimonials[existingIndex] = testimonial;
                await SaveDataAsync();

                _logger.LogInformation("Updated testimonial with ID {Id}", testimonial.Id);
                return MapToDto(testimonial);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdateApprovalStatusAsync(int id, bool isApproved, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var testimonial = _testimonials.FirstOrDefault(t => t.Id == id);
                if (testimonial == null)
                    return false;

                var oldStatus = testimonial.IsApproved;
                testimonial.IsApproved = isApproved;
                testimonial.UpdatedAt = DateTime.UtcNow;

                if (isApproved && !oldStatus)
                {
                    testimonial.ApprovedAt = DateTime.UtcNow;
                }
                else if (!isApproved && oldStatus)
                {
                    testimonial.ApprovedAt = null;
                }

                await SaveDataAsync();

                _logger.LogInformation("Updated testimonial {Id} approval status from {OldStatus} to {NewStatus}",
                    id, oldStatus, isApproved);

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdateFeaturedStatusAsync(int id, bool isFeatured, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var testimonial = _testimonials.FirstOrDefault(t => t.Id == id);
                if (testimonial == null)
                    return false;

                testimonial.IsFeatured = isFeatured;
                testimonial.UpdatedAt = DateTime.UtcNow;
                await SaveDataAsync();

                _logger.LogInformation("Updated testimonial {Id} featured status to {IsFeatured}", id, isFeatured);
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdateActiveStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var testimonial = _testimonials.FirstOrDefault(t => t.Id == id);
                if (testimonial == null)
                    return false;

                testimonial.IsActive = isActive;
                testimonial.UpdatedAt = DateTime.UtcNow;
                await SaveDataAsync();

                _logger.LogInformation("Updated testimonial {Id} active status to {IsActive}", id, isActive);
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var testimonial = _testimonials.FirstOrDefault(t => t.Id == id);
                if (testimonial == null)
                    return false;

                _testimonials.Remove(testimonial);
                await SaveDataAsync();

                _logger.LogInformation("Permanently deleted testimonial {Id}", id);
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<int> DeleteBatchAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var count = 0;
                var idsToDelete = ids.ToList();

                for (int i = _testimonials.Count - 1; i >= 0; i--)
                {
                    if (idsToDelete.Contains(_testimonials[i].Id))
                    {
                        _testimonials.RemoveAt(i);
                        count++;
                    }
                }

                if (count > 0)
                {
                    await SaveDataAsync();
                    _logger.LogInformation("Permanently deleted {Count} testimonials", count);
                }

                return count;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Statistics and Analytics

        public async Task<int> GetTotalCountAsync(
            bool? isActive = null,
            bool? isApproved = null,
            bool? isFeatured = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _testimonials.AsQueryable();

                if (isActive.HasValue)
                    query = query.Where(t => t.IsActive == isActive.Value);

                if (isApproved.HasValue)
                    query = query.Where(t => t.IsApproved == isApproved.Value);

                if (isFeatured.HasValue)
                    query = query.Where(t => t.IsFeatured == isFeatured.Value);

                return query.Count();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<double> GetAverageRatingAsync(
            bool isActive = true,
            bool isApproved = true,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _testimonials.AsQueryable();

                if (isActive)
                    query = query.Where(t => t.IsActive);

                if (isApproved)
                    query = query.Where(t => t.IsApproved);

                var testimonials = query.ToList();
                return testimonials.Any() ? testimonials.Average(t => t.Rating) : 0.0;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<Dictionary<int, int>> GetRatingDistributionAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrCreateAsync(CACHE_KEY_RATING_DISTRIBUTION, async factory =>
            {
                factory.SetAbsoluteExpiration(_cacheExpiration);

                await _semaphore.WaitAsync(cancellationToken);
                try
                {
                    var result = new Dictionary<int, int>();

                    // Initialize all ratings from 1 to 5
                    for (int i = 1; i <= 5; i++)
                    {
                        result[i] = 0;
                    }

                    var activeApprovedTestimonials = _testimonials.Where(t => t.IsActive && t.IsApproved);
                    foreach (var group in activeApprovedTestimonials.GroupBy(t => t.Rating))
                    {
                        result[group.Key] = group.Count();
                    }

                    return result;
                }
                finally
                {
                    _semaphore.Release();
                }
            }) ?? new Dictionary<int, int>();
        }

        public async Task<Dictionary<DateTime, int>> GetStatisticsByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "month",
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var relevantTestimonials = _testimonials.Where(t =>
                    t.CreatedAt >= fromDate &&
                    t.CreatedAt <= toDate &&
                    t.IsActive).ToList();

                var result = new Dictionary<DateTime, int>();

                // Group testimonials by the specified period
                var groupedTestimonials = groupBy.ToLowerInvariant() switch
                {
                    "day" => relevantTestimonials.GroupBy(t => t.CreatedAt.Date),
                    "week" => relevantTestimonials.GroupBy(t => t.CreatedAt.Date.AddDays(-(int)t.CreatedAt.DayOfWeek)),
                    "month" => relevantTestimonials.GroupBy(t => new DateTime(t.CreatedAt.Year, t.CreatedAt.Month, 1)),
                    "year" => relevantTestimonials.GroupBy(t => new DateTime(t.CreatedAt.Year, 1, 1)),
                    _ => relevantTestimonials.GroupBy(t => t.CreatedAt.Date)
                };

                foreach (var group in groupedTestimonials)
                {
                    result[group.Key] = group.Count();
                }

                return result;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<ClientTestimonialSummary>> GetTopClientsByTestimonialCountAsync(
            int count = 10,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _testimonials.Where(t => t.IsActive && t.IsApproved)
                                   .GroupBy(t => new { t.ClientId, t.ClientName, t.ClientCompany })
                                   .Select(g => new ClientTestimonialSummary
                                   {
                                       ClientId = g.Key.ClientId ?? 0,
                                       ClientName = g.Key.ClientName,
                                       Company = g.Key.ClientCompany ?? "",
                                       TestimonialCount = g.Count(),
                                       AverageRating = g.Average(t => t.Rating),
                                       LastTestimonialDate = g.Max(t => t.CreatedAt)
                                   })
                                   .OrderByDescending(c => c.TestimonialCount)
                                   .ThenByDescending(c => c.AverageRating)
                                   .Take(count)
                                   .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Validation and Business Logic

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _testimonials.Any(t => t.Id == id);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> CanClientSubmitTestimonialAsync(int clientId, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                // Check if client has already submitted a testimonial in the last 30 days
                var recentTestimonials = _testimonials.Count(t =>
                    t.ClientId == clientId &&
                    t.CreatedAt >= DateTime.UtcNow.AddDays(-30));

                // Allow max 1 testimonial per 30 days per client
                return recentTestimonials < 1;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<ValidationResult> ValidateForApprovalAsync(int testimonialId, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var testimonial = _testimonials.FirstOrDefault(t => t.Id == testimonialId);
                var result = new ValidationResult { IsValid = true };

                if (testimonial == null)
                {
                    result.IsValid = false;
                    result.Issues.Add("Testimonial not found");
                    return result;
                }

                // Check content length
                if (string.IsNullOrWhiteSpace(testimonial.Content) || testimonial.Content.Length < 10)
                {
                    result.IsValid = false;
                    result.Issues.Add("Testimonial content is too short (minimum 10 characters)");
                }

                if (testimonial.Content.Length > 1000)
                {
                    result.Warnings.Add("Testimonial content is quite long (over 1000 characters)");
                }

                // Check client information
                if (string.IsNullOrWhiteSpace(testimonial.ClientName))
                {
                    result.IsValid = false;
                    result.Issues.Add("Client name is required");
                }

                if (string.IsNullOrWhiteSpace(testimonial.ClientEmail))
                {
                    result.Warnings.Add("Client email is missing");
                }

                // Check rating
                if (testimonial.Rating < 1 || testimonial.Rating > 5)
                {
                    result.IsValid = false;
                    result.Issues.Add("Rating must be between 1 and 5");
                }

                // Check for potential spam content
                var spamKeywords = new[] { "spam", "fake", "bot", "automated", "generated" };
                var contentLower = testimonial.Content.ToLowerInvariant();

                foreach (var keyword in spamKeywords)
                {
                    if (contentLower.Contains(keyword))
                    {
                        result.Warnings.Add($"Content contains potentially suspicious keyword: {keyword}");
                    }
                }

                // Check for duplicate content
                var duplicateCount = _testimonials.Count(t =>
                    t.Id != testimonialId &&
                    t.Content.Equals(testimonial.Content, StringComparison.OrdinalIgnoreCase));

                if (duplicateCount > 0)
                {
                    result.IsValid = false;
                    result.Issues.Add("Duplicate testimonial content detected");
                }

                // Check if client has too many testimonials
                var clientTestimonialCount = _testimonials.Count(t =>
                    t.ClientId == testimonial.ClientId &&
                    t.IsApproved &&
                    t.IsActive);

                if (clientTestimonialCount >= 3)
                {
                    result.Warnings.Add("Client has multiple approved testimonials");
                }

                // Add metadata
                result.Metadata["ContentLength"] = testimonial.Content.Length;
                result.Metadata["ClientTestimonialCount"] = clientTestimonialCount;
                result.Metadata["Rating"] = testimonial.Rating;

                return result;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<PagedResult<TestimonialDto>> GetPendingApprovalAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _testimonials.Where(t => !t.IsApproved && t.IsActive)
                                        .OrderBy(t => t.CreatedAt);

                var totalCount = query.Count();
                var items = query.Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .Select(MapToDto)
                                .ToList();

                return new PagedResult<TestimonialDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<int> ArchiveOldTestimonialsAsync(
            int olderThanDays = 365,
            bool excludeFeatured = true,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays);
                var count = 0;

                foreach (var testimonial in _testimonials.Where(t =>
                    t.IsActive &&
                    t.CreatedAt < cutoffDate &&
                    (!excludeFeatured || !t.IsFeatured)))
                {
                    testimonial.IsActive = false;
                    testimonial.UpdatedAt = DateTime.UtcNow;
                    count++;
                }

                if (count > 0)
                {
                    await SaveDataAsync();
                    _logger.LogInformation("Archived {Count} old testimonials", count);
                }

                return count;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Import/Export Operations

        public async Task<ImportResult<TestimonialDto>> ImportTestimonialsAsync(
            IEnumerable<Testimonial> testimonials,
            bool updateExisting = false,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var result = new ImportResult<TestimonialDto>();
                var testimonialsList = testimonials.ToList();
                result.TotalProcessed = testimonialsList.Count;

                foreach (var testimonial in testimonialsList)
                {
                    try
                    {
                        var existing = _testimonials.FirstOrDefault(t =>
                            t.ClientEmail.Equals(testimonial.ClientEmail, StringComparison.OrdinalIgnoreCase) &&
                            t.Content.Equals(testimonial.Content, StringComparison.OrdinalIgnoreCase));

                        if (existing != null)
                        {
                            if (updateExisting)
                            {
                                existing.ClientName = testimonial.ClientName;
                                existing.ClientTitle = testimonial.ClientTitle;
                                existing.ClientCompany = testimonial.ClientCompany;
                                existing.Rating = testimonial.Rating;
                                existing.ProjectName = testimonial.ProjectName;
                                existing.ProjectType = testimonial.ProjectType;
                                existing.Tags = testimonial.Tags;
                                existing.UpdatedAt = DateTime.UtcNow;

                                result.UpdatedCount++;
                                result.ImportedItems.Add(MapToDto(existing));
                            }
                            else
                            {
                                result.Warnings.Add($"Duplicate testimonial from {testimonial.ClientEmail} - skipped");
                            }
                        }
                        else
                        {
                            testimonial.Id = _testimonials.Any() ? _testimonials.Max(t => t.Id) + 1 : 1;
                            testimonial.CreatedAt = testimonial.CreatedAt == default ? DateTime.UtcNow : testimonial.CreatedAt;
                            testimonial.UpdatedAt = DateTime.UtcNow;

                            // Set defaults
                            if (!testimonial.IsActive)
                                testimonial.IsActive = true;

                            _testimonials.Add(testimonial);
                            result.CreatedCount++;
                            result.ImportedItems.Add(MapToDto(testimonial));
                        }

                        result.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.FailureCount++;
                        result.Errors.Add($"Failed to import testimonial from {testimonial.ClientEmail}: {ex.Message}");
                        _logger.LogError(ex, "Failed to import testimonial from {ClientEmail}", testimonial.ClientEmail);
                    }
                }

                if (result.SuccessCount > 0)
                {
                    await SaveDataAsync();
                }

                result.Statistics["ImportDate"] = DateTime.UtcNow;
                result.Statistics["UpdateExisting"] = updateExisting;
                result.Statistics["AverageRating"] = result.ImportedItems.Any()
                    ? result.ImportedItems.Average(t => t.Rating)
                    : 0.0;

                _logger.LogInformation("Import completed: {Success} successful, {Failed} failed, {Created} created, {Updated} updated",
                    result.SuccessCount, result.FailureCount, result.CreatedCount, result.UpdatedCount);

                return result;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<byte[]> ExportTestimonialsAsync(
            string format = "json",
            bool includeInactive = false,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _testimonials.AsQueryable();

                if (!includeInactive)
                    query = query.Where(t => t.IsActive);

                var testimonials = query.OrderByDescending(t => t.CreatedAt).ToList();

                return format.ToLowerInvariant() switch
                {
                    "csv" => ExportToCsv(testimonials),
                    "json" => ExportToJson(testimonials),
                    "xml" => ExportToXml(testimonials),
                    _ => throw new ArgumentException($"Unsupported export format: {format}")
                };
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Maps Testimonial entity to TestimonialDto
        /// </summary>
        private TestimonialDto MapToDto(Testimonial testimonial)
        {
            return new TestimonialDto
            {
                Id = testimonial.Id,
                ClientName = testimonial.ClientName,
                ClientTitle = testimonial.ClientTitle,
                ClientCompany = testimonial.ClientCompany,
                ClientEmail = testimonial.ClientEmail,
                ClientImage = testimonial.ClientImage,
                Content = testimonial.Content,
                Rating = testimonial.Rating,
                ProjectName = testimonial.ProjectName,
                ProjectType = testimonial.ProjectType,
                IsApproved = testimonial.IsApproved,
                IsFeatured = testimonial.IsFeatured,
                IsActive = testimonial.IsActive,
                CreatedAt = testimonial.CreatedAt,
                UpdatedAt = testimonial.UpdatedAt,
                ApprovedAt = testimonial.ApprovedAt,
                Tags = testimonial.Tags?.ToList() ?? new List<string>(),
                ClientId = testimonial.ClientId
            };
        }

        /// <summary>
        /// Export testimonials to CSV format
        /// </summary>
        private byte[] ExportToCsv(List<Testimonial> testimonials)
        {
            var sb = new StringBuilder();

            // CSV Header
            sb.AppendLine("Id,ClientName,ClientTitle,ClientCompany,ClientEmail,Content,Rating,ProjectName,ProjectType,IsApproved,IsFeatured,IsActive,CreatedAt,UpdatedAt,ApprovedAt,Tags");

            // CSV Data
            foreach (var testimonial in testimonials)
            {
                sb.AppendLine($"{testimonial.Id}," +
                            $"\"{EscapeCsvField(testimonial.ClientName)}\"," +
                            $"\"{EscapeCsvField(testimonial.ClientTitle)}\"," +
                            $"\"{EscapeCsvField(testimonial.ClientCompany)}\"," +
                            $"\"{testimonial.ClientEmail}\"," +
                            $"\"{EscapeCsvField(testimonial.Content)}\"," +
                            $"{testimonial.Rating}," +
                            $"\"{EscapeCsvField(testimonial.ProjectName)}\"," +
                            $"\"{EscapeCsvField(testimonial.ProjectType)}\"," +
                            $"{testimonial.IsApproved}," +
                            $"{testimonial.IsFeatured}," +
                            $"{testimonial.IsActive}," +
                            $"{testimonial.CreatedAt:yyyy-MM-dd HH:mm:ss}," +
                            $"{testimonial.UpdatedAt:yyyy-MM-dd HH:mm:ss}," +
                            $"{testimonial.ApprovedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""}," +
                            $"\"{string.Join(";", testimonial.Tags ?? new List<string>())}\"");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        /// <summary>
        /// Export testimonials to JSON format
        /// </summary>
        private byte[] ExportToJson(List<Testimonial> testimonials)
        {
            var json = JsonSerializer.Serialize(testimonials, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            return Encoding.UTF8.GetBytes(json);
        }

        /// <summary>
        /// Export testimonials to XML format
        /// </summary>
        private byte[] ExportToXml(List<Testimonial> testimonials)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<Testimonials>");

            foreach (var testimonial in testimonials)
            {
                sb.AppendLine("  <Testimonial>");
                sb.AppendLine($"    <Id>{testimonial.Id}</Id>");
                sb.AppendLine($"    <ClientName><![CDATA[{testimonial.ClientName}]]></ClientName>");
                sb.AppendLine($"    <ClientTitle><![CDATA[{testimonial.ClientTitle ?? ""}]]></ClientTitle>");
                sb.AppendLine($"    <ClientCompany><![CDATA[{testimonial.ClientCompany ?? ""}]]></ClientCompany>");
                sb.AppendLine($"    <ClientEmail>{testimonial.ClientEmail}</ClientEmail>");
                sb.AppendLine($"    <Content><![CDATA[{testimonial.Content}]]></Content>");
                sb.AppendLine($"    <Rating>{testimonial.Rating}</Rating>");
                sb.AppendLine($"    <ProjectName><![CDATA[{testimonial.ProjectName ?? ""}]]></ProjectName>");
                sb.AppendLine($"    <ProjectType><![CDATA[{testimonial.ProjectType ?? ""}]]></ProjectType>");
                sb.AppendLine($"    <IsApproved>{testimonial.IsApproved}</IsApproved>");
                sb.AppendLine($"    <IsFeatured>{testimonial.IsFeatured}</IsFeatured>");
                sb.AppendLine($"    <IsActive>{testimonial.IsActive}</IsActive>");
                sb.AppendLine($"    <CreatedAt>{testimonial.CreatedAt:yyyy-MM-ddTHH:mm:ss}</CreatedAt>");
                sb.AppendLine($"    <UpdatedAt>{testimonial.UpdatedAt:yyyy-MM-ddTHB:mm:ss}</UpdatedAt>");
                sb.AppendLine($"    <ApprovedAt>{testimonial.ApprovedAt?.ToString("yyyy-MM-ddTHH:mm:ss") ?? ""}</ApprovedAt>");
                sb.AppendLine("    <Tags>");
                foreach (var tag in testimonial.Tags ?? new List<string>())
                {
                    sb.AppendLine($"      <Tag><![CDATA[{tag}]]></Tag>");
                }
                sb.AppendLine("    </Tags>");
                sb.AppendLine("  </Testimonial>");
            }

            sb.AppendLine("</Testimonials>");
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        /// <summary>
        /// Escapes CSV field content
        /// </summary>
        private string EscapeCsvField(string? field)
        {
            if (string.IsNullOrEmpty(field))
                return "";

            return field.Replace("\"", "\"\"");
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            _semaphore?.Dispose();
        }

        #endregion
    }
}