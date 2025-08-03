using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using PortfolioSite.Data.Repositories.Interfaces;
using PortfolioSite.Models.Entities;
using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;
using System.Text.Json;
using System.Text;
using System.Globalization;

namespace PortfolioSite.Data.Repositories
{
    /// <summary>
    /// Repository implementation for managing contact request data operations
    /// Uses in-memory storage with JSON persistence for demonstration purposes
    /// In production, this would typically use Entity Framework or another ORM
    /// </summary>
    public class ContactRepository : IContactRepository
    {
        private readonly ILogger<ContactRepository> _logger;
        private readonly IMemoryCache _cache;
        private readonly string _dataFilePath;
        private readonly List<ContactRequest> _contacts;
        private readonly SemaphoreSlim _semaphore;
        private readonly List<string> _blacklistedEmails;
        private readonly List<string> _blacklistedIPs;
        private readonly Dictionary<string, List<DateTime>> _rateLimitTracker;

        // Cache keys
        private const string CACHE_KEY_ALL_CONTACTS = "all_contacts";
        private const string CACHE_KEY_STATISTICS = "contact_statistics";
        private const string CACHE_KEY_UNREAD_COUNT = "unread_count";
        private const string CACHE_KEY_STATUS_STATS = "status_statistics";
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

        public ContactRepository(ILogger<ContactRepository> logger, IMemoryCache cache)
        {
            _logger = logger;
            _cache = cache;
            _dataFilePath = Path.Combine("Data", "SeedData", "contacts.json");
            _contacts = new List<ContactRequest>();
            _semaphore = new SemaphoreSlim(1, 1);
            _blacklistedEmails = new List<string>();
            _blacklistedIPs = new List<string>();
            _rateLimitTracker = new Dictionary<string, List<DateTime>>();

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
                InitializeBlacklists();
                _logger.LogInformation("ContactRepository initialized with {Count} contacts", _contacts.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize ContactRepository");
                // Initialize with empty data if file loading fails
                await SeedInitialDataAsync();
            }
        }

        /// <summary>
        /// Load contact data from JSON file
        /// </summary>
        private async Task LoadDataAsync()
        {
            if (File.Exists(_dataFilePath))
            {
                var json = await File.ReadAllTextAsync(_dataFilePath);
                var contacts = JsonSerializer.Deserialize<List<ContactRequest>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (contacts != null)
                {
                    _contacts.Clear();
                    _contacts.AddRange(contacts);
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
            var seedContacts = new List<ContactRequest>
            {
                new ContactRequest
                {
                    Id = 1,
                    Name = "John Smith",
                    Email = "john.smith@example.com",
                    Subject = "Project Inquiry",
                    Message = "Hi, I'm interested in discussing a web development project. Could we schedule a call?",
                    Phone = "+1 (555) 123-4567",
                    Company = "Tech Solutions Inc",
                    Priority = ContactPriority.High,
                    Status = ContactStatus.New,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    IpAddress = "192.168.1.100",
                    UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36",
                    Source = "Website Contact Form",
                    IsRead = false
                },
                new ContactRequest
                {
                    Id = 2,
                    Name = "Sarah Johnson",
                    Email = "sarah.johnson@company.com",
                    Subject = "Portfolio Review",
                    Message = "I came across your portfolio and I'm impressed with your work. We have an upcoming project that might be a good fit.",
                    Phone = "+1 (555) 987-6543",
                    Company = "Digital Marketing Agency",
                    Priority = ContactPriority.Medium,
                    Status = ContactStatus.InProgress,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    IpAddress = "192.168.1.101",
                    UserAgent = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36",
                    Source = "LinkedIn",
                    IsRead = true,
                    ReadAt = DateTime.UtcNow.AddDays(-3).AddHours(2),
                    ReadBy = "Admin"
                },
                new ContactRequest
                {
                    Id = 3,
                    Name = "Mike Brown",
                    Email = "mike.brown@startup.co",
                    Subject = "Collaboration Opportunity",
                    Message = "We're a startup looking for a technical co-founder. Your background seems like a perfect match.",
                    Priority = ContactPriority.Low,
                    Status = ContactStatus.Resolved,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    IpAddress = "192.168.1.102",
                    UserAgent = "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36",
                    Source = "GitHub",
                    IsRead = true,
                    ReadAt = DateTime.UtcNow.AddDays(-9),
                    ReadBy = "Admin",
                    ResponseCount = 2,
                    LastResponseAt = DateTime.UtcNow.AddDays(-8)
                }
            };

            _contacts.AddRange(seedContacts);
            await SaveDataAsync();
        }

        /// <summary>
        /// Initialize blacklists with common spam patterns
        /// </summary>
        private void InitializeBlacklists()
        {
            _blacklistedEmails.AddRange(new[]
            {
                "spam@example.com",
                "test@test.com",
                "noreply@spam.com"
            });

            _blacklistedIPs.AddRange(new[]
            {
                "127.0.0.1", // Localhost for testing
                "0.0.0.0"
            });
        }

        /// <summary>
        /// Save contact data to JSON file
        /// </summary>
        private async Task SaveDataAsync()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_dataFilePath)!);
                var json = JsonSerializer.Serialize(_contacts, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                await File.WriteAllTextAsync(_dataFilePath, json);

                // Clear cache when data changes
                _cache.Remove(CACHE_KEY_ALL_CONTACTS);
                _cache.Remove(CACHE_KEY_STATISTICS);
                _cache.Remove(CACHE_KEY_UNREAD_COUNT);
                _cache.Remove(CACHE_KEY_STATUS_STATS);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save contact data to file");
            }
        }

        #endregion

        #region Read Operations

        public async Task<PagedResult<ContactRequestDto>> GetAllAsync(
            ContactStatus? status = null,
            ContactPriority? priority = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? searchTerm = null,
            int pageNumber = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _contacts.AsQueryable();

                // Apply filters
                if (status.HasValue)
                    query = query.Where(c => c.Status == status.Value);

                if (priority.HasValue)
                    query = query.Where(c => c.Priority == priority.Value);

                if (fromDate.HasValue)
                    query = query.Where(c => c.CreatedAt >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(c => c.CreatedAt <= toDate.Value);

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var searchLower = searchTerm.ToLowerInvariant();
                    query = query.Where(c =>
                        c.Name.ToLowerInvariant().Contains(searchLower) ||
                        c.Email.ToLowerInvariant().Contains(searchLower) ||
                        c.Subject.ToLowerInvariant().Contains(searchLower) ||
                        c.Message.ToLowerInvariant().Contains(searchLower) ||
                        (c.Company != null && c.Company.ToLowerInvariant().Contains(searchLower)));
                }

                // Order by priority and creation date
                query = query.OrderByDescending(c => c.Priority)
                            .ThenByDescending(c => c.CreatedAt);

                var totalCount = query.Count();
                var items = query.Skip((pageNumber - 1) * pageSize)
                                .Take(pageSize)
                                .Select(MapToDto)
                                .ToList();

                return new PagedResult<ContactRequestDto>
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

        public async Task<ContactRequestDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var contact = _contacts.FirstOrDefault(c => c.Id == id);
                return contact != null ? MapToDto(contact) : null;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<ContactRequestDto>> GetByEmailAsync(
            string email,
            bool includeArchived = false,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _contacts.Where(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

                if (!includeArchived)
                    query = query.Where(c => !c.IsArchived);

                return query.OrderByDescending(c => c.CreatedAt)
                           .Select(MapToDto)
                           .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<ContactRequestDto>> GetUnreadAsync(
            int count = 50,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _contacts.Where(c => !c.IsRead && !c.IsArchived)
                               .OrderByDescending(c => c.Priority)
                               .ThenByDescending(c => c.CreatedAt)
                               .Take(count)
                               .Select(MapToDto)
                               .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<PagedResult<ContactRequestDto>> GetByStatusAsync(
            ContactStatus status,
            int pageNumber = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            return await GetAllAsync(status: status, pageNumber: pageNumber, pageSize: pageSize, cancellationToken: cancellationToken);
        }

        public async Task<IEnumerable<ContactRequestDto>> GetHighPriorityAsync(CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _contacts.Where(c => c.Priority == ContactPriority.High && !c.IsArchived)
                               .OrderByDescending(c => c.CreatedAt)
                               .Select(MapToDto)
                               .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<ContactRequestDto>> GetRecentAsync(
            int hours = 24,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var cutoffTime = DateTime.UtcNow.AddHours(-hours);
                return _contacts.Where(c => c.CreatedAt >= cutoffTime && !c.IsArchived)
                               .OrderByDescending(c => c.CreatedAt)
                               .Select(MapToDto)
                               .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<PagedResult<ContactRequestDto>> SearchAsync(
            string searchTerm,
            int pageNumber = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            return await GetAllAsync(searchTerm: searchTerm, pageNumber: pageNumber, pageSize: pageSize, cancellationToken: cancellationToken);
        }

        public async Task<IEnumerable<ContactRequestDto>> GetRequiringFollowUpAsync(
            int daysSinceLastContact = 3,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var cutoffTime = DateTime.UtcNow.AddDays(-daysSinceLastContact);
                return _contacts.Where(c =>
                    c.Status == ContactStatus.InProgress &&
                    (c.LastResponseAt == null || c.LastResponseAt < cutoffTime) &&
                    !c.IsArchived)
                    .OrderByDescending(c => c.Priority)
                    .ThenBy(c => c.LastResponseAt ?? c.CreatedAt)
                    .Select(MapToDto)
                    .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Write Operations

        public async Task<ContactRequestDto> CreateAsync(ContactRequest contactRequest, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                // Generate new ID
                contactRequest.Id = _contacts.Any() ? _contacts.Max(c => c.Id) + 1 : 1;
                contactRequest.CreatedAt = DateTime.UtcNow;
                contactRequest.UpdatedAt = DateTime.UtcNow;

                // Set default values
                if (contactRequest.Status == default)
                    contactRequest.Status = ContactStatus.New;

                if (contactRequest.Priority == default)
                    contactRequest.Priority = ContactPriority.Medium;

                _contacts.Add(contactRequest);
                await SaveDataAsync();

                _logger.LogInformation("Created new contact request with ID {Id} from {Email}",
                    contactRequest.Id, contactRequest.Email);

                return MapToDto(contactRequest);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<ContactRequestDto> UpdateAsync(ContactRequest contactRequest, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var existingIndex = _contacts.FindIndex(c => c.Id == contactRequest.Id);
                if (existingIndex == -1)
                    throw new ArgumentException($"Contact request with ID {contactRequest.Id} not found");

                contactRequest.UpdatedAt = DateTime.UtcNow;
                _contacts[existingIndex] = contactRequest;
                await SaveDataAsync();

                _logger.LogInformation("Updated contact request with ID {Id}", contactRequest.Id);
                return MapToDto(contactRequest);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdateStatusAsync(
            int id,
            ContactStatus status,
            string? notes = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var contact = _contacts.FirstOrDefault(c => c.Id == id);
                if (contact == null)
                    return false;

                var oldStatus = contact.Status;
                contact.Status = status;
                contact.UpdatedAt = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(notes))
                {
                    contact.Notes = string.IsNullOrWhiteSpace(contact.Notes)
                        ? notes
                        : $"{contact.Notes}\n[{DateTime.UtcNow:yyyy-MM-dd HH:mm}] {notes}";
                }

                if (status == ContactStatus.Resolved || status == ContactStatus.Closed)
                {
                    contact.ResolvedAt = DateTime.UtcNow;
                }

                await SaveDataAsync();

                _logger.LogInformation("Updated contact {Id} status from {OldStatus} to {NewStatus}",
                    id, oldStatus, status);

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> UpdatePriorityAsync(
            int id,
            ContactPriority priority,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var contact = _contacts.FirstOrDefault(c => c.Id == id);
                if (contact == null)
                    return false;

                contact.Priority = priority;
                contact.UpdatedAt = DateTime.UtcNow;
                await SaveDataAsync();

                _logger.LogInformation("Updated contact {Id} priority to {Priority}", id, priority);
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> MarkAsReadAsync(
            int id,
            string? readBy = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var contact = _contacts.FirstOrDefault(c => c.Id == id);
                if (contact == null)
                    return false;

                contact.IsRead = true;
                contact.ReadAt = DateTime.UtcNow;
                contact.ReadBy = readBy;
                contact.UpdatedAt = DateTime.UtcNow;
                await SaveDataAsync();

                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<int> MarkBatchAsReadAsync(
            IEnumerable<int> ids,
            string? readBy = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var count = 0;
                var now = DateTime.UtcNow;

                foreach (var id in ids)
                {
                    var contact = _contacts.FirstOrDefault(c => c.Id == id);
                    if (contact != null && !contact.IsRead)
                    {
                        contact.IsRead = true;
                        contact.ReadAt = now;
                        contact.ReadBy = readBy;
                        contact.UpdatedAt = now;
                        count++;
                    }
                }

                if (count > 0)
                {
                    await SaveDataAsync();
                    _logger.LogInformation("Marked {Count} contacts as read by {ReadBy}", count, readBy);
                }

                return count;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> AddResponseAsync(
            int contactId,
            string response,
            string respondedBy,
            bool isInternal = false,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var contact = _contacts.FirstOrDefault(c => c.Id == contactId);
                if (contact == null)
                    return false;

                var responseEntry = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm}] {respondedBy}{(isInternal ? " (Internal)" : "")}: {response}";

                contact.Responses = string.IsNullOrWhiteSpace(contact.Responses)
                    ? responseEntry
                    : $"{contact.Responses}\n{responseEntry}";

                contact.ResponseCount++;
                contact.LastResponseAt = DateTime.UtcNow;
                contact.UpdatedAt = DateTime.UtcNow;

                // Auto-mark as read when responding
                if (!contact.IsRead)
                {
                    contact.IsRead = true;
                    contact.ReadAt = DateTime.UtcNow;
                    contact.ReadBy = respondedBy;
                }

                await SaveDataAsync();

                _logger.LogInformation("Added response to contact {Id} by {RespondedBy}", contactId, respondedBy);
                return true;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> ArchiveAsync(
            int id,
            string? archiveReason = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var contact = _contacts.FirstOrDefault(c => c.Id == id);
                if (contact == null)
                    return false;

                contact.IsArchived = true;
                contact.ArchivedAt = DateTime.UtcNow;
                contact.ArchiveReason = archiveReason;
                contact.UpdatedAt = DateTime.UtcNow;
                await SaveDataAsync();

                _logger.LogInformation("Archived contact {Id} with reason: {Reason}", id, archiveReason);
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
                var contact = _contacts.FirstOrDefault(c => c.Id == id);
                if (contact == null)
                    return false;

                _contacts.Remove(contact);
                await SaveDataAsync();

                _logger.LogInformation("Permanently deleted contact {Id}", id);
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

                for (int i = _contacts.Count - 1; i >= 0; i--)
                {
                    if (idsToDelete.Contains(_contacts[i].Id))
                    {
                        _contacts.RemoveAt(i);
                        count++;
                    }
                }

                if (count > 0)
                {
                    await SaveDataAsync();
                    _logger.LogInformation("Permanently deleted {Count} contacts", count);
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
            ContactStatus? status = null,
            ContactPriority? priority = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _contacts.AsQueryable();

                if (status.HasValue)
                    query = query.Where(c => c.Status == status.Value);

                if (priority.HasValue)
                    query = query.Where(c => c.Priority == priority.Value);

                if (fromDate.HasValue)
                    query = query.Where(c => c.CreatedAt >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(c => c.CreatedAt <= toDate.Value);

                return query.Count();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrCreateAsync(CACHE_KEY_UNREAD_COUNT, async factory =>
            {
                factory.SetAbsoluteExpiration(_cacheExpiration);

                await _semaphore.WaitAsync(cancellationToken);
                try
                {
                    return _contacts.Count(c => !c.IsRead && !c.IsArchived);
                }
                finally
                {
                    _semaphore.Release();
                }
            }) ?? 0;
        }

        public async Task<Dictionary<ContactStatus, int>> GetStatusStatisticsAsync(CancellationToken cancellationToken = default)
        {
            return await _cache.GetOrCreateAsync(CACHE_KEY_STATUS_STATS, async factory =>
            {
                factory.SetAbsoluteExpiration(_cacheExpiration);

                await _semaphore.WaitAsync(cancellationToken);
                try
                {
                    return _contacts.Where(c => !c.IsArchived)
                                   .GroupBy(c => c.Status)
                                   .ToDictionary(g => g.Key, g => g.Count());
                }
                finally
                {
                    _semaphore.Release();
                }
            }) ?? new Dictionary<ContactStatus, int>();
        }

        public async Task<Dictionary<ContactPriority, int>> GetPriorityStatisticsAsync(CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _contacts.Where(c => !c.IsArchived)
                               .GroupBy(c => c.Priority)
                               .ToDictionary(g => g.Key, g => g.Count());
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<Dictionary<DateTime, ContactStatistics>> GetStatisticsByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day",
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var relevantContacts = _contacts.Where(c => c.CreatedAt >= fromDate && c.CreatedAt <= toDate).ToList();
                var result = new Dictionary<DateTime, ContactStatistics>();

                // Group contacts by the specified period
                var groupedContacts = groupBy.ToLowerInvariant() switch
                {
                    "day" => relevantContacts.GroupBy(c => c.CreatedAt.Date),
                    "week" => relevantContacts.GroupBy(c => c.CreatedAt.Date.AddDays(-(int)c.CreatedAt.DayOfWeek)),
                    "month" => relevantContacts.GroupBy(c => new DateTime(c.CreatedAt.Year, c.CreatedAt.Month, 1)),
                    "year" => relevantContacts.GroupBy(c => new DateTime(c.CreatedAt.Year, 1, 1)),
                    _ => relevantContacts.GroupBy(c => c.CreatedAt.Date)
                };

                foreach (var group in groupedContacts)
                {
                    var contacts = group.ToList();
                    var statistics = new ContactStatistics
                    {
                        Period = group.Key,
                        TotalRequests = contacts.Count,
                        NewRequests = contacts.Count(c => c.Status == ContactStatus.New),
                        InProgressRequests = contacts.Count(c => c.Status == ContactStatus.InProgress),
                        ResolvedRequests = contacts.Count(c => c.Status == ContactStatus.Resolved),
                        ClosedRequests = contacts.Count(c => c.Status == ContactStatus.Closed),
                        PriorityBreakdown = contacts.GroupBy(c => c.Priority)
                                                   .ToDictionary(g => g.Key, g => g.Count())
                    };

                    // Calculate average response time for contacts with responses
                    var contactsWithResponses = contacts.Where(c => c.LastResponseAt.HasValue).ToList();
                    if (contactsWithResponses.Any())
                    {
                        statistics.AverageResponseTime = contactsWithResponses
                            .Average(c => (c.LastResponseAt!.Value - c.CreatedAt).TotalHours);
                    }

                    result[group.Key] = statistics;
                }

                return result;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<double> GetAverageResponseTimeAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _contacts.Where(c => c.LastResponseAt.HasValue).AsQueryable();

                if (fromDate.HasValue)
                    query = query.Where(c => c.CreatedAt >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(c => c.CreatedAt <= toDate.Value);

                var contactsWithResponses = query.ToList();
                if (!contactsWithResponses.Any())
                    return 0;

                return contactsWithResponses.Average(c => (c.LastResponseAt!.Value - c.CreatedAt).TotalHours);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<IEnumerable<SubjectFrequency>> GetTopInquirySubjectsAsync(
            int count = 10,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var totalContacts = _contacts.Count(c => !c.IsArchived);
                if (totalContacts == 0)
                    return Enumerable.Empty<SubjectFrequency>();

                return _contacts.Where(c => !c.IsArchived && !string.IsNullOrWhiteSpace(c.Subject))
                               .GroupBy(c => c.Subject.Trim())
                               .OrderByDescending(g => g.Count())
                               .Take(count)
                               .Select(g => new SubjectFrequency
                               {
                                   Subject = g.Key,
                                   Count = g.Count(),
                                   Percentage = (double)g.Count() / totalContacts * 100,
                                   Keywords = ExtractKeywords(g.Key)
                               })
                               .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<Dictionary<string, int>> GetContactSourceStatisticsAsync(CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                return _contacts.Where(c => !c.IsArchived && !string.IsNullOrWhiteSpace(c.Source))
                               .GroupBy(c => c.Source!)
                               .ToDictionary(g => g.Key, g => g.Count());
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
                return _contacts.Any(c => c.Id == id);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> IsRateLimitExceededAsync(
            string email,
            int timeWindowHours = 24,
            int maxSubmissions = 5,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var cutoffTime = DateTime.UtcNow.AddHours(-timeWindowHours);
                var recentSubmissions = _contacts.Count(c =>
                    c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                    c.CreatedAt >= cutoffTime);

                // Also check in-memory rate limit tracker for more accurate real-time tracking
                if (_rateLimitTracker.TryGetValue(email.ToLowerInvariant(), out var submissions))
                {
                    submissions.RemoveAll(s => s < cutoffTime);
                    recentSubmissions = Math.Max(recentSubmissions, submissions.Count);
                }

                return recentSubmissions >= maxSubmissions;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> IsBlacklistedAsync(
            string? email = null,
            string? ipAddress = null,
            CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask; // Async for consistency with interface

            if (!string.IsNullOrWhiteSpace(email) &&
                _blacklistedEmails.Any(be => be.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (!string.IsNullOrWhiteSpace(ipAddress) &&
                _blacklistedIPs.Any(bi => bi.Equals(ipAddress, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            return false;
        }

        public async Task<SpamValidationResult> ValidateForSpamAsync(
            ContactRequest contactRequest,
            CancellationToken cancellationToken = default)
        {
            await Task.CompletedTask; // Async for consistency with interface

            var result = new SpamValidationResult();
            var spamScore = 0.0;
            var indicators = new List<string>();

            // Check for common spam patterns
            var message = contactRequest.Message?.ToLowerInvariant() ?? "";
            var subject = contactRequest.Subject?.ToLowerInvariant() ?? "";
            var name = contactRequest.Name?.ToLowerInvariant() ?? "";

            // Suspicious patterns
            var spamKeywords = new[] { "viagra", "casino", "lottery", "winner", "congratulations",
                                     "urgent", "act now", "limited time", "click here", "free money" };

            foreach (var keyword in spamKeywords)
            {
                if (message.Contains(keyword) || subject.Contains(keyword))
                {
                    spamScore += 0.3;
                    indicators.Add($"Contains spam keyword: '{keyword}'");
                }
            }

            // Check for excessive links
            var linkCount = System.Text.RegularExpressions.Regex.Matches(message, @"https?://").Count;
            if (linkCount > 3)
            {
                spamScore += 0.4;
                indicators.Add($"Too many links: {linkCount}");
            }

            // Check for suspicious email patterns
            if (contactRequest.Email?.Contains("@tempmail.") == true ||
                contactRequest.Email?.Contains("@10minutemail.") == true)
            {
                spamScore += 0.5;
                indicators.Add("Temporary email address detected");
            }

            // Check for repeated characters
            if (System.Text.RegularExpressions.Regex.IsMatch(message, @"(.)\1{4,}"))
            {
                spamScore += 0.2;
                indicators.Add("Excessive repeated characters");
            }

            // Check for all caps
            if (message.Length > 10 && message.ToUpperInvariant() == message && message.Any(char.IsLetter))
            {
                spamScore += 0.2;
                indicators.Add("Message in all caps");
            }

            // Check for gibberish name
            if (name.Length > 2 && !System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z\s\-\.]+$"))
            {
                spamScore += 0.3;
                indicators.Add("Suspicious name format");
            }

            result.SpamScore = Math.Min(spamScore, 1.0);
            result.IsSpam = spamScore >= 0.7;
            result.SpamIndicators = indicators;

            if (result.IsSpam)
            {
                result.RecommendedAction = "Block or require manual review";
            }
            else if (spamScore >= 0.4)
            {
                result.RecommendedAction = "Flag for review";
                result.Warnings.Add("Moderate spam indicators detected");
            }
            else
            {
                result.RecommendedAction = "Allow";
            }

            return result;
        }

        public async Task<IEnumerable<ContactRequestDto>> FindSimilarRequestsAsync(
            ContactRequest contactRequest,
            double similarityThreshold = 0.8,
            int maxResults = 5,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var similarRequests = new List<(ContactRequest contact, double similarity)>();

                foreach (var existing in _contacts.Where(c => c.Id != contactRequest.Id))
                {
                    var similarity = CalculateSimilarity(contactRequest, existing);
                    if (similarity >= similarityThreshold)
                    {
                        similarRequests.Add((existing, similarity));
                    }
                }

                return similarRequests.OrderByDescending(x => x.similarity)
                                     .Take(maxResults)
                                     .Select(x => MapToDto(x.contact))
                                     .ToList();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Maintenance and Cleanup

        public async Task<int> ArchiveOldRequestsAsync(
            int olderThanDays = 365,
            IEnumerable<ContactStatus>? statusesToArchive = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays);
                var defaultStatuses = new[] { ContactStatus.Resolved, ContactStatus.Closed };
                var allowedStatuses = statusesToArchive?.ToList() ?? defaultStatuses;

                var count = 0;
                var now = DateTime.UtcNow;

                foreach (var contact in _contacts.Where(c =>
                    !c.IsArchived &&
                    c.CreatedAt < cutoffDate &&
                    allowedStatuses.Contains(c.Status)))
                {
                    contact.IsArchived = true;
                    contact.ArchivedAt = now;
                    contact.ArchiveReason = $"Auto-archived: older than {olderThanDays} days";
                    contact.UpdatedAt = now;
                    count++;
                }

                if (count > 0)
                {
                    await SaveDataAsync();
                    _logger.LogInformation("Auto-archived {Count} old contact requests", count);
                }

                return count;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<int> PurgeArchivedRequestsAsync(
            int olderThanDays = 1095,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays);
                var count = 0;

                for (int i = _contacts.Count - 1; i >= 0; i--)
                {
                    var contact = _contacts[i];
                    if (contact.IsArchived &&
                        contact.ArchivedAt.HasValue &&
                        contact.ArchivedAt.Value < cutoffDate)
                    {
                        _contacts.RemoveAt(i);
                        count++;
                    }
                }

                if (count > 0)
                {
                    await SaveDataAsync();
                    _logger.LogInformation("Purged {Count} archived contact requests", count);
                }

                return count;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<int> UpdateSpamScoresAsync(
            int batchSize = 100,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var contactsToUpdate = _contacts.Where(c => c.SpamScore == null || c.SpamScore == 0)
                                               .Take(batchSize)
                                               .ToList();

                var count = 0;
                foreach (var contact in contactsToUpdate)
                {
                    var validation = await ValidateForSpamAsync(contact, cancellationToken);
                    contact.SpamScore = validation.SpamScore;
                    contact.UpdatedAt = DateTime.UtcNow;
                    count++;
                }

                if (count > 0)
                {
                    await SaveDataAsync();
                    _logger.LogInformation("Updated spam scores for {Count} contact requests", count);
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

        public async Task<byte[]> ExportContactRequestsAsync(
            string format = "csv",
            bool includeArchived = false,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var query = _contacts.AsQueryable();

                if (!includeArchived)
                    query = query.Where(c => !c.IsArchived);

                if (fromDate.HasValue)
                    query = query.Where(c => c.CreatedAt >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(c => c.CreatedAt <= toDate.Value);

                var contacts = query.OrderByDescending(c => c.CreatedAt).ToList();

                return format.ToLowerInvariant() switch
                {
                    "csv" => ExportToCsv(contacts),
                    "json" => ExportToJson(contacts),
                    "xml" => ExportToXml(contacts),
                    _ => throw new ArgumentException($"Unsupported export format: {format}")
                };
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<ImportResult<ContactRequestDto>> ImportContactRequestsAsync(
            IEnumerable<ContactRequest> contactRequests,
            bool updateExisting = false,
            CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                var result = new ImportResult<ContactRequestDto>();
                var requestsList = contactRequests.ToList();
                result.TotalProcessed = requestsList.Count;

                foreach (var request in requestsList)
                {
                    try
                    {
                        var existing = _contacts.FirstOrDefault(c =>
                            c.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase) &&
                            c.CreatedAt.Date == request.CreatedAt.Date &&
                            c.Subject == request.Subject);

                        if (existing != null)
                        {
                            if (updateExisting)
                            {
                                existing.Name = request.Name;
                                existing.Message = request.Message;
                                existing.Phone = request.Phone;
                                existing.Company = request.Company;
                                existing.Priority = request.Priority;
                                existing.Status = request.Status;
                                existing.UpdatedAt = DateTime.UtcNow;

                                result.UpdatedCount++;
                                result.ImportedItems.Add(MapToDto(existing));
                            }
                            else
                            {
                                result.Warnings.Add($"Duplicate contact request from {request.Email} on {request.CreatedAt:yyyy-MM-dd} - skipped");
                            }
                        }
                        else
                        {
                            request.Id = _contacts.Any() ? _contacts.Max(c => c.Id) + 1 : 1;
                            request.CreatedAt = request.CreatedAt == default ? DateTime.UtcNow : request.CreatedAt;
                            request.UpdatedAt = DateTime.UtcNow;

                            _contacts.Add(request);
                            result.CreatedCount++;
                            result.ImportedItems.Add(MapToDto(request));
                        }

                        result.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.FailureCount++;
                        result.Errors.Add($"Failed to import contact from {request.Email}: {ex.Message}");
                        _logger.LogError(ex, "Failed to import contact request from {Email}", request.Email);
                    }
                }

                if (result.SuccessCount > 0)
                {
                    await SaveDataAsync();
                }

                result.Statistics["ImportDate"] = DateTime.UtcNow;
                result.Statistics["UpdateExisting"] = updateExisting;

                _logger.LogInformation("Import completed: {Success} successful, {Failed} failed, {Created} created, {Updated} updated",
                    result.SuccessCount, result.FailureCount, result.CreatedCount, result.UpdatedCount);

                return result;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Maps ContactRequest entity to ContactRequestDto
        /// </summary>
        private ContactRequestDto MapToDto(ContactRequest contact)
        {
            return new ContactRequestDto
            {
                Id = contact.Id,
                Name = contact.Name,
                Email = contact.Email,
                Subject = contact.Subject,
                Message = contact.Message,
                Phone = contact.Phone,
                Company = contact.Company,
                Priority = contact.Priority,
                Status = contact.Status,
                CreatedAt = contact.CreatedAt,
                UpdatedAt = contact.UpdatedAt,
                IsRead = contact.IsRead,
                ReadAt = contact.ReadAt,
                ReadBy = contact.ReadBy,
                ResponseCount = contact.ResponseCount,
                LastResponseAt = contact.LastResponseAt,
                ResolvedAt = contact.ResolvedAt,
                Source = contact.Source,
                SpamScore = contact.SpamScore,
                IsArchived = contact.IsArchived,
                ArchivedAt = contact.ArchivedAt,
                Notes = contact.Notes
            };
        }

        /// <summary>
        /// Calculates similarity between two contact requests
        /// </summary>
        private double CalculateSimilarity(ContactRequest request1, ContactRequest request2)
        {
            var similarities = new List<double>();

            // Email similarity (exact match)
            similarities.Add(request1.Email.Equals(request2.Email, StringComparison.OrdinalIgnoreCase) ? 1.0 : 0.0);

            // Subject similarity
            similarities.Add(CalculateStringSimilarity(request1.Subject, request2.Subject));

            // Message similarity
            similarities.Add(CalculateStringSimilarity(request1.Message, request2.Message));

            // Name similarity
            similarities.Add(CalculateStringSimilarity(request1.Name, request2.Name));

            // Time proximity (within 24 hours gets higher similarity)
            var timeDiff = Math.Abs((request1.CreatedAt - request2.CreatedAt).TotalHours);
            var timeSimilarity = timeDiff <= 24 ? 1.0 - (timeDiff / 24.0) : 0.0;
            similarities.Add(timeSimilarity);

            return similarities.Average();
        }

        /// <summary>
        /// Calculates similarity between two strings using Levenshtein distance
        /// </summary>
        private double CalculateStringSimilarity(string? str1, string? str2)
        {
            if (string.IsNullOrWhiteSpace(str1) && string.IsNullOrWhiteSpace(str2))
                return 1.0;

            if (string.IsNullOrWhiteSpace(str1) || string.IsNullOrWhiteSpace(str2))
                return 0.0;

            str1 = str1.ToLowerInvariant().Trim();
            str2 = str2.ToLowerInvariant().Trim();

            if (str1 == str2)
                return 1.0;

            var maxLength = Math.Max(str1.Length, str2.Length);
            if (maxLength == 0)
                return 1.0;

            var distance = LevenshteinDistance(str1, str2);
            return 1.0 - (double)distance / maxLength;
        }

        /// <summary>
        /// Calculates Levenshtein distance between two strings
        /// </summary>
        private int LevenshteinDistance(string str1, string str2)
        {
            var matrix = new int[str1.Length + 1, str2.Length + 1];

            for (int i = 0; i <= str1.Length; i++)
                matrix[i, 0] = i;

            for (int j = 0; j <= str2.Length; j++)
                matrix[0, j] = j;

            for (int i = 1; i <= str1.Length; i++)
            {
                for (int j = 1; j <= str2.Length; j++)
                {
                    var cost = str1[i - 1] == str2[j - 1] ? 0 : 1;
                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }

            return matrix[str1.Length, str2.Length];
        }

        /// <summary>
        /// Extracts keywords from a subject line
        /// </summary>
        private List<string> ExtractKeywords(string subject)
        {
            if (string.IsNullOrWhiteSpace(subject))
                return new List<string>();

            var stopWords = new HashSet<string> { "the", "a", "an", "and", "or", "but", "in", "on", "at", "to", "for", "of", "with", "by", "is", "are", "was", "were", "be", "been", "have", "has", "had", "do", "does", "did", "will", "would", "could", "should", "may", "might", "can", "about", "project", "inquiry", "question", "help", "request" };

            return subject.ToLowerInvariant()
                         .Split(new[] { ' ', ',', '.', '!', '?', ';', ':', '-', '_' }, StringSplitOptions.RemoveEmptyEntries)
                         .Where(word => word.Length > 2 && !stopWords.Contains(word))
                         .Distinct()
                         .ToList();
        }

        /// <summary>
        /// Export contacts to CSV format
        /// </summary>
        private byte[] ExportToCsv(List<ContactRequest> contacts)
        {
            var sb = new StringBuilder();

            // CSV Header
            sb.AppendLine("Id,Name,Email,Subject,Message,Phone,Company,Priority,Status,CreatedAt,UpdatedAt,IsRead,ReadAt,ReadBy,ResponseCount,LastResponseAt,ResolvedAt,Source,SpamScore,IsArchived,ArchivedAt");

            // CSV Data
            foreach (var contact in contacts)
            {
                sb.AppendLine($"{contact.Id}," +
                            $"\"{EscapeCsvField(contact.Name)}\"," +
                            $"\"{contact.Email}\"," +
                            $"\"{EscapeCsvField(contact.Subject)}\"," +
                            $"\"{EscapeCsvField(contact.Message)}\"," +
                            $"\"{contact.Phone ?? ""}\"," +
                            $"\"{EscapeCsvField(contact.Company)}\"," +
                            $"{contact.Priority}," +
                            $"{contact.Status}," +
                            $"{contact.CreatedAt:yyyy-MM-dd HH:mm:ss}," +
                            $"{contact.UpdatedAt:yyyy-MM-dd HH:mm:ss}," +
                            $"{contact.IsRead}," +
                            $"{contact.ReadAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""}," +
                            $"\"{contact.ReadBy ?? ""}\"," +
                            $"{contact.ResponseCount}," +
                            $"{contact.LastResponseAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""}," +
                            $"{contact.ResolvedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""}," +
                            $"\"{contact.Source ?? ""}\"," +
                            $"{contact.SpamScore ?? 0}," +
                            $"{contact.IsArchived}," +
                            $"{contact.ArchivedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? ""}");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        /// <summary>
        /// Export contacts to JSON format
        /// </summary>
        private byte[] ExportToJson(List<ContactRequest> contacts)
        {
            var json = JsonSerializer.Serialize(contacts, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            return Encoding.UTF8.GetBytes(json);
        }

        /// <summary>
        /// Export contacts to XML format
        /// </summary>
        private byte[] ExportToXml(List<ContactRequest> contacts)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<ContactRequests>");

            foreach (var contact in contacts)
            {
                sb.AppendLine("  <ContactRequest>");
                sb.AppendLine($"    <Id>{contact.Id}</Id>");
                sb.AppendLine($"    <Name><![CDATA[{contact.Name}]]></Name>");
                sb.AppendLine($"    <Email>{contact.Email}</Email>");
                sb.AppendLine($"    <Subject><![CDATA[{contact.Subject}]]></Subject>");
                sb.AppendLine($"    <Message><![CDATA[{contact.Message}]]></Message>");
                sb.AppendLine($"    <Phone>{contact.Phone ?? ""}</Phone>");
                sb.AppendLine($"    <Company><![CDATA[{contact.Company ?? ""}]]></Company>");
                sb.AppendLine($"    <Priority>{contact.Priority}</Priority>");
                sb.AppendLine($"    <Status>{contact.Status}</Status>");
                sb.AppendLine($"    <CreatedAt>{contact.CreatedAt:yyyy-MM-ddTHH:mm:ss}</CreatedAt>");
                sb.AppendLine($"    <UpdatedAt>{contact.UpdatedAt:yyyy-MM-ddTHH:mm:ss}</UpdatedAt>");
                sb.AppendLine($"    <IsRead>{contact.IsRead}</IsRead>");
                sb.AppendLine($"    <ReadAt>{contact.ReadAt?.ToString("yyyy-MM-ddTHH:mm:ss") ?? ""}</ReadAt>");
                sb.AppendLine($"    <ReadBy><![CDATA[{contact.ReadBy ?? ""}]]></ReadBy>");
                sb.AppendLine($"    <ResponseCount>{contact.ResponseCount}</ResponseCount>");
                sb.AppendLine($"    <LastResponseAt>{contact.LastResponseAt?.ToString("yyyy-MM-ddTHH:mm:ss") ?? ""}</LastResponseAt>");
                sb.AppendLine($"    <ResolvedAt>{contact.ResolvedAt?.ToString("yyyy-MM-ddTHH:mm:ss") ?? ""}</ResolvedAt>");
                sb.AppendLine($"    <Source><![CDATA[{contact.Source ?? ""}]]></Source>");
                sb.AppendLine($"    <SpamScore>{contact.SpamScore ?? 0}</SpamScore>");
                sb.AppendLine($"    <IsArchived>{contact.IsArchived}</IsArchived>");
                sb.AppendLine($"    <ArchivedAt>{contact.ArchivedAt?.ToString("yyyy-MM-ddTHH:mm:ss") ?? ""}</ArchivedAt>");
                sb.AppendLine("  </ContactRequest>");
            }

            sb.AppendLine("</ContactRequests>");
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