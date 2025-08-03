/**
 * Main Site JavaScript
 * Core functionality for the portfolio website
 * Handles navigation, animations, performance optimization, and user interactions
 */

'use strict';

// ==========================================================================
// Global Configuration
// ==========================================================================
const CONFIG = {
    // Animation settings
    animation: {
        duration: 300,
        easing: 'cubic-bezier(0.4, 0, 0.2, 1)',
        staggerDelay: 100
    },

    // Intersection Observer settings
    observer: {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    },

    // Performance settings
    performance: {
        debounceDelay: 250,
        throttleDelay: 16,
        lazyLoadMargin: '50px'
    },

    // Analytics settings
    analytics: {
        enabled: typeof gtag !== 'undefined',
        scrollThresholds: [25, 50, 75, 90]
    }
};

// ==========================================================================
// Utility Functions
// ==========================================================================
const Utils = {
    // Debounce function for performance optimization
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
    },

    // Throttle function for scroll events
    throttle(func, limit) {
        let inThrottle;
        return function (...args) {
            if (!inThrottle) {
                func.apply(this, args);
                inThrottle = true;
                setTimeout(() => inThrottle = false, limit);
            }
        };
    },

    // Check if element is in viewport
    isInViewport(element, threshold = 0) {
        const rect = element.getBoundingClientRect();
        const windowHeight = window.innerHeight || document.documentElement.clientHeight;
        const windowWidth = window.innerWidth || document.documentElement.clientWidth;

        return (
            rect.top >= -threshold &&
            rect.left >= -threshold &&
            rect.bottom <= windowHeight + threshold &&
            rect.right <= windowWidth + threshold
        );
    },

    // Smooth scroll to element
    scrollToElement(element, offset = 0) {
        if (!element) return;

        const elementPosition = element.offsetTop - offset;
        const startPosition = window.pageYOffset;
        const distance = elementPosition - startPosition;
        const duration = Math.min(Math.abs(distance) / 2, 800);
        let start = null;

        function animation(currentTime) {
            if (start === null) start = currentTime;
            const timeElapsed = currentTime - start;
            const run = Utils.easeInOutQuad(timeElapsed, startPosition, distance, duration);
            window.scrollTo(0, run);
            if (timeElapsed < duration) requestAnimationFrame(animation);
        }

        requestAnimationFrame(animation);
    },

    // Easing function for smooth animations
    easeInOutQuad(t, b, c, d) {
        t /= d / 2;
        if (t < 1) return c / 2 * t * t + b;
        t--;
        return -c / 2 * (t * (t - 2) - 1) + b;
    },

    // Format numbers for display
    formatNumber(num) {
        if (num >= 1000000) return (num / 1000000).toFixed(1) + 'M';
        if (num >= 1000) return (num / 1000).toFixed(1) + 'K';
        return num.toString();
    },

    // Generate unique ID
    generateId() {
        return 'id_' + Math.random().toString(36).substr(2, 9);
    },

    // Add CSS class with animation support
    addClass(element, className, callback) {
        element.classList.add(className);
        if (callback) {
            element.addEventListener('animationend', callback, { once: true });
        }
    },

    // Remove CSS class with animation support
    removeClass(element, className, callback) {
        element.classList.remove(className);
        if (callback) {
            element.addEventListener('transitionend', callback, { once: true });
        }
    }
};

// ==========================================================================
// Navigation Controller
// ==========================================================================
const Navigation = {
    init() {
        this.bindEvents();
        this.setupMobileMenu();
        this.setupScrollBehavior();
        this.setupActiveStates();
    },

    bindEvents() {
        // Mobile menu toggle
        const mobileMenuToggle = document.querySelector('.mobile-menu-toggle');
        const mobileMenu = document.querySelector('.mobile-menu');

        if (mobileMenuToggle && mobileMenu) {
            mobileMenuToggle.addEventListener('click', () => {
                this.toggleMobileMenu(mobileMenu, mobileMenuToggle);
            });
        }

        // Close mobile menu on link click
        const mobileLinks = document.querySelectorAll('.mobile-nav-link');
        mobileLinks.forEach(link => {
            link.addEventListener('click', () => {
                if (mobileMenu) this.closeMobileMenu(mobileMenu, mobileMenuToggle);
            });
        });

        // Close mobile menu on outside click
        document.addEventListener('click', (e) => {
            if (mobileMenu && !mobileMenu.contains(e.target) && !mobileMenuToggle?.contains(e.target)) {
                this.closeMobileMenu(mobileMenu, mobileMenuToggle);
            }
        });

        // Handle escape key
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && mobileMenu) {
                this.closeMobileMenu(mobileMenu, mobileMenuToggle);
            }
        });
    },

    setupMobileMenu() {
        const mobileMenu = document.querySelector('.mobile-menu');
        if (!mobileMenu) return;

        // Ensure menu starts closed
        mobileMenu.classList.add('hidden');
        mobileMenu.setAttribute('aria-hidden', 'true');
    },

    toggleMobileMenu(menu, toggle) {
        const isHidden = menu.classList.contains('hidden');

        if (isHidden) {
            this.openMobileMenu(menu, toggle);
        } else {
            this.closeMobileMenu(menu, toggle);
        }
    },

    openMobileMenu(menu, toggle) {
        menu.classList.remove('hidden');
        menu.setAttribute('aria-hidden', 'false');
        toggle.setAttribute('aria-expanded', 'true');

        // Update icon
        const hamburgerIcon = toggle.querySelector('.hamburger-icon');
        const closeIcon = toggle.querySelector('.close-icon');
        if (hamburgerIcon) hamburgerIcon.classList.add('hidden');
        if (closeIcon) closeIcon.classList.remove('hidden');

        // Prevent body scroll
        document.body.style.overflow = 'hidden';

        // Analytics
        this.trackEvent('mobile_menu_open');
    },

    closeMobileMenu(menu, toggle) {
        menu.classList.add('hidden');
        menu.setAttribute('aria-hidden', 'true');
        toggle?.setAttribute('aria-expanded', 'false');

        // Update icon
        const hamburgerIcon = toggle?.querySelector('.hamburger-icon');
        const closeIcon = toggle?.querySelector('.close-icon');
        if (hamburgerIcon) hamburgerIcon.classList.remove('hidden');
        if (closeIcon) closeIcon.classList.add('hidden');

        // Restore body scroll
        document.body.style.overflow = '';
    },

    setupScrollBehavior() {
        const nav = document.querySelector('#main-nav');
        if (!nav) return;

        let lastScrollY = window.scrollY;
        let ticking = false;

        const updateNav = () => {
            const currentScrollY = window.scrollY;

            // Add/remove shadow based on scroll position
            if (currentScrollY > 50) {
                nav.classList.add('shadow-md');
            } else {
                nav.classList.remove('shadow-md');
            }

            lastScrollY = currentScrollY;
            ticking = false;
        };

        const onScroll = () => {
            if (!ticking) {
                requestAnimationFrame(updateNav);
                ticking = true;
            }
        };

        window.addEventListener('scroll', Utils.throttle(onScroll, CONFIG.performance.throttleDelay));
    },

    setupActiveStates() {
        const currentPath = window.location.pathname;
        const navLinks = document.querySelectorAll('.nav-link, .mobile-nav-link');

        navLinks.forEach(link => {
            const linkPath = new URL(link.href).pathname;
            if (linkPath === currentPath || (currentPath.startsWith(linkPath) && linkPath !== '/')) {
                link.classList.add('active');
            }
        });
    },

    trackEvent(action, label = '') {
        if (CONFIG.analytics.enabled && typeof gtag !== 'undefined') {
            gtag('event', action, {
                event_category: 'navigation',
                event_label: label
            });
        }
    }
};

// ==========================================================================
// Animation Controller
// ==========================================================================
const Animations = {
    init() {
        this.setupIntersectionObserver();
        this.setupScrollAnimations();
        this.setupHoverEffects();
    },

    setupIntersectionObserver() {
        if (!('IntersectionObserver' in window)) return;

        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    this.animateElement(entry.target);
                    observer.unobserve(entry.target);
                }
            });
        }, CONFIG.observer);

        // Observe elements with animation classes
        const animatedElements = document.querySelectorAll([
            '.animate-fade-in',
            '.animate-fade-in-up',
            '.animate-fade-in-down',
            '.animate-slide-in-left',
            '.animate-slide-in-right',
            '.animate-scale-in',
            '.animate-stagger'
        ].join(','));

        animatedElements.forEach(el => {
            el.style.opacity = '0';
            observer.observe(el);
        });
    },

    animateElement(element) {
        if (element.classList.contains('animate-stagger')) {
            this.animateStaggeredChildren(element);
        } else {
            element.style.opacity = '1';
            element.style.animation = `${this.getAnimationName(element)} 0.6s ease-out forwards`;
        }
    },

    animateStaggeredChildren(container) {
        const children = Array.from(container.children);
        children.forEach((child, index) => {
            setTimeout(() => {
                child.style.opacity = '1';
                child.style.animation = 'fadeInUp 0.6s ease-out forwards';
            }, index * CONFIG.animation.staggerDelay);
        });
    },

    getAnimationName(element) {
        if (element.classList.contains('animate-fade-in-up')) return 'fadeInUp';
        if (element.classList.contains('animate-fade-in-down')) return 'fadeInDown';
        if (element.classList.contains('animate-slide-in-left')) return 'slideInLeft';
        if (element.classList.contains('animate-slide-in-right')) return 'slideInRight';
        if (element.classList.contains('animate-scale-in')) return 'scaleIn';
        return 'fadeIn';
    },

    setupScrollAnimations() {
        // Parallax effects for hero sections
        const heroElements = document.querySelectorAll('.hero-section');

        if (heroElements.length > 0) {
            const handleParallax = Utils.throttle(() => {
                const scrolled = window.pageYOffset;
                const rate = scrolled * -0.5;

                heroElements.forEach(hero => {
                    hero.style.transform = `translateY(${rate}px)`;
                });
            }, CONFIG.performance.throttleDelay);

            window.addEventListener('scroll', handleParallax);
        }
    },

    setupHoverEffects() {
        // Add hover effects to cards and interactive elements
        const interactiveElements = document.querySelectorAll('.card, .project-card, .service-card');

        interactiveElements.forEach(element => {
            element.addEventListener('mouseenter', () => {
                element.style.transform = 'translateY(-4px)';
                element.style.transition = 'transform 0.3s ease-out';
            });

            element.addEventListener('mouseleave', () => {
                element.style.transform = 'translateY(0)';
            });
        });
    }
};

// ==========================================================================
// Performance Monitor
// ==========================================================================
const Performance = {
    init() {
        this.setupLazyLoading();
        this.setupImageOptimization();
        this.monitorWebVitals();
    },

    setupLazyLoading() {
        if (!('IntersectionObserver' in window)) {
            // Fallback for older browsers
            this.loadAllImages();
            return;
        }

        const imageObserver = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    this.loadImage(entry.target);
                    imageObserver.unobserve(entry.target);
                }
            });
        }, {
            rootMargin: CONFIG.performance.lazyLoadMargin
        });

        const lazyImages = document.querySelectorAll('img[loading="lazy"], .lazy-load');
        lazyImages.forEach(img => imageObserver.observe(img));
    },

    loadImage(img) {
        if (img.dataset.src) {
            img.src = img.dataset.src;
            img.removeAttribute('data-src');
        }

        img.classList.add('loaded');
        img.addEventListener('load', () => {
            img.classList.add('fade-in');
        });
    },

    loadAllImages() {
        const lazyImages = document.querySelectorAll('img[data-src]');
        lazyImages.forEach(img => this.loadImage(img));
    },

    setupImageOptimization() {
        // Add loading states to images
        const images = document.querySelectorAll('img');
        images.forEach(img => {
            if (!img.complete) {
                img.style.opacity = '0';
                img.addEventListener('load', () => {
                    img.style.opacity = '1';
                    img.style.transition = 'opacity 0.3s ease-in-out';
                });
            }
        });
    },

    monitorWebVitals() {
        // Monitor Core Web Vitals if available
        if ('web-vitals' in window) {
            // This would require the web-vitals library
            // Implementation would go here
        }

        // Basic performance monitoring
        window.addEventListener('load', () => {
            const loadTime = performance.timing.loadEventEnd - performance.timing.navigationStart;
            console.log(`Page load time: ${loadTime}ms`);

            // Send to analytics if enabled
            if (CONFIG.analytics.enabled && typeof gtag !== 'undefined') {
                gtag('event', 'timing_complete', {
                    name: 'load',
                    value: loadTime
                });
            }
        });
    }
};

// ==========================================================================
// Analytics Controller
// ==========================================================================
const Analytics = {
    init() {
        if (!CONFIG.analytics.enabled) return;

        this.setupScrollTracking();
        this.setupClickTracking();
        this.setupFormTracking();
        this.setupTimeOnPage();
    },

    setupScrollTracking() {
        let maxScroll = 0;
        const thresholds = [...CONFIG.analytics.scrollThresholds];

        const trackScroll = Utils.throttle(() => {
            const scrollPercent = Math.round(
                (window.scrollY / (document.body.scrollHeight - window.innerHeight)) * 100
            );

            if (scrollPercent > maxScroll) {
                maxScroll = scrollPercent;

                // Check if we've hit a threshold
                const threshold = thresholds.find(t => scrollPercent >= t && maxScroll - 5 < t);
                if (threshold) {
                    this.trackEvent('scroll_depth', `${threshold}_percent`);
                    thresholds.splice(thresholds.indexOf(threshold), 1);
                }
            }
        }, 1000);

        window.addEventListener('scroll', trackScroll);
    },

    setupClickTracking() {
        // Track clicks on elements with data-analytics attributes
        document.addEventListener('click', (e) => {
            const element = e.target.closest('[data-analytics]');
            if (!element) return;

            const action = element.getAttribute('data-analytics');
            const category = element.getAttribute('data-category') || 'interaction';
            const label = element.getAttribute('data-label') || '';

            this.trackEvent(action, label, category);
        });
    },

    setupFormTracking() {
        const forms = document.querySelectorAll('form');
        forms.forEach(form => {
            form.addEventListener('submit', (e) => {
                const formName = form.getAttribute('name') || form.getAttribute('id') || 'unknown';
                this.trackEvent('form_submit', formName, 'forms');
            });
        });
    },

    setupTimeOnPage() {
        const startTime = Date.now();

        window.addEventListener('beforeunload', () => {
            const timeOnPage = Math.round((Date.now() - startTime) / 1000);

            if (timeOnPage > 10) { // Only track if user spent more than 10 seconds
                this.trackEvent('time_on_page', `${timeOnPage}_seconds`, 'engagement');
            }
        });
    },

    trackEvent(action, label = '', category = 'general') {
        if (typeof gtag !== 'undefined') {
            gtag('event', action, {
                event_category: category,
                event_label: label,
                page_title: document.title,
                page_location: window.location.href
            });
        }
    }
};

// ==========================================================================
// Error Handler
// ==========================================================================
const ErrorHandler = {
    init() {
        window.addEventListener('error', this.handleError.bind(this));
        window.addEventListener('unhandledrejection', this.handlePromiseRejection.bind(this));
    },

    handleError(event) {
        console.error('JavaScript Error:', event.error);

        // Send to analytics if enabled
        if (CONFIG.analytics.enabled && typeof gtag !== 'undefined') {
            gtag('event', 'exception', {
                description: event.error?.message || 'Unknown error',
                fatal: false
            });
        }
    },

    handlePromiseRejection(event) {
        console.error('Unhandled Promise Rejection:', event.reason);

        // Prevent the default browser behavior
        event.preventDefault();

        // Send to analytics if enabled
        if (CONFIG.analytics.enabled && typeof gtag !== 'undefined') {
            gtag('event', 'exception', {
                description: event.reason?.message || 'Promise rejection',
                fatal: false
            });
        }
    }
};

// ==========================================================================
// Main App Controller
// ==========================================================================
const App = {
    init() {
        // Initialize core modules
        Navigation.init();
        Animations.init();
        Performance.init();
        Analytics.init();
        ErrorHandler.init();

        // Setup global event listeners
        this.bindGlobalEvents();

        // Initialize page-specific functionality
        this.initPageSpecific();

        console.log('Portfolio site initialized successfully');
    },

    bindGlobalEvents() {
        // Handle smooth scrolling for anchor links
        document.addEventListener('click', (e) => {
            const link = e.target.closest('a[href^="#"]');
            if (!link) return;

            e.preventDefault();
            const targetId = link.getAttribute('href').substring(1);
            const targetElement = document.getElementById(targetId);

            if (targetElement) {
                Utils.scrollToElement(targetElement, 100);
            }
        });

        // Handle external links
        document.addEventListener('click', (e) => {
            const link = e.target.closest('a[target="_blank"]');
            if (link) {
                // Add security attributes
                link.rel = 'noopener noreferrer';

                // Track external link clicks
                Analytics.trackEvent('external_link_click', link.href, 'outbound');
            }
        });
    },

    initPageSpecific() {
        const path = window.location.pathname;

        // Initialize page-specific modules based on current page
        if (path.includes('/Work')) {
            // Portfolio-specific initialization would go here
        } else if (path.includes('/Contact')) {
            // Contact-specific initialization would go here
        } else if (path.includes('/Services')) {
            // Services-specific initialization would go here
        }
    }
};

// ==========================================================================
// DOM Ready and Initialization
// ==========================================================================
document.addEventListener('DOMContentLoaded', () => {
    App.init();
});

// Handle page visibility changes for analytics
document.addEventListener('visibilitychange', () => {
    if (document.hidden) {
        Analytics.trackEvent('page_hidden', '', 'engagement');
    } else {
        Analytics.trackEvent('page_visible', '', 'engagement');
    }
});

// Export for use in other modules
window.PortfolioApp = {
    Utils,
    Navigation,
    Animations,
    Performance,
    Analytics,
    CONFIG
};