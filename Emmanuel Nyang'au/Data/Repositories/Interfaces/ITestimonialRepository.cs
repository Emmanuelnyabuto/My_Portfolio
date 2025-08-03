using PortfolioSite.Models.Entities;
using PortfolioSite.Models.DTOs;

namespace PortfolioSite.Data.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for managing testimonial data operations
    /// Provides methods for CRUD operations and specialized queries for testimonials
    /// </summary>
    public interface ITestimonialRepository
    {
        #region Read Operations

        /// <summary>
        /// Gets all testimonials with optional filtering and pagination
        /// </summary>
        /// <param name="isActive">Filter by active status (null = all)</param>
        /// <param name="isFeatured">Filter by featured status (null = all)</param>
        /// <param name="clientName">Filter by client name (partial match)</param>
        /// <param name="pageNumber">Page number for pagination (1-based)</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Paginated list of testimonials</returns>
        Task<PagedResult<TestimonialDto>> GetAllAsync(
            bool? isActive = null,
            bool? isFeatured = null,
            string? clientName = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets a testimonial by its unique identifier
        /// </summary>
        /// <param name="id">Testimonial identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Testimonial if found, null otherwise</returns>
        Task<TestimonialDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets testimonials by client identifier
        /// </summary>
        /// <param name="clientId">Client identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of testimonials for the client</returns>
        Task<IEnumerable<TestimonialDto>> GetByClientIdAsync(int clientId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets featured testimonials for homepage display
        /// </summary>
        /// <param name="count">Maximum number of testimonials to return</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of featured testimonials</returns>
        Task<IEnumerable<TestimonialDto>> GetFeaturedAsync(int count = 5, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets recent testimonials ordered by creation date
        /// </summary>
        /// <param name="count">Maximum number of testimonials to return</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of recent testimonials</returns>
        Task<IEnumerable<TestimonialDto>> GetRecentAsync(int count = 10, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets testimonials with highest ratings
        /// </summary>
        /// <param name="minRating">Minimum rating threshold</param>
        /// <param name="count">Maximum number of testimonials to return</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of highest rated testimonials</returns>
        Task<IEnumerable<TestimonialDto>> GetHighestRatedAsync(int minRating = 4, int count = 10, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets random testimonials for display variety
        /// </summary>
        /// <param name="count">Number of random testimonials to return</param>
        /// <param name="excludeIds">IDs to exclude from selection</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of random testimonials</returns>
        Task<IEnumerable<TestimonialDto>> GetRandomAsync(int count = 3, IEnumerable<int>? excludeIds = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Searches testimonials by text content
        /// </summary>
        /// <param name="searchTerm">Search term to look for in testimonial content</param>
        /// <param name="pageNumber">Page number for pagination</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Paginated search results</returns>
        Task<PagedResult<TestimonialDto>> SearchAsync(
            string searchTerm,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);

        #endregion

        #region Write Operations

        /// <summary>
        /// Creates a new testimonial
        /// </summary>
        /// <param name="testimonial">Testimonial to create</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Created testimonial with generated ID</returns>
        Task<TestimonialDto> CreateAsync(Testimonial testimonial, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing testimonial
        /// </summary>
        /// <param name="testimonial">Testimonial with updated data</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Updated testimonial</returns>
        Task<TestimonialDto> UpdateAsync(Testimonial testimonial, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates testimonial approval status
        /// </summary>
        /// <param name="id">Testimonial identifier</param>
        /// <param name="isApproved">New approval status</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if update successful, false otherwise</returns>
        Task<bool> UpdateApprovalStatusAsync(int id, bool isApproved, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates testimonial featured status
        /// </summary>
        /// <param name="id">Testimonial identifier</param>
        /// <param name="isFeatured">New featured status</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if update successful, false otherwise</returns>
        Task<bool> UpdateFeaturedStatusAsync(int id, bool isFeatured, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates testimonial active status (soft delete)
        /// </summary>
        /// <param name="id">Testimonial identifier</param>
        /// <param name="isActive">New active status</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if update successful, false otherwise</returns>
        Task<bool> UpdateActiveStatusAsync(int id, bool isActive, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a testimonial permanently
        /// </summary>
        /// <param name="id">Testimonial identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if deletion successful, false otherwise</returns>
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes multiple testimonials
        /// </summary>
        /// <param name="ids">Collection of testimonial identifiers</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of testimonials deleted</returns>
        Task<int> DeleteBatchAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

        #endregion

        #region Statistics and Analytics

        /// <summary>
        /// Gets total count of testimonials with optional filtering
        /// </summary>
        /// <param name="isActive">Filter by active status</param>
        /// <param name="isApproved">Filter by approval status</param>
        /// <param name="isFeatured">Filter by featured status</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Total count of testimonials</returns>
        Task<int> GetTotalCountAsync(
            bool? isActive = null,
            bool? isApproved = null,
            bool? isFeatured = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets average rating across all testimonials
        /// </summary>
        /// <param name="isActive">Include only active testimonials</param>
        /// <param name="isApproved">Include only approved testimonials</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Average rating</returns>
        Task<double> GetAverageRatingAsync(
            bool isActive = true,
            bool isApproved = true,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets rating distribution statistics
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Dictionary with rating as key and count as value</returns>
        Task<Dictionary<int, int>> GetRatingDistributionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets testimonial statistics grouped by time period
        /// </summary>
        /// <param name="fromDate">Start date for statistics</param>
        /// <param name="toDate">End date for statistics</param>
        /// <param name="groupBy">Grouping period (day, week, month, year)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Statistics grouped by time period</returns>
        Task<Dictionary<DateTime, int>> GetStatisticsByPeriodAsync(
            DateTime fromDate,
            DateTime toDate,
            string groupBy = "month",
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets top clients by testimonial count
        /// </summary>
        /// <param name="count">Number of top clients to return</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>List of clients with testimonial counts</returns>
        Task<IEnumerable<ClientTestimonialSummary>> GetTopClientsByTestimonialCountAsync(
            int count = 10,
            CancellationToken cancellationToken = default);

        #endregion

        #region Validation and Business Logic

        /// <summary>
        /// Checks if a testimonial exists
        /// </summary>
        /// <param name="id">Testimonial identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if testimonial exists, false otherwise</returns>
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if a client can submit a new testimonial
        /// </summary>
        /// <param name="clientId">Client identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if client can submit, false otherwise</returns>
        Task<bool> CanClientSubmitTestimonialAsync(int clientId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Validates testimonial content for approval
        /// </summary>
        /// <param name="testimonialId">Testimonial identifier</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Validation result with any issues</returns>
        Task<ValidationResult> ValidateForApprovalAsync(int testimonialId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets testimonials pending approval
        /// </summary>
        /// <param name="pageNumber">Page number for pagination</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Paginated list of pending testimonials</returns>
        Task<PagedResult<TestimonialDto>> GetPendingApprovalAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Archives old testimonials based on age criteria
        /// </summary>
        /// <param name="olderThanDays">Archive testimonials older than specified days</param>
        /// <param name="excludeFeatured">Whether to exclude featured testimonials from archiving</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of testimonials archived</returns>
        Task<int> ArchiveOldTestimonialsAsync(
            int olderThanDays = 365,
            bool excludeFeatured = true,
            CancellationToken cancellationToken = default);

        #endregion

        #region Import/Export Operations

        /// <summary>
        /// Imports testimonials from external data source
        /// </summary>
        /// <param name="testimonials">Collection of testimonials to import</param>
        /// <param name="updateExisting">Whether to update existing testimonials</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Import result with success/failure counts</returns>
        Task<ImportResult<TestimonialDto>> ImportTestimonialsAsync(
            IEnumerable<Testimonial> testimonials,
            bool updateExisting = false,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Exports testimonials to specified format
        /// </summary>
        /// <param name="format">Export format (json, csv, xml)</param>
        /// <param name="includeInactive">Whether to include inactive testimonials</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Exported data as byte array</returns>
        Task<byte[]> ExportTestimonialsAsync(
            string format = "json",
            bool includeInactive = false,
            CancellationToken cancellationToken = default);

        #endregion
    }

    #region Supporting Types

    /// <summary>
    /// Represents a client with testimonial count summary
    /// </summary>
    public class ClientTestimonialSummary
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public int TestimonialCount { get; set; }
        public double AverageRating { get; set; }
        public DateTime LastTestimonialDate { get; set; }
    }

    /// <summary>
    /// Represents validation result for testimonial approval
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Issues { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public Dictionary<string, object> Metadata { get; set; } = new();
    }

    /// <summary>
    /// Represents the result of an import operation
    /// </summary>
    /// <typeparam name="T">Type of imported entities</typeparam>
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
    /// Represents paginated results
    /// </summary>
    /// <typeparam name="T">Type of items in the result</typeparam>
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