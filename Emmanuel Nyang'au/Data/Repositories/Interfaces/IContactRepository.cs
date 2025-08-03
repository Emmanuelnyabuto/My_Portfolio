using PortfolioSite.Models.Entities;
using PortfolioSite.Models.DTOs;
using PortfolioSite.Models.Enums;

namespace PortfolioSite.Data.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for managing contact request data operations
    /// Provides methods for handling contact form submissions, inquiries, and communication tracking
    /// </summary>
    public interface IContactRepository
    {
        #region Read Operations

        /// <summary>
        /// Gets all contact requests with optional filtering and pagination
        /// </summary>
        /// <param name="status">Filter by contact request status</param>
        /// <param name="priority">Filter by priority level</param>
        /// <param name="fromDate">Filter requests from this date</param>
        /// <param name="toDate">Filter requests to this date</param>
        /// <param name="searchTerm">Search in name, email, or message content</param>
        /// <param name="pageNumber">Page number for pagination (1-based)</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Paginated list of contact requests</returns>
        Task<PagedResult<ContactRequestDto>> GetAllAsync(
            ContactStatus? status = null,
            ContactPriority? priority = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string? searchTerm = null,
            int pageNumber = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a contact request by its unique identifier
        /// </summary>
        /// <param name="id">Contact request identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Contact request if found, null otherwise</returns>
        Task<ContactRequestDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets contact requests by email address
        /// </summary>
        /// <param name="email">Email address to search for</param>
        /// <param name="includeArchived">Whether to include archived requests</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of contact requests from the email</returns>
        Task<IEnumerable<ContactRequestDto>> GetByEmailAsync(
            string email,
            bool includeArchived = false,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets unread contact requests ordered by priority and date
        /// </summary>
        /// <param name="count">Maximum number of requests to return</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of unread contact requests</returns>
        Task<IEnumerable<ContactRequestDto>> GetUnreadAsync(
            int count = 50,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets contact requests by status
        /// </summary>
        /// <param name="status">Contact request status</param>
        /// <param name="pageNumber">Page number for pagination</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Paginated list of contact requests with specified status</returns>
        Task<PagedResult<ContactRequestDto>> GetByStatusAsync(
            ContactStatus status,
            int pageNumber = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets high priority contact requests requiring immediate attention
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of high priority contact requests</returns>
        Task<IEnumerable<ContactRequestDto>> GetHighPriorityAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets recent contact requests within specified timeframe
        /// </summary>
        /// <param name="hours">Number of hours to look back</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of recent contact requests</returns>
        Task<IEnumerable<ContactRequestDto>> GetRecentAsync(
            int hours = 24,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Searches contact requests by content
        /// </summary>
        /// <param name="searchTerm">Term to search for in name, email, subject, or message</param>
        /// <param name="pageNumber">Page number for pagination</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Paginated search results</returns>
        Task<PagedResult<ContactRequestDto>> SearchAsync(
            string searchTerm,
            int pageNumber = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets contact requests that need follow-up
        /// </summary>
        /// <param name="daysSinceLastContact">Days since last response</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of contact requests needing follow-up</returns>
        Task<IEnumerable<ContactRequestDto>> GetRequiringFollowUpAsync(
            int daysSinceLastContact = 3,
            CancellationToken cancellationToken = default);

        #endregion

        #region Write Operations

        /// <summary>
        /// Creates a new contact request
        /// </summary>
        /// <param name="contactRequest">Contact request to create</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Created contact request with generated ID</returns>
        Task<ContactRequestDto> CreateAsync(ContactRequest contactRequest, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing contact request
        /// </summary>
        /// <param name="contactRequest">Contact request with updated data</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Updated contact request</returns>
        Task<ContactRequestDto> UpdateAsync(ContactRequest contactRequest, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates contact request status
        /// </summary>
        /// <param name="id">Contact request identifier</param>
        /// <param name="status">New status</param>
        /// <param name="notes">Optional status change notes</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if update successful, false otherwise</returns>
        Task<bool> UpdateStatusAsync(
            int id,
            ContactStatus status,
            string? notes = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates contact request priority
        /// </summary>
        /// <param name="id">Contact request identifier</param>
        /// <param name="priority">New priority level</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if update successful, false otherwise</returns>
        Task<bool> UpdatePriorityAsync(
            int id,
            ContactPriority priority,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Marks contact request as read
        /// </summary>
        /// <param name="id">Contact request identifier</param>
        /// <param name="readBy">User who read the request</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if update successful, false otherwise</returns>
        Task<bool> MarkAsReadAsync(
            int id,
            string? readBy = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Marks multiple contact requests as read
        /// </summary>
        /// <param name="ids">Collection of contact request identifiers</param>
        /// <param name="readBy">User who read the requests</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of requests marked as read</returns>
        Task<int> MarkBatchAsReadAsync(
            IEnumerable<int> ids,
            string? readBy = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a response/note to a contact request
        /// </summary>
        /// <param name="contactId">Contact request identifier</param>
        /// <param name="response">Response content</param>
        /// <param name="respondedBy">User who responded</param>
        /// <param name="isInternal">Whether this is an internal note</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if response added successfully, false otherwise</returns>
        Task<bool> AddResponseAsync(
            int contactId,
            string response,
            string respondedBy,
            bool isInternal = false,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Archives a contact request (soft delete)
        /// </summary>
        /// <param name="id">Contact request identifier</param>
        /// <param name="archiveReason">Reason for archiving</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if archiving successful, false otherwise</returns>
        Task<bool> ArchiveAsync(
            int id,
            string? archiveReason = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a contact request permanently
        /// </summary>
        /// <param name="id">Contact request identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if deletion successful, false otherwise</returns>
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes multiple contact requests permanently
        /// </summary>
        /// <param name="ids">Collection of contact request identifiers</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of contact requests deleted</returns>
        Task<int> DeleteBatchAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

        #endregion

        #region Statistics and Analytics

        /// <summary>
        /// Gets total count of contact requests with optional filtering
        /// </summary>
        /// <param name="status">Filter by status</param>
        /// <param name="priority">Filter by priority</param>
        /// <param name="fromDate">Filter from date</param>
        /// <param name="toDate">Filter to date</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Total count of contact requests</returns>
        Task<int> GetTotalCountAsync(
            ContactStatus? status = null,
            ContactPriority? priority = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets count of unread contact requests
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of unread contact requests</returns>
        Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets contact request statistics by status
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Dictionary with status as key and count as value</returns>
        Task<Dictionary<ContactStatus, int>> GetStatusStatisticsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets contact request statistics by priority
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Dictionary with priority as key and count as value</returns>
        Task<Dictionary<ContactPriority, int>> GetPriorityStatisticsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets contact request statistics grouped by time period
        /// </summary>
        /// <param name="fromDate">Start date for statistics</param>
        /// <param name="toDate">End date for statistics</param>
        /// <param name="groupBy">Grouping period (day, week, month, year)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Statistics grouped by time period</returns>
        Task<Dictionary<DateTime, ContactStatistics>> GetStatisticsByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "day",
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets average response time statistics
        /// </summary>
        /// <param name="fromDate">Start date for calculation</param>
        /// <param name="toDate">End date for calculation</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Average response time in hours</returns>
        Task<double> GetAverageResponseTimeAsync(
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets most common inquiry types/subjects
        /// </summary>
        /// <param name="count">Number of top subjects to return</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of subjects with their frequencies</returns>
        Task<IEnumerable<SubjectFrequency>> GetTopInquirySubjectsAsync(
            int count = 10,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets contact source statistics (how people found the site)
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Dictionary with source as key and count as value</returns>
        Task<Dictionary<string, int>> GetContactSourceStatisticsAsync(CancellationToken cancellationToken = default);

        #endregion

        #region Validation and Business Logic

        /// <summary>
        /// Checks if a contact request exists
        /// </summary>
        /// <param name="id">Contact request identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if contact request exists, false otherwise</returns>
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if an email has exceeded the rate limit for contact submissions
        /// </summary>
        /// <param name="email">Email address to check</param>
        /// <param name="timeWindowHours">Time window for rate limiting</param>
        /// <param name="maxSubmissions">Maximum allowed submissions in the time window</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if rate limit exceeded, false otherwise</returns>
        Task<bool> IsRateLimitExceededAsync(
            string email,
            int timeWindowHours = 24,
            int maxSubmissions = 5,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if an email or IP address is blacklisted
        /// </summary>
        /// <param name="email">Email address to check</param>
        /// <param name="ipAddress">IP address to check</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if blacklisted, false otherwise</returns>
        Task<bool> IsBlacklistedAsync(
            string? email = null,
            string? ipAddress = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Validates contact request content for spam detection
        /// </summary>
        /// <param name="contactRequest">Contact request to validate</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Validation result with spam score and flags</returns>
        Task<SpamValidationResult> ValidateForSpamAsync(
            ContactRequest contactRequest,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets similar contact requests (potential duplicates)
        /// </summary>
        /// <param name="contactRequest">Contact request to compare</param>
        /// <param name="similarityThreshold">Similarity threshold (0.0 to 1.0)</param>
        /// <param name="maxResults">Maximum number of similar requests to return</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of similar contact requests</returns>
        Task<IEnumerable<ContactRequestDto>> FindSimilarRequestsAsync(
            ContactRequest contactRequest,
            double similarityThreshold = 0.8,
            int maxResults = 5,
            CancellationToken cancellationToken = default);

        #endregion

        #region Maintenance and Cleanup

        /// <summary>
        /// Archives old contact requests based on age and status criteria
        /// </summary>
        /// <param name="olderThanDays">Archive requests older than specified days</param>
        /// <param name="statusesToArchive">Statuses that can be archived</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of contact requests archived</returns>
        Task<int> ArchiveOldRequestsAsync(
            int olderThanDays = 365,
            IEnumerable<ContactStatus>? statusesToArchive = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Permanently deletes archived contact requests
        /// </summary>
        /// <param name="olderThanDays">Delete archived requests older than specified days</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of contact requests permanently deleted</returns>
        Task<int> PurgeArchivedRequestsAsync(
            int olderThanDays = 1095, // 3 years
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates spam scores for existing contact requests
        /// </summary>
        /// <param name="batchSize">Number of requests to process in each batch</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of requests updated</returns>
        Task<int> UpdateSpamScoresAsync(
            int batchSize = 100,
            CancellationToken cancellationToken = default);

        #endregion

        #region Import/Export Operations

        /// <summary>
        /// Exports contact requests to specified format
        /// </summary>
        /// <param name="format">Export format (json, csv, xml)</param>
        /// <param name="includeArchived">Whether to include archived requests</param>
        /// <param name="fromDate">Export requests from this date</param>
        /// <param name="toDate">Export requests to this date</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Exported data as byte array</returns>
        Task<byte[]> ExportContactRequestsAsync(
            string format = "csv",
            bool includeArchived = false,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Imports contact requests from external data source
        /// </summary>
        /// <param name="contactRequests">Collection of contact requests to import</param>
        /// <param name="updateExisting">Whether to update existing requests</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Import result with success/failure counts</returns>
        Task<ImportResult<ContactRequestDto>> ImportContactRequestsAsync(
            IEnumerable<ContactRequest> contactRequests,
            bool updateExisting = false,
            CancellationToken cancellationToken = default);

        #endregion
    }

    #region Supporting Types

    /// <summary>
    /// Represents contact statistics for a time period
    /// </summary>
    public class ContactStatistics
    {
        public DateTime Period { get; set; }
        public int TotalRequests { get; set; }
        public int NewRequests { get; set; }
        public int InProgressRequests { get; set; }
        public int ResolvedRequests { get; set; }
        public int ClosedRequests { get; set; }
        public double AverageResponseTime { get; set; }
        public Dictionary<ContactPriority, int> PriorityBreakdown { get; set; } = new();
    }

    /// <summary>
    /// Represents subject frequency for inquiry analysis
    /// </summary>
    public class SubjectFrequency
    {
        public string Subject { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
        public List<string> Keywords { get; set; } = new();
    }

    /// <summary>
    /// Represents spam validation result
    /// </summary>
    public class SpamValidationResult
    {
        public bool IsSpam { get; set; }
        public double SpamScore { get; set; }
        public List<string> SpamIndicators { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public Dictionary<string, object> Details { get; set; } = new();
        public string RecommendedAction { get; set; } = string.Empty;
    }

    /// <summary>
    /// Import result for contact requests (reusing from testimonial repository)
    /// </summary>
    public class ImportResult<T>
    {
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public int UpdatedCount { get; set; }
        public int CreatedCount { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public List<T> ImportedItems { get; set; } = new();
        public Dictionary<string, object> Statistics { get; set; } = new();
    }

    /// <summary>
    /// Paginated results (reusing from testimonial repository)
    /// </summary>
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
        public int FirstItemIndex => ((PageNumber - 1) * PageSize) + 1;
        public int LastItemIndex => Math.Min(PageNumber * PageSize, TotalCount);
    }

    #endregion
}