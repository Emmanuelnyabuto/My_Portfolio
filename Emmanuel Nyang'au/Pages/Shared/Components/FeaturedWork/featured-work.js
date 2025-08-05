/**
 * Featured Work Component Handler
 * Handles lazy loading, analytics, interactions, and carousel functionality
 */

class FeaturedWork {
    constructor(componentId, options = {}) {
        this.componentId = componentId;
        this.component = document.getElementById(componentId);
        this.options = {
            displayType: 'grid',
            source: 'unknown',
            enableAnalytics: true,
            enableLazyLoading: true,
            enableTransitions: true,
            projectCount: 0,
            ...options
        };

        this.init();
    }

    init() {
        if (!this.component) {
            console.error(`FeaturedWork component with ID '${this.componentId}' not found`);
            return;
        }

        this.setupElements();
        this.setupLazyLoading();
        this.setupAnalytics();
        this.setupInteractions();
        this.trackComponentView();

        console.log(`FeaturedWork component '${this.componentId}' initialized`);
    }

    setupElements() {
        this.projectItems = this.component.querySelectorAll('.featured-work-item');
        this.lazyImages = this.component.querySelectorAll('img.lazy');
        this.viewAllButton = this.component.querySelector('[data-analytics-action="view_all_click"]');
        this.filterButtons = this.component.querySelectorAll('[data-analytics-action="category_filter_click"]');
    }

    setupLazyLoading() {
        if (!this.options.enableLazyLoading || !this.lazyImages.length) return;

        // Use Intersection Observer for lazy loading
        if ('IntersectionObserver' in window) {
            const imageObserver = new IntersectionObserver((entries, observer) => {
                entries.forEach(entry => {
                    if (entry.isIntersecting) {
                        const img = entry.target;
                        this.loadImage(img);
                        observer.unobserve(img);
                    }
                });
            }, {
                rootMargin: '50px 0px',
                threshold: 0.1
            });

            this.lazyImages.forEach(img => imageObserver.observe(img));
        } else {
            // Fallback for older browsers
            this.lazyImages.forEach(img => this.loadImage(img));
        }
    }

    loadImage(img) {
        const src = img.dataset.src;
        if (!src) return;

        // Create a new image to preload
        const imageLoader = new Image();
        imageLoader.onload = () => {
            img.src = src;
            img.classList.remove('lazy');
            img.classList.add('loaded');

            // Add fade-in animation
            img.style.opacity = '0';
            img.style.transition = 'opacity 0.3s ease-in-out';
            setTimeout(() => {
                img.style.opacity = '1';
            }, 10);

            this.trackEvent('image_loaded', {
                project_id: this.getProjectId(img),
                image_src: src
            });
        };

        imageLoader.onerror = () => {
            // Handle image load error
            img.src = '/images/placeholder-project.jpg';
            img.classList.remove('lazy');
            img.classList.add('error');

            this.trackEvent('image_error', {
                project_id: this.getProjectId(img),
                image_src: src
            });
        };

        imageLoader.src = src;
    }

    setupAnalytics() {
        if (!this.options.enableAnalytics) return;

        // Track project clicks
        this.projectItems.forEach(item => {
            const links = item.querySelectorAll('a[data-analytics-action]');
            links.forEach(link => {
                link.addEventListener('click', (e) => {
                    const action = link.dataset.analyticsAction;
                    const label = link.dataset.analyticsLabel;
                    const projectId = item.dataset.projectId;
                    const projectType = item.dataset.projectType;

                    this.trackEvent(action, {
                        project_id: projectId,
                        project_type: projectType,
                        project_title: label,
                        link_url: link.href,
                        click_position: Array.from(this.projectItems).indexOf(item) + 1
                    });
                });
            });
        });

        // Track view all button
        if (this.viewAllButton) {
            this.viewAllButton.addEventListener('click', () => {
                this.trackEvent('view_all_click', {
                    filter_by: this.viewAllButton.dataset.analyticsLabel,
                    projects_shown: this.options.projectCount
                });
            });
        }

        // Track filter clicks
        this.filterButtons.forEach(button => {
            button.addEventListener('click', () => {
                const label = button.dataset.analyticsLabel;
                this.trackEvent('category_filter_click', {
                    category: label,
                    filter_source: 'featured_work'
                });
            });
        });
    }

    setupInteractions() {
        // Setup hover effects and interactions
        this.projectItems.forEach((item, index) => {
            // Track hover events
            item.addEventListener('mouseenter', () => {
                this.trackEvent('project_hover', {
                    project_id: item.dataset.projectId,
                    project_type: item.dataset.projectType,
                    hover_position: index + 1
                });
            });

            // Add intersection observer for viewport tracking
            if ('IntersectionObserver' in window) {
                const viewObserver = new IntersectionObserver((entries) => {
                    entries.forEach(entry => {
                        if (entry.isIntersecting && entry.intersectionRatio > 0.5) {
                            this.trackEvent('project_viewed', {
                                project_id: item.dataset.projectId,
                                project_type: item.dataset.projectType,
                                view_position: index + 1,
                                visibility_ratio: entry.intersectionRatio
                            });
                            viewObserver.unobserve(item);
                        }
                    });
                }, {
                    threshold: 0.5
                });

                viewObserver.observe(item);
            }
        });

        // Setup keyboard navigation
        this.setupKeyboardNavigation();
    }

    setupKeyboardNavigation() {
        this.component.addEventListener('keydown', (e) => {
            const focusedElement = document.activeElement;
            const focusableElements = this.component.querySelectorAll('a, button');
            const currentIndex = Array.from(focusableElements).indexOf(focusedElement);

            switch (e.key) {
                case 'ArrowRight':
                case 'ArrowDown':
                    e.preventDefault();
                    const nextIndex = (currentIndex + 1) % focusableElements.length;
                    focusableElements[nextIndex]?.focus();
                    break;
                case 'ArrowLeft':
                case 'ArrowUp':
                    e.preventDefault();
                    const prevIndex = currentIndex === 0 ? focusableElements.length - 1 : currentIndex - 1;
                    focusableElements[prevIndex]?.focus();
                    break;
                case 'Home':
                    e.preventDefault();
                    focusableElements[0]?.focus();
                    break;
                case 'End':
                    e.preventDefault();
                    focusableElements[focusableElements.length - 1]?.focus();
                    break;
            }
        });
    }

    trackComponentView() {
        this.trackEvent('component_view', {
            display_type: this.options.displayType,
            project_count: this.options.projectCount,
            source: this.options.source
        });
    }

    trackEvent(eventName, data = {}) {
        if (!this.options.enableAnalytics) return;

        // Google Analytics 4
        if (typeof gtag !== 'undefined') {
            gtag('event', eventName, {
                event_category: 'featured_work',
                component_id: this.componentId,
                display_type: this.options.displayType,
                source: this.options.source,
                ...data
            });
        }

        // Custom analytics
        if (typeof window.analytics !== 'undefined' && window.analytics.track) {
            window.analytics.track(eventName, {
                componentId: this.componentId,
                displayType: this.options.displayType,
                source: this.options.source,
                ...data
            });
        }

        // Console logging in development
        if (window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1') {
            console.log('FeaturedWork Analytics:', eventName, data);
        }
    }

    getProjectId(element) {
        const projectItem = element.closest('.featured-work-item');
        return projectItem ? projectItem.dataset.projectId : null;
    }

    // Public methods
    refreshImages() {
        this.lazyImages.forEach(img => {
            if (!img.classList.contains('loaded')) {
                this.loadImage(img);
            }
        });
    }

    filterProjects(type) {
        this.projectItems.forEach(item => {
            const projectType = item.dataset.projectType;
            if (type === 'all' || projectType === type) {
                item.style.display = 'block';
                item.style.opacity = '1';
            } else {
                item.style.display = 'none';
                item.style.opacity = '0';
            }
        });

        this.trackEvent('filter_applied', {
            filter_type: type,
            visible_projects: Array.from(this.projectItems).filter(item => item.style.display !== 'none').length
        });
    }
}

/**
 * Featured Work Carousel Handler
 */
class FeaturedWorkCarousel {
    constructor(carouselId, options = {}) {
        this.carouselId = carouselId;
        this.carousel = document.getElementById(carouselId);
        this.options = {
            displayType: 'carousel',
            source: 'unknown',
            enableAnalytics: true,
            enableLazyLoading: true,
            autoPlay: false,
            autoPlayInterval: 5000,
            itemsPerSlide: {
                mobile: 1,
                tablet: 2,
                desktop: 3
            },
            ...options
        };

        this.currentSlide = 0;
        this.totalSlides = 0;
        this.isPlaying = false;
        this.playInterval = null;

        this.init();
    }

    init() {
        if (!this.carousel) {
            console.error(`Carousel with ID '${this.carouselId}' not found`);
            return;
        }

        this.setupElements();
        this.calculateSlides();
        this.setupControls();
        this.setupAutoPlay();
        this.setupTouchGestures();
        this.setupKeyboardControls();
        this.setupResponsive();

        console.log(`FeaturedWork Carousel '${this.carouselId}' initialized`);
    }

    setupElements() {
        this.track = this.carousel.querySelector('.carousel-track');
        this.slides = this.carousel.querySelectorAll('.carousel-slide');
        this.prevBtn = this.carousel.parentElement.querySelector('.carousel-prev');
        this.nextBtn = this.carousel.parentElement.querySelector('.carousel-next');
        this.indicators = this.carousel.parentElement.querySelectorAll('.carousel-indicator');
    }

    calculateSlides() {
        const itemsPerSlide = this.getItemsPerSlide();
        this.totalSlides = Math.ceil(this.slides.length / itemsPerSlide);
        this.updateSlideWidth();
    }

    getItemsPerSlide() {
        const width = window.innerWidth;
        if (width < 768) return this.options.itemsPerSlide.mobile;
        if (width < 1024) return this.options.itemsPerSlide.tablet;
        return this.options.itemsPerSlide.desktop;
    }

    updateSlideWidth() {
        const itemsPerSlide = this.getItemsPerSlide();
        const slideWidth = 100 / itemsPerSlide;

        this.slides.forEach(slide => {
            slide.style.flex = `0 0 ${slideWidth}%`;
        });
    }

    setupControls() {
        if (this.prevBtn) {
            this.prevBtn.addEventListener('click', () => this.prevSlide());
        }

        if (this.nextBtn) {
            this.nextBtn.addEventListener('click', () => this.nextSlide());
        }

        this.indicators.forEach((indicator, index) => {
            indicator.addEventListener('click', () => this.goToSlide(index));
        });
    }

    setupAutoPlay() {
        if (!this.options.autoPlay) return;

        this.startAutoPlay();

        // Pause on hover
        this.carousel.addEventListener('mouseenter', () => this.pauseAutoPlay());
        this.carousel.addEventListener('mouseleave', () => this.startAutoPlay());

        // Pause on focus
        this.carousel.addEventListener('focusin', () => this.pauseAutoPlay());
        this.carousel.addEventListener('focusout', () => this.startAutoPlay());
    }

    setupTouchGestures() {
        let startX = 0;
        let currentX = 0;
        let isDragging = false;

        this.carousel.addEventListener('touchstart', (e) => {
            startX = e.touches[0].clientX;
            isDragging = true;
            this.pauseAutoPlay();
        });

        this.carousel.addEventListener('touchmove', (e) => {
            if (!isDragging) return;
            currentX = e.touches[0].clientX;
            const diff = startX - currentX;

            // Add visual feedback during drag
            const percentage = (diff / this.carousel.offsetWidth) * 100;
            const newTransform = -(this.currentSlide * (100 / this.getItemsPerSlide())) + percentage;
            this.track.style.transform = `translateX(${newTransform}%)`;
        });

        this.carousel.addEventListener('touchend', () => {
            if (!isDragging) return;
            isDragging = false;

            const diff = startX - currentX;
            const threshold = this.carousel.offsetWidth * 0.1; // 10% threshold

            if (Math.abs(diff) > threshold) {
                if (diff > 0) {
                    this.nextSlide();
                } else {
                    this.prevSlide();
                }
            } else {
                this.updateCarousel(); // Reset position
            }

            this.startAutoPlay();
        });
    }

    setupKeyboardControls() {
        this.carousel.addEventListener('keydown', (e) => {
            switch (e.key) {
                case 'ArrowLeft':
                    e.preventDefault();
                    this.prevSlide();
                    break;
                case 'ArrowRight':
                    e.preventDefault();
                    this.nextSlide();
                    break;
                case 'Home':
                    e.preventDefault();
                    this.goToSlide(0);
                    break;
                case 'End':
                    e.preventDefault();
                    this.goToSlide(this.totalSlides - 1);
                    break;
            }
        });
    }

    setupResponsive() {
        let resizeTimeout;
        window.addEventListener('resize', () => {
            clearTimeout(resizeTimeout);
            resizeTimeout = setTimeout(() => {
                this.calculateSlides();
                this.updateCarousel();
            }, 250);
        });
    }

    nextSlide() {
        this.currentSlide = (this.currentSlide + 1) % this.totalSlides;
        this.updateCarousel();
        this.trackSlideChange('next');
    }

    prevSlide() {
        this.currentSlide = this.currentSlide === 0 ? this.totalSlides - 1 : this.currentSlide - 1;
        this.updateCarousel();
        this.trackSlideChange('prev');
    }

    goToSlide(slideIndex) {
        if (slideIndex >= 0 && slideIndex < this.totalSlides) {
            this.currentSlide = slideIndex;
            this.updateCarousel();
            this.trackSlideChange('indicator');
        }
    }

    updateCarousel() {
        const itemsPerSlide = this.getItemsPerSlide();
        const translateX = -(this.currentSlide * (100 / itemsPerSlide));

        this.track.style.transform = `translateX(${translateX}%)`;

        // Update indicators
        this.indicators.forEach((indicator, index) => {
            if (index === this.currentSlide) {
                indicator.classList.add('bg-blue-600');
                indicator.classList.remove('bg-gray-300');
            } else {
                indicator.classList.remove('bg-blue-600');
                indicator.classList.add('bg-gray-300');
            }
        });

        // Update button states
        if (this.prevBtn) {
            this.prevBtn.disabled = this.currentSlide === 0;
            this.prevBtn.classList.toggle('opacity-50', this.currentSlide === 0);
        }

        if (this.nextBtn) {
            this.nextBtn.disabled = this.currentSlide === this.totalSlides - 1;
            this.nextBtn.classList.toggle('opacity-50', this.currentSlide === this.totalSlides - 1);
        }
    }

    startAutoPlay() {
        if (!this.options.autoPlay || this.isPlaying) return;

        this.isPlaying = true;
        this.playInterval = setInterval(() => {
            this.nextSlide();
        }, this.options.autoPlayInterval);
    }

    pauseAutoPlay() {
        this.isPlaying = false;
        if (this.playInterval) {
            clearInterval(this.playInterval);
            this.playInterval = null;
        }
    }

    trackSlideChange(action) {
        if (!this.options.enableAnalytics) return;

        if (typeof gtag !== 'undefined') {
            gtag('event', 'carousel_slide_change', {
                event_category: 'featured_work_carousel',
                carousel_id: this.carouselId,
                action: action,
                current_slide: this.currentSlide + 1,
                total_slides: this.totalSlides
            });
        }
    }

    // Public methods
    play() {
        this.startAutoPlay();
    }

    pause() {
        this.pauseAutoPlay();
    }

    destroy() {
        this.pauseAutoPlay();
        // Remove event listeners and cleanup
    }
}

// Global functions for external access
window.featuredWorkComponents = {};
window.featuredWorkCarousels = {};

function initializeFeaturedWork(componentId, options = {}) {
    window.featuredWorkComponents[componentId] = new FeaturedWork(componentId, options);
    return window.featuredWorkComponents[componentId];
}

function initializeFeaturedWorkCarousel(carouselId, options = {}) {
    window.featuredWorkCarousels[carouselId] = new FeaturedWorkCarousel(carouselId, options);
    return window.featuredWorkCarousels[carouselId];
}

function getFeaturedWorkComponent(componentId) {
    return window.featuredWorkComponents[componentId] || null;
}

function getFeaturedWorkCarousel(carouselId) {
    return window.featuredWorkCarousels[carouselId] || null;
}

// Auto-initialize components with data attributes
document.addEventListener('DOMContentLoaded', function () {
    // Initialize regular featured work components
    document.querySelectorAll('[data-component="featured-work"]').forEach(component => {
        const componentId = component.id;
        const options = {
            displayType: component.dataset.displayType || 'grid',
            source: component.dataset.source || 'unknown',
            enableAnalytics: component.dataset.analytics !== 'false',
            enableLazyLoading: component.dataset.lazyLoading !== 'false',
            enableTransitions: component.dataset.transitions !== 'false'
        };

        if (componentId && !window.featuredWorkComponents[componentId]) {
            initializeFeaturedWork(componentId, options);
        }
    });

    // Initialize carousel components
    document.querySelectorAll('[data-component="featured-work-carousel"]').forEach(carousel => {
        const carouselId = carousel.id;
        const options = {
            displayType: 'carousel',
            source: carousel.dataset.source || 'unknown',
            enableAnalytics: carousel.dataset.analytics !== 'false',
            enableLazyLoading: carousel.dataset.lazyLoading !== 'false',
            autoPlay: carousel.dataset.autoplay === 'true',
            autoPlayInterval: parseInt(carousel.dataset.interval) || 5000
        };

        if (carouselId && !window.featuredWorkCarousels[carouselId]) {
            initializeFeaturedWorkCarousel(carouselId, options);
        }
    });
});

// Utility functions
const FeaturedWorkUtils = {
    // Preload images for better performance
    preloadImages: function (componentId) {
        const component = getFeaturedWorkComponent(componentId);
        if (!component) return;

        const images = component.component.querySelectorAll('img[data-src]');
        images.forEach(img => {
            const link = document.createElement('link');
            link.rel = 'preload';
            link.as = 'image';
            link.href = img.dataset.src;
            document.head.appendChild(link);
        });
    },

    // Filter projects by type
    filterProjects: function (componentId, projectType) {
        const component = getFeaturedWorkComponent(componentId);
        if (component) {
            component.filterProjects(projectType);
        }
    },

    // Refresh lazy loading
    refreshLazyLoading: function (componentId) {
        const component = getFeaturedWorkComponent(componentId);
        if (component) {
            component.refreshImages();
        }
    },

    // Get project statistics
    getProjectStats: function (componentId) {
        const component = getFeaturedWorkComponent(componentId);
        if (!component) return null;

        const projectItems = component.projectItems;
        const stats = {
            total: projectItems.length,
            byType: {},
            visible: 0
        };

        projectItems.forEach(item => {
            const type = item.dataset.projectType;
            if (!stats.byType[type]) {
                stats.byType[type] = 0;
            }
            stats.byType[type]++;

            if (item.style.display !== 'none') {
                stats.visible++;
            }
        });

        return stats;
    }
};

// Export for module usage
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { FeaturedWork, FeaturedWorkCarousel, FeaturedWorkUtils };
}