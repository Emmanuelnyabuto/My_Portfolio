using PortfolioSite.Models.Entities;
using PortfolioSite.Models.Enums;

namespace PortfolioSite.Data.Repositories.Interfaces;

/// <summary>
/// Repository interface for project data operations
/// </summary>
public interface IProjectRepository
{
    /// <summary>
    /// Gets all published projects
    /// </summary>
    /// <returns>List of published projects</returns>
    Task<IEnumerable<Project>> GetAllAsync();

    /// <summary>
    /// Gets all projects including unpublished ones
    /// </summary>
    /// <returns>List of all projects</returns>
    Task<IEnumerable<Project>> GetAllIncludingUnpublishedAsync();

    /// <summary>
    /// Gets a project by its unique identifier
    /// </summary>
    /// <param name="id">Project ID</param>
    /// <returns>Project if found, null otherwise</returns>
    Task<Project?> GetByIdAsync(int id);

    /// <summary>
    /// Gets a project by its URL slug
    /// </summary>
    /// <param name="slug">URL slug</param>
    /// <returns>Project if found, null otherwise</returns>
    Task<Project?> GetBySlugAsync(string slug);

    /// <summary>
    /// Gets featured projects for homepage display
    /// </summary>
    /// <param name="count">Maximum number of projects to return</param>
    /// <returns>List of featured projects</returns>
    Task<IEnumerable<Project>> GetFeaturedAsync(int count = 6);

    /// <summary>
    /// Gets projects by type/category
    /// </summary>
    /// <param name="projectType">Type of projects to retrieve</param>
    /// <returns>List of projects of the specified type</returns>
    Task<IEnumerable<Project>> GetByTypeAsync(ProjectType projectType);

    /// <summary>
    /// Gets projects by service category
    /// </summary>
    /// <param name="category">Service category</param>
    /// <returns>List of projects in the specified category</returns>
    Task<IEnumerable<Project>> GetByCategoryAsync(ServiceCategory category);

    /// <summary>
    /// Gets projects by client
    /// </summary>
    /// <param name="clientId">Client ID</param>
    /// <returns>List of projects for the specified client</returns>
    Task<IEnumerable<Project>> GetByClientAsync(int clientId);

    /// <summary>
    /// Gets projects by year
    /// </summary>
    /// <param name="year">Year to filter by</param>
    /// <returns>List of projects from the specified year</returns>
    Task<IEnumerable<Project>> GetByYearAsync(int year);

    /// <summary>
    /// Gets projects with specific tags
    /// </summary>
    /// <param name="tags">List of tags to search for</param>
    /// <param name="matchAll">Whether to match all tags (AND) or any tags (OR)</param>
    /// <returns>List of projects matching the tag criteria</returns>
    Task<IEnumerable<Project>> GetByTagsAsync(IEnumerable<string> tags, bool matchAll = false);

    /// <summary>
    /// Searches projects by title, description, or tags
    /// </summary>
    /// <param name="searchTerm">Search term</param>
    /// <returns>List of projects matching the search criteria</returns>
    Task<IEnumerable<Project>> SearchAsync(string searchTerm);

    /// <summary>
    /// Gets projects with pagination
    /// </summary>
    /// <param name="pageNumber">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="projectType">Optional project type filter</param>
    /// <param name="sortBy">Sort criteria</param>
    /// <returns>Paginated list of projects</returns>
    Task<PagedResult<Project>> GetPagedAsync(
        int pageNumber = 1,
        int pageSize = 12,
        ProjectType? projectType = null,
        ProjectSortBy sortBy = ProjectSortBy.Newest);

    /// <summary>
    /// Gets the most recent projects
    /// </summary>
    /// <param name="count">Number of recent projects to return</param>
    /// <returns>List of most recent projects</returns>
    Task<IEnumerable<Project>> GetRecentAsync(int count = 10);

    /// <summary>
    /// Gets related projects based on tags, type, or client
    /// </summary>
    /// <param name="projectId">Current project ID</param>
    /// <param name="count">Maximum number of related projects to return</param>
    /// <returns>List of related projects</returns>
    Task<IEnumerable<Project>> GetRelatedAsync(int projectId, int count = 4);

    /// <summary>
    /// Gets all unique project types that have published projects
    /// </summary>
    /// <returns>List of project types in use</returns>
    Task<IEnumerable<ProjectType>> GetAvailableTypesAsync();

    /// <summary>
    /// Gets all unique tags used across projects
    /// </summary>
    /// <returns>List of all tags with usage count</returns>
    Task<Dictionary<string, int>> GetAllTagsWithCountAsync();

    /// <summary>
    /// Gets all unique tools/technologies used across projects
    /// </summary>
    /// <returns>List of all tools with usage count</returns>
    Task<Dictionary<string, int>> GetAllToolsWithCountAsync();

    /// <summary>
    /// Gets project statistics for dashboard/analytics
    /// </summary>
    /// <returns>Project statistics</returns>
    Task<ProjectStatistics> GetStatisticsAsync();

    /// <summary>
    /// Gets projects grouped by completion year
    /// </summary>
    /// <returns>Dictionary with year as key and projects as value</returns>
    Task<Dictionary<int, IEnumerable<Project>>> GetProjectsByYearAsync();

    /// <summary>
    /// Gets the next and previous projects for navigation
    /// </summary>
    /// <param name="currentProjectId">Current project ID</param>
    /// <param name="sortBy">Sort criteria for determining next/previous</param>
    /// <returns>Navigation info with next and previous projects</returns>
    Task<ProjectNavigation> GetNavigationAsync(int currentProjectId, ProjectSortBy sortBy = ProjectSortBy.Newest);

    /// <summary>
    /// Adds a new project
    /// </summary>
    /// <param name="project">Project to add</param>
    /// <returns>Added project with assigned ID</returns>
    Task<Project> AddAsync(Project project);

    /// <summary>
    /// Updates an existing project
    /// </summary>
    /// <param name="project">Project to update</param>
    /// <returns>Updated project</returns>
    Task<Project> UpdateAsync(Project project);

    /// <summary>
    /// Deletes a project
    /// </summary>
    /// <param name="id">Project ID to delete</param>
    /// <returns>True if deleted successfully</returns>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Checks if a slug is already in use
    /// </summary>
    /// <param name="slug">Slug to check</param>
    /// <param name="excludeProjectId">Project ID to exclude from check (for updates)</param>
    /// <returns>True if slug is available</returns>
    Task<bool> IsSlugAvailableAsync(string slug, int? excludeProjectId = null);

    /// <summary>
    /// Updates project view count (for analytics)
    /// </summary>
    /// <param name="projectId">Project ID</param>
    /// <returns>Updated view count</returns>
    Task<long> IncrementViewCountAsync(int projectId);
}

/// <summary>
/// Represents a paginated result set
/// </summary>
/// <typeparam name="T">Type of items in the result</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// List of items for the current page
    /// </summary>
    public IEnumerable<T> Items { get; set; } = new List<T>();

    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Total number of items across all pages
    /// </summary>
    public int TotalItems { get; set; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

    /// <summary>
    /// Whether there is a previous page
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Whether there is a next page
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    /// Starting item number for current page
    /// </summary>
    public int StartItem => (PageNumber - 1) * PageSize + 1;

    /// <summary>
    /// Ending item number for current page
    /// </summary>
    public int EndItem => Math.Min(PageNumber * PageSize, TotalItems);
}

/// <summary>
/// Project statistics for analytics and dashboard
/// </summary>
public class ProjectStatistics
{
    /// <summary>
    /// Total number of projects
    /// </summary>
    public int TotalProjects { get; set; }

    /// <summary>
    /// Number of published projects
    /// </summary>
    public int PublishedProjects { get; set; }

    /// <summary>
    /// Number of featured projects
    /// </summary>
    public int FeaturedProjects { get; set; }

    /// <summary>
    /// Number of completed projects
    /// </summary>
    public int CompletedProjects { get; set; }

    /// <summary>
    /// Total project views
    /// </summary>
    public long TotalViews { get; set; }

    /// <summary>
    /// Average project views
    /// </summary>
    public double AverageViews { get; set; }

    /// <summary>
    /// Projects by type count
    /// </summary>
    public Dictionary<ProjectType, int> ProjectsByType { get; set; } = new();

    /// <summary>
    /// Projects by status count
    /// </summary>
    public Dictionary<ProjectStatus, int> ProjectsByStatus { get; set; } = new();

    /// <summary>
    /// Most used tools/technologies
    /// </summary>
    public Dictionary<string, int> TopTools { get; set; } = new();

    /// <summary>
    /// Most used tags
    /// </summary>
    public Dictionary<string, int> TopTags { get; set; } = new();

    /// <summary>
    /// Projects completed per year
    /// </summary>
    public Dictionary<int, int> ProjectsByYear { get; set; } = new();
}

/// <summary>
/// Navigation information for project detail pages
/// </summary>
public class ProjectNavigation
{
    /// <summary>
    /// Previous project in sequence
    /// </summary>
    public Project? PreviousProject { get; set; }

    /// <summary>
    /// Next project in sequence
    /// </summary>
    public Project? NextProject { get; set; }

    /// <summary>
    /// Total number of projects in the sequence
    /// </summary>
    public int TotalProjects { get; set; }

    /// <summary>
    /// Current project position in sequence (1-based)
    /// </summary>
    public int CurrentPosition { get; set; }
}

/// <summary>
/// Enumeration of project sorting options
/// </summary>
public enum ProjectSortBy
{
    Newest = 1,         // Sort by completion date (newest first)
    Oldest = 2,         // Sort by completion date (oldest first)  
    Title = 3,          // Sort alphabetically by title
    Type = 4,           // Sort by project type
    Client = 5,         // Sort by client name
    Featured = 6,       // Featured projects first
    Views = 7,          // Sort by view count (highest first)
    SortOrder = 8       // Sort by manual sort order
}