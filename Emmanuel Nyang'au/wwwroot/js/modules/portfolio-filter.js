/**
 * Portfolio Filter Module
 * Advanced filtering, searching, and sorting functionality for the portfolio page
 * Supports real-time filtering, search, sorting, and view modes
 */

'use strict';

class PortfolioFilter {
    constructor(options = {}) {
        // Default configuration
        this.config = {
            searchInput: '#search-input',
            clearSearch: '#clear-search',
            filterTabs: '.filter-tab',
            sortSelect: '#sort-select',
            projectCards: '.project-card',
            projectsGrid: '#projects-grid',
            resultsCount: '#results-count',
            noResults: '#no-results',
            clearFilters: '#clear-filters',
            resetFilters: '#reset-filters',
            viewToggle: {
                grid: '#grid-view',
                list: '#list-view'
            },
            // Animation settings
            animation: {
                duration: 300,
                stagger: 50
            },
            // Debounce settings
            searchDebounce: 300,
            // URL management
            updateURL: true,
            // Analytics
            trackEvents: true,
            ...options
        };

        // State management
        this.state = {
            searchTerm: '',
            activeFilter: 'all',
            sortBy: 'newest',
            viewMode: 'grid',
            isFiltering: false,
            totalProjects: 0,
            visibleProjects: 0
        };

        // Cache DOM elements
        this.elements = {};
        this.projects = [];

        this.init();
    }

    /**
     * Initialize the portfolio filter
     */
    init() {
        this.cacheElements();
        this.cacheProjects();
        this.bindEvents();
        this.loadStateFromURL();
        this.updateUI();

        console.log('Portfolio Filter initialized with', this.projects.length, 'projects');
    }

    /**
     * Cache DOM elements for performance
     */
    cacheElements() {
        this.elements.searchInput = document.querySelector(this.config.searchInput);
        this.elements.clearSearch = document.querySelector(this.config.clearSearch);
        this.elements.filterTabs = document.querySelectorAll(this.config.filterTabs);
        this.elements.sortSelect = document.querySelector(this.config.sortSelect);
        this.elements.projectCards = document.querySelectorAll(this.config.projectCards);
        this.elements.projectsGrid = document.querySelector(this.config.projectsGrid);
        this.elements.resultsCount = document.querySelector(this.config.resultsCount);
        this.elements.noResults = document.querySelector(this.config.noResults);
        this.elements.clearFilters = document.querySelector(this.config.clearFilters);
        this.elements.resetFilters = document.querySelector(this.config.resetFilters);
        this.elements.gridView = document.querySelector(this.config.viewToggle.grid);
        this.elements.listView = document.querySelector(this.config.viewToggle.list);
    }

    /**
     * Cache project data for filtering
     */
    cacheProjects() {
        this.projects = Array.from(this.elements.projectCards).map(card => ({
            element: card,
            title: card.getAttribute('data-project-title') || card.querySelector('h3')?.textContent.toLowerCase() || '',
            type: card.getAttribute('data-project-type') || '',
            client: card.getAttribute('data-project-client') || '',
            tags: card.getAttribute('data-project-tags') || '',
            date: this.extractDateFromCard(card),
            featured: card.querySelector('.featured, [data-featured]') !== null,
            views: this.extractViewsFromCard(card)
        }));

        this.state.totalProjects = this.projects.length;
    }

    /**
     * Extract date information from project card
     */
    extractDateFromCard(card) {
        const dateElement = card.querySelector('[data-date]');
        if (dateElement) {
            return new Date(dateElement.getAttribute('data-date'));
        }

        // Fallback: try to extract from text content
        const yearMatch = card.textContent.match(/\b(20\d{2})\b/);
        return yearMatch ? new Date(yearMatch[1], 0, 1) : new Date();
    }

    /**
     * Extract view count from project card
     */
    extractViewsFromCard(card) {
        const viewsElement = card.querySelector('[data-views]');
        if (viewsElement) {
            return parseInt(viewsElement.getAttribute('data-views'), 10) || 0;
        }
        return 0;
    }

    /**
     * Bind all event listeners
     */
    bindEvents() {
        // Search functionality
        if (this.elements.searchInput) {
            this.elements.searchInput.addEventListener('input',
                this.debounce(this.handleSearch.bind(this), this.config.searchDebounce)
            );

            this.elements.searchInput.addEventListener('keydown', (e) => {
                if (e.key === 'Escape') {
                    this.clearSearch();
                }
            });
        }

        // Clear search button
        if (this.elements.clearSearch) {
            this.elements.clearSearch.addEventListener('click', this.clearSearch.bind(this));
        }

        // Filter tabs
        this.elements.filterTabs.forEach(tab => {
            tab.addEventListener('click', this.handleFilterClick.bind(this));
        });

        // Sort dropdown
        if (this.elements.sortSelect) {
            this.elements.sortSelect.addEventListener('change', this.handleSortChange.bind(this));
        }

        // Clear/Reset filters
        if (this.elements.clearFilters) {
            this.elements.clearFilters.addEventListener('click', this.resetAllFilters.bind(this));
        }

        if (this.elements.resetFilters) {
            this.elements.resetFilters.addEventListener('click', this.resetAllFilters.bind(this));
        }

        // View mode toggles
        if (this.elements.gridView) {
            this.elements.gridView.addEventListener('click', () => this.setViewMode('grid'));
        }

        if (this.elements.listView) {
            this.elements.listView.addEventListener('click', () => this.setViewMode('list'));
        }

        // Keyboard shortcuts
        document.addEventListener('keydown', this.handleKeyboardShortcuts.bind(this));

        // Browser back/forward
        window.addEventListener('popstate', this.loadStateFromURL.bind(this));
    }

    /**
     * Handle search input
     */
    handleSearch(e) {
        this.state.searchTerm = e.target.value.toLowerCase().trim();
        this.updateSearchUI();
        this.filterProjects();
        this.trackEvent('search', this.state.searchTerm);
    }

    /**
     * Handle filter tab clicks
     */
    handleFilterClick(e) {
        e.preventDefault();
        const filter = e.currentTarget.getAttribute('data-filter');

        if (filter === this.state.activeFilter) return;

        this.state.activeFilter = filter;
        this.updateFilterUI();
        this.filterProjects();
        this.trackEvent('filter', filter);
    }

    /**
     * Handle sort dropdown changes
     */
    handleSortChange(e) {
        this.state.sortBy = e.target.value;
        this.filterProjects();
        this.trackEvent('sort', this.state.sortBy);
    }

    /**
     * Clear search input and results
     */
    clearSearch() {
        if (this.elements.searchInput) {
            this.elements.searchInput.value = '';
            this.state.searchTerm = '';
            this.updateSearchUI();
            this.filterProjects();
            this.elements.searchInput.focus();
        }
    }

    /**
     * Reset all filters to default state
     */
    resetAllFilters() {
        this.state.searchTerm = '';
        this.state.activeFilter = 'all';
        this.state.sortBy = 'newest';

        if (this.elements.searchInput) this.elements.searchInput.value = '';
        if (this.elements.sortSelect) this.elements.sortSelect.value = 'newest';

        this.updateUI();
        this.filterProjects();
        this.trackEvent('reset_filters');
    }

    /**
     * Set view mode (grid or list)
     */
    setViewMode(mode) {
        this.state.viewMode = mode;
        this.updateViewMode();
        this.trackEvent('view_mode', mode);
    }

    /**
     * Main filtering logic
     */
    filterProjects() {
        if (this.state.isFiltering) return;
        this.state.isFiltering = true;

        // Show loading state
        this.showLoadingState();

        // Filter projects based on current state
        const filteredProjects = this.projects.filter(project => {
            return this.matchesSearch(project) &&
                this.matchesFilter(project);
        });

        // Sort filtered projects
        const sortedProjects = this.sortProjects(filteredProjects);

        // Animate the filtering
        this.animateFilterResults(sortedProjects);

        // Update state and UI
        this.state.visibleProjects = sortedProjects.length;
        this.updateResultsCount();
        this.updateURL();

        this.state.isFiltering = false;
    }

    /**
     * Check if project matches search term
     */
    matchesSearch(project) {
        if (!this.state.searchTerm) return true;

        const searchTerm = this.state.searchTerm;
        return project.title.includes(searchTerm) ||
            project.client.includes(searchTerm) ||
            project.tags.includes(searchTerm) ||
            project.type.includes(searchTerm);
    }

    /**
     * Check if project matches active filter
     */
    matchesFilter(project) {
        if (this.state.activeFilter === 'all') return true;
        if (this.state.activeFilter === 'featured') return project.featured;
        return project.type === this.state.activeFilter;
    }

    /**
     * Sort projects based on current sort option
     */
    sortProjects(projects) {
        const sortMap = {
            'newest': (a, b) => b.date - a.date,
            'oldest': (a, b) => a.date - b.date,
            'title': (a, b) => a.title.localeCompare(b.title),
            'featured': (a, b) => {
                if (a.featured && !b.featured) return -1;
                if (!a.featured && b.featured) return 1;
                return b.date - a.date; // Secondary sort by date
            },
            'views': (a, b) => b.views - a.views
        };

        return [...projects].sort(sortMap[this.state.sortBy] || sortMap.newest);
    }

    /**
     * Animate filter results with staggered animation
     */
    animateFilterResults(sortedProjects) {
        // Hide all projects first
        this.projects.forEach(project => {
            project.element.style.display = 'none';
            project.element.style.opacity = '0';
        });

        // Show "no results" if needed
        if (sortedProjects.length === 0) {
            this.showNoResults();
            return;
        }

        this.hideNoResults();

        // Show and animate filtered projects with stagger effect
        sortedProjects.forEach((project, index) => {
            setTimeout(() => {
                project.element.style.display = 'block';
                project.element.style.opacity = '0';
                project.element.style.transform = 'translateY(20px)';

                // Trigger animation
                requestAnimationFrame(() => {
                    project.element.style.transition = `opacity ${this.config.animation.duration}ms ease-out, transform ${this.config.animation.duration}ms ease-out`;
                    project.element.style.opacity = '1';
                    project.element.style.transform = 'translateY(0)';
                });
            }, index * this.config.animation.stagger);
        });
    }

    /**
     * Show loading state during filtering
     */
    showLoadingState() {
        if (this.elements.projectsGrid) {
            this.elements.projectsGrid.style.opacity = '0.6';
            this.elements.projectsGrid.style.pointerEvents = 'none';
        }
    }

    /**
     * Hide loading state after filtering
     */
    hideLoadingState() {
        if (this.elements.projectsGrid) {
            this.elements.projectsGrid.style.opacity = '1';
            this.elements.projectsGrid.style.pointerEvents = 'auto';
        }
    }

    /**
     * Show no results message
     */
    showNoResults() {
        if (this.elements.noResults) {
            this.elements.noResults.classList.remove('hidden');
            this.elements.noResults.style.opacity = '0';

            requestAnimationFrame(() => {
                this.elements.noResults.style.transition = 'opacity 300ms ease-in-out';
                this.elements.noResults.style.opacity = '1';
            });
        }
    }

    /**
     * Hide no results message
     */
    hideNoResults() {
        if (this.elements.noResults) {
            this.elements.noResults.classList.add('hidden');
        }
    }

    /**
     * Update search UI elements
     */
    updateSearchUI() {
        if (this.elements.clearSearch) {
            if (this.state.searchTerm) {
                this.elements.clearSearch.classList.remove('hidden');
            } else {
                this.elements.clearSearch.classList.add('hidden');
            }
        }
    }

    /**
     * Update filter tab UI states
     */
    updateFilterUI() {
        this.elements.filterTabs.forEach(tab => {
            const filter = tab.getAttribute('data-filter');
            if (filter === this.state.activeFilter) {
                tab.classList.add('active');
                tab.setAttribute('aria-selected', 'true');
            } else {
                tab.classList.remove('active');
                tab.setAttribute('aria-selected', 'false');
            }
        });
    }

    /**
     * Update view mode UI
     */
    updateViewMode() {
        if (this.elements.gridView && this.elements.listView) {
            if (this.state.viewMode === 'grid') {
                this.elements.gridView.classList.add('active');
                this.elements.listView.classList.remove('active');
            } else {
                this.elements.listView.classList.add('active');
                this.elements.gridView.classList.remove('active');
            }
        }

        // Update grid layout
        if (this.elements.projectsGrid) {
            const gridClasses = this.state.viewMode === 'grid'
                ? 'grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8'
                : 'grid grid-cols-1 gap-6';

            this.elements.projectsGrid.className = gridClasses + ' mb-12';
        }
    }

    /**
     * Update results count display
     */
    updateResultsCount() {
        if (this.elements.resultsCount) {
            this.elements.resultsCount.textContent = this.state.visibleProjects;
        }

        // Show/hide clear filters button
        if (this.elements.clearFilters) {
            const hasActiveFilters = this.state.searchTerm || this.state.activeFilter !== 'all';
            this.elements.clearFilters.style.display = hasActiveFilters ? 'block' : 'none';
        }

        // Hide loading state
        setTimeout(() => this.hideLoadingState(), this.config.animation.duration);
    }

    /**
     * Update all UI elements
     */
    updateUI() {
        this.updateSearchUI();
        this.updateFilterUI();
        this.updateViewMode();
        this.updateResultsCount();
    }

    /**
     * Handle keyboard shortcuts
     */
    handleKeyboardShortcuts(e) {
        // Focus search on '/' key
        if (e.key === '/' && !e.ctrlKey && !e.metaKey && e.target.tagName !== 'INPUT') {
            e.preventDefault();
            if (this.elements.searchInput) {
                this.elements.searchInput.focus();
            }
        }

        // Clear search on Escape
        if (e.key === 'Escape' && e.target === this.elements.searchInput) {
            this.clearSearch();
        }
    }

    /**
     * Load state from URL parameters
     */
    loadStateFromURL() {
        if (!this.config.updateURL) return;

        const params = new URLSearchParams(window.location.search);

        this.state.searchTerm = params.get('search') || '';
        this.state.activeFilter = params.get('filter') || 'all';
        this.state.sortBy = params.get('sort') || 'newest';
        this.state.viewMode = params.get('view') || 'grid';

        // Update form elements
        if (this.elements.searchInput) {
            this.elements.searchInput.value = this.state.searchTerm;
        }

        if (this.elements.sortSelect) {
            this.elements.sortSelect.value = this.state.sortBy;
        }
    }

    /**
     * Update URL with current state
     */
    updateURL() {
        if (!this.config.updateURL) return;

        const params = new URLSearchParams();

        if (this.state.searchTerm) params.set('search', this.state.searchTerm);
        if (this.state.activeFilter !== 'all') params.set('filter', this.state.activeFilter);
        if (this.state.sortBy !== 'newest') params.set('sort', this.state.sortBy);
        if (this.state.viewMode !== 'grid') params.set('view', this.state.viewMode);

        const newURL = window.location.pathname + (params.toString() ? '?' + params.toString() : '');
        window.history.replaceState({}, '', newURL);
    }

    /**
     * Track analytics events
     */
    trackEvent(action, label = '') {
        if (!this.config.trackEvents) return;

        if (typeof gtag !== 'undefined') {
            gtag('event', action, {
                event_category: 'portfolio_filter',
                event_label: label,
                visible_projects: this.state.visibleProjects,
                total_projects: this.state.totalProjects
            });
        }
    }

    /**
     * Debounce utility function
     */
    debounce(func, wait, immediate) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                timeout = null;
                if (!immediate) func(...args);
            };
            const callNow = immediate && !timeout;
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
            if (callNow) func(...args);
        };
    }

    /**
     * Public API methods
     */

    // Get current state
    getState() {
        return { ...this.state };
    }

    // Programmatically set search term
    setSearch(term) {
        this.state.searchTerm = term.toLowerCase().trim();
        if (this.elements.searchInput) {
            this.elements.searchInput.value = term;
        }
        this.updateSearchUI();
        this.filterProjects();
    }

    // Programmatically set filter
    setFilter(filter) {
        this.state.activeFilter = filter;
        this.updateFilterUI();
        this.filterProjects();
    }

    // Programmatically set sort
    setSort(sort) {
        this.state.sortBy = sort;
        if (this.elements.sortSelect) {
            this.elements.sortSelect.value = sort;
        }
        this.filterProjects();
    }

    // Refresh the filter (useful after dynamic content changes)
    refresh() {
        this.cacheProjects();
        this.filterProjects();
    }

    // Destroy the filter instance
    destroy() {
        // Remove event listeners and clean up
        this.elements = {};
        this.projects = [];
        console.log('Portfolio Filter destroyed');
    }
}

// Export for use in other modules
window.PortfolioFilter = PortfolioFilter;

// Auto-initialize if elements are present
document.addEventListener('DOMContentLoaded', () => {
    if (document.querySelector('.project-card')) {
        window.portfolioFilter = new PortfolioFilter();
    }
});