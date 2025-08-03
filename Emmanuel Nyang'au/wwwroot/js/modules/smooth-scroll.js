/**
 * Smooth Scroll Module
 * Handles smooth scrolling navigation, scroll animations, and scroll-triggered effects
 * Provides customizable easing functions and performance optimizations
 */

class SmoothScroll {
    constructor(options = {}) {
        this.options = {
            // Scroll behavior options
            duration: 800,
            easing: 'easeInOutCubic',
            offset: 0,
            updateURL: true,

            // Selectors
            trigger: '[data-scroll-to]',
            scrollContainer: null, // null = window

            // Performance options
            cancelOnUserAction: true,
            enableNativeSmooth: false,

            // Animation options
            enableScrollAnimations: true,
            animationThreshold: 0.2,
            animationDelay: 100,

            // Callbacks
            beforeScroll: null,
            afterScroll: null,
            onProgress: null,

            ...options
        };

        this.isScrolling = false;
        this.animationFrame = null;
        this.scrollElements = new Map();
        this.observers = [];

        // Easing functions
        this.easingFunctions = {
            linear: t => t,
            easeInQuad: t => t * t,
            easeOutQuad: t => t * (2 - t),
            easeInOutQuad: t => t < 0.5 ? 2 * t * t : -1 + (4 - 2 * t) * t,
            easeInCubic: t => t * t * t,
            easeOutCubic: t => (--t) * t * t + 1,
            easeInOutCubic: t => t < 0.5 ? 4 * t * t * t : (t - 1) * (2 * t - 2) * (2 * t - 2) + 1,
            easeInQuart: t => t * t * t * t,
            easeOutQuart: t => 1 - (--t) * t * t * t,
            easeInOutQuart: t => t < 0.5 ? 8 * t * t * t * t : 1 - 8 * (--t) * t * t * t,
            easeInSine: t => 1 - Math.cos(t * Math.PI / 2),
            easeOutSine: t => Math.sin(t * Math.PI / 2),
            easeInOutSine: t => -(Math.cos(Math.PI * t) - 1) / 2,
            bounce: t => {
                if (t < 1 / 2.75) return 7.5625 * t * t;
                if (t < 2 / 2.75) return 7.5625 * (t -= 1.5 / 2.75) * t + 0.75;
                if (t < 2.5 / 2.75) return 7.5625 * (t -= 2.25 / 2.75) * t + 0.9375;
                return 7.5625 * (t -= 2.625 / 2.75) * t + 0.984375;
            }
        };

        this.init();
    }

    /**
     * Initialize smooth scroll functionality
     */
    init() {
        this.setupEventListeners();
        this.setupScrollContainer();

        if (this.options.enableScrollAnimations) {
            this.setupScrollAnimations();
        }

        // Handle initial hash in URL
        if (window.location.hash) {
            setTimeout(() => {
                this.scrollToHash(window.location.hash);
            }, 100);
        }
    }

    /**
     * Setup event listeners
     */
    setupEventListeners() {
        // Click handlers for scroll triggers
        document.addEventListener('click', this.handleClick.bind(this));

        // Handle browser back/forward buttons
        window.addEventListener('popstate', this.handlePopState.bind(this));

        // Cancel scroll on user interaction
        if (this.options.cancelOnUserAction) {
            ['wheel', 'touchstart', 'keydown'].forEach(event => {
                document.addEventListener(event, this.cancelScroll.bind(this), { passive: true });
            });
        }

        // Handle window resize
        let resizeTimer;
        window.addEventListener('resize', () => {
            clearTimeout(resizeTimer);
            resizeTimer = setTimeout(() => {
                this.recalculateElements();
            }, 250);
        });
    }

    /**
     * Setup scroll container
     */
    setupScrollContainer() {
        this.scrollContainer = this.options.scrollContainer
            ? document.querySelector(this.options.scrollContainer)
            : window;
    }

    /**
     * Handle click events on scroll triggers
     */
    handleClick(event) {
        const trigger = event.target.closest(this.options.trigger);
        if (!trigger) return;

        event.preventDefault();

        const target = this.getScrollTarget(trigger);
        if (!target) return;

        const offset = this.getOffset(trigger);
        this.scrollTo(target, {
            offset: offset,
            trigger: trigger
        });
    }

    /**
     * Handle browser back/forward navigation
     */
    handlePopState(event) {
        if (window.location.hash) {
            setTimeout(() => {
                this.scrollToHash(window.location.hash);
            }, 10);
        }
    }

    /**
     * Get scroll target from trigger element
     */
    getScrollTarget(trigger) {
        const targetSelector = trigger.dataset.scrollTo || trigger.getAttribute('href');

        if (!targetSelector) return null;

        // Handle different target types
        if (targetSelector === '#top' || targetSelector === 'top') {
            return { offsetTop: 0 };
        }

        if (targetSelector.startsWith('#')) {
            return document.querySelector(targetSelector);
        }

        if (targetSelector.startsWith('.')) {
            return document.querySelector(targetSelector);
        }

        // Try as ID first, then as selector
        return document.getElementById(targetSelector) || document.querySelector(targetSelector);
    }

    /**
     * Get offset for specific trigger
     */
    getOffset(trigger) {
        const triggerOffset = parseInt(trigger.dataset.scrollOffset) || 0;
        return this.options.offset + triggerOffset;
    }

    /**
     * Scroll to target element
     */
    scrollTo(target, options = {}) {
        if (!target) return Promise.reject(new Error('Target element not found'));

        const config = { ...this.options, ...options };

        // Get target position
        const targetPosition = typeof target === 'number'
            ? target
            : this.getElementPosition(target) - config.offset;

        const startPosition = this.getScrollPosition();
        const distance = targetPosition - startPosition;

        // If distance is very small, skip animation
        if (Math.abs(distance) < 1) {
            return Promise.resolve();
        }

        // Use native smooth scroll if enabled and supported
        if (config.enableNativeSmooth && 'scrollBehavior' in document.documentElement.style) {
            return this.nativeSmoothScroll(targetPosition);
        }

        // Custom smooth scroll animation
        return this.animateScroll(startPosition, targetPosition, config);
    }

    /**
     * Native smooth scroll implementation
     */
    nativeSmoothScroll(targetPosition) {
        return new Promise((resolve) => {
            if (this.scrollContainer === window) {
                window.scrollTo({
                    top: targetPosition,
                    behavior: 'smooth'
                });
            } else {
                this.scrollContainer.scrollTo({
                    top: targetPosition,
                    behavior: 'smooth'
                });
            }

            // Estimate completion time
            setTimeout(resolve, this.options.duration);
        });
    }

    /**
     * Custom animated scroll implementation
     */
    animateScroll(start, target, config) {
        return new Promise((resolve, reject) => {
            const distance = target - start;
            const startTime = performance.now();

            // Call beforeScroll callback
            if (config.beforeScroll) {
                config.beforeScroll(config.trigger, target);
            }

            this.isScrolling = true;

            const animate = (currentTime) => {
                if (!this.isScrolling) {
                    reject(new Error('Scroll cancelled'));
                    return;
                }

                const elapsed = currentTime - startTime;
                const progress = Math.min(elapsed / config.duration, 1);

                // Apply easing function
                const easingFunction = this.easingFunctions[config.easing] || this.easingFunctions.easeInOutCubic;
                const easedProgress = easingFunction(progress);

                // Calculate current position
                const currentPosition = start + (distance * easedProgress);

                // Update scroll position
                this.setScrollPosition(currentPosition);

                // Call progress callback
                if (config.onProgress) {
                    config.onProgress(progress, currentPosition);
                }

                // Continue animation or complete
                if (progress < 1) {
                    this.animationFrame = requestAnimationFrame(animate);
                } else {
                    this.completeScroll(config, resolve);
                }
            };

            this.animationFrame = requestAnimationFrame(animate);
        });
    }

    /**
     * Complete scroll animation
     */
    completeScroll(config, resolve) {
        this.isScrolling = false;

        // Update URL if enabled
        if (config.updateURL && config.trigger) {
            const href = config.trigger.getAttribute('href');
            if (href && href.startsWith('#')) {
                history.pushState(null, null, href);
            }
        }

        // Call afterScroll callback
        if (config.afterScroll) {
            config.afterScroll(config.trigger);
        }

        // Dispatch custom event
        document.dispatchEvent(new CustomEvent('smoothScrollComplete', {
            detail: { trigger: config.trigger }
        }));

        resolve();
    }

    /**
     * Cancel current scroll animation
     */
    cancelScroll() {
        if (this.isScrolling) {
            this.isScrolling = false;
            if (this.animationFrame) {
                cancelAnimationFrame(this.animationFrame);
                this.animationFrame = null;
            }
        }
    }

    /**
     * Scroll to hash target
     */
    scrollToHash(hash) {
        const target = document.querySelector(hash);
        if (target) {
            this.scrollTo(target, { updateURL: false });
        }
    }

    /**
     * Get current scroll position
     */
    getScrollPosition() {
        return this.scrollContainer === window
            ? window.pageYOffset || document.documentElement.scrollTop
            : this.scrollContainer.scrollTop;
    }

    /**
     * Set scroll position
     */
    setScrollPosition(position) {
        if (this.scrollContainer === window) {
            window.scrollTo(0, position);
        } else {
            this.scrollContainer.scrollTop = position;
        }
    }

    /**
     * Get element position relative to document
     */
    getElementPosition(element) {
        if (typeof element === 'number') return element;

        let offsetTop = 0;
        let currentElement = element;

        while (currentElement) {
            offsetTop += currentElement.offsetTop;
            currentElement = currentElement.offsetParent;
        }

        return offsetTop;
    }

    /**
     * Setup scroll-triggered animations
     */
    setupScrollAnimations() {
        // Find elements with scroll animations
        const animatedElements = document.querySelectorAll('[data-scroll-animation]');

        animatedElements.forEach(element => {
            this.setupElementAnimation(element);
        });

        // Setup intersection observer for scroll animations
        if ('IntersectionObserver' in window) {
            this.setupAnimationObserver();
        } else {
            // Fallback: trigger all animations immediately
            animatedElements.forEach(element => {
                this.triggerAnimation(element);
            });
        }
    }

    /**
     * Setup individual element animation
     */
    setupElementAnimation(element) {
        const animationType = element.dataset.scrollAnimation;
        const delay = parseInt(element.dataset.scrollDelay) || 0;
        const duration = parseInt(element.dataset.scrollDuration) || 600;

        // Store animation config
        this.scrollElements.set(element, {
            type: animationType,
            delay: delay,
            duration: duration,
            triggered: false
        });

        // Apply initial animation state
        this.prepareElementForAnimation(element, animationType);
    }

    /**
     * Prepare element for animation
     */
    prepareElementForAnimation(element, animationType) {
        element.style.transition = `all ${this.scrollElements.get(element).duration}ms ease-out`;

        switch (animationType) {
            case 'fadeIn':
                element.style.opacity = '0';
                break;
            case 'fadeInUp':
                element.style.opacity = '0';
                element.style.transform = 'translateY(30px)';
                break;
            case 'fadeInDown':
                element.style.opacity = '0';
                element.style.transform = 'translateY(-30px)';
                break;
            case 'fadeInLeft':
                element.style.opacity = '0';
                element.style.transform = 'translateX(-30px)';
                break;
            case 'fadeInRight':
                element.style.opacity = '0';
                element.style.transform = 'translateX(30px)';
                break;
            case 'scaleIn':
                element.style.opacity = '0';
                element.style.transform = 'scale(0.8)';
                break;
            case 'slideInUp':
                element.style.transform = 'translateY(100%)';
                break;
            case 'slideInDown':
                element.style.transform = 'translateY(-100%)';
                break;
        }
    }

    /**
     * Setup intersection observer for animations
     */
    setupAnimationObserver() {
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const config = this.scrollElements.get(entry.target);
                    if (config && !config.triggered) {
                        setTimeout(() => {
                            this.triggerAnimation(entry.target);
                        }, config.delay);
                        config.triggered = true;
                    }
                }
            });
        }, {
            threshold: this.options.animationThreshold,
            rootMargin: '0px 0px -50px 0px'
        });

        this.scrollElements.forEach((config, element) => {
            observer.observe(element);
        });

        this.observers.push(observer);
    }

    /**
     * Trigger animation for element
     */
    triggerAnimation(element) {
        const config = this.scrollElements.get(element);
        if (!config) return;

        switch (config.type) {
            case 'fadeIn':
                element.style.opacity = '1';
                break;
            case 'fadeInUp':
            case 'fadeInDown':
            case 'fadeInLeft':
            case 'fadeInRight':
                element.style.opacity = '1';
                element.style.transform = 'translateY(0) translateX(0)';
                break;
            case 'scaleIn':
                element.style.opacity = '1';
                element.style.transform = 'scale(1)';
                break;
            case 'slideInUp':
            case 'slideInDown':
                element.style.transform = 'translateY(0)';
                break;
        }

        // Dispatch animation event
        element.dispatchEvent(new CustomEvent('scrollAnimationTriggered', {
            bubbles: true,
            detail: { type: config.type }
        }));
    }

    /**
     * Recalculate element positions on resize
     */
    recalculateElements() {
        // Clear existing observers
        this.observers.forEach(observer => observer.disconnect());
        this.observers = [];

        // Reinitialize scroll animations
        if (this.options.enableScrollAnimations) {
            this.setupAnimationObserver();
        }
    }

    /**
     * Public API methods
     */

    /**
     * Scroll to specific position
     */
    scrollToPosition(position, duration = null) {
        return this.scrollTo(position, {
            duration: duration || this.options.duration
        });
    }

    /**
     * Scroll to top of page
     */
    scrollToTop(duration = null) {
        return this.scrollToPosition(0, duration);
    }

    /**
     * Scroll to element by selector
     */
    scrollToElement(selector, options = {}) {
        const element = document.querySelector(selector);
        if (!element) {
            return Promise.reject(new Error(`Element not found: ${selector}`));
        }
        return this.scrollTo(element, options);
    }

    /**
     * Add new scroll trigger
     */
    addTrigger(element, targetSelector, options = {}) {
        element.dataset.scrollTo = targetSelector;
        if (options.offset) {
            element.dataset.scrollOffset = options.offset;
        }
    }

    /**
     * Remove scroll trigger
     */
    removeTrigger(element) {
        delete element.dataset.scrollTo;
        delete element.dataset.scrollOffset;
    }

    /**
     * Refresh all animations (useful for dynamic content)
     */
    refreshAnimations() {
        if (this.options.enableScrollAnimations) {
            this.setupScrollAnimations();
        }
    }

    /**
     * Destroy smooth scroll instance
     */
    destroy() {
        this.cancelScroll();

        // Disconnect observers
        this.observers.forEach(observer => observer.disconnect());
        this.observers = [];

        // Clear stored elements
        this.scrollElements.clear();

        // Remove event listeners would require storing references
        // For now, just mark as destroyed
        this.destroyed = true;
    }
}

// Utility functions

/**
 * Initialize smooth scroll with default options
 */
function initSmoothScroll(options = {}) {
    return new SmoothScroll(options);
}

/**
 * Quick scroll to element
 */
function scrollToElement(selector, options = {}) {
    const element = document.querySelector(selector);
    if (element) {
        const smoother = new SmoothScroll(options);
        return smoother.scrollTo(element);
    }
    return Promise.reject(new Error('Element not found'));
}

/**
 * Quick scroll to top
 */
function scrollToTop(duration = 800) {
    const smoother = new SmoothScroll({ duration });
    return smoother.scrollToTop();
}

// Export for module usage
export {
    SmoothScroll,
    initSmoothScroll,
    scrollToElement,
    scrollToTop
};

// Auto-initialize if not using modules
if (typeof module === 'undefined') {
    // Auto-initialize when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', () => {
            window.smoothScroll = initSmoothScroll();
        });
    } else {
        window.smoothScroll = initSmoothScroll();
    }
}