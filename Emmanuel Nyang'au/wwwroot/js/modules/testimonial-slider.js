/**
 * Testimonial Slider Component Handler
 * Handles slider functionality, auto-play, navigation, and analytics
 */

class TestimonialSlider {
    constructor(sliderId, options = {}) {
        this.sliderId = sliderId;
        this.slider = document.getElementById(sliderId);
        this.options = {
            displayType: 'slider',
            source: 'unknown',
            enableAnalytics: true,
            autoPlay: true,
            autoPlayInterval: 5000,
            enableHoverPause: true,
            showNavigation: true,
            showIndicators: true,
            testimonialCount: 0,
            ...options
        };

        this.currentSlide = 0;
        this.totalSlides = 0;
        this.isPlaying = false;
        this.playInterval = null;
        this.isPaused = false;

        this.init();
    }

    init() {
        if (!this.slider) {
            console.error(`Testimonial slider with ID '${this.sliderId}' not found`);
            return;
        }

        this.setupElements();
        this.calculateSlides();
        this.setupEventListeners();
        this.setupAutoPlay();
        this.setupKeyboardControls();
        this.setupTouchGestures();
        this.trackSliderView();

        console.log(`Testimonial slider '${this.sliderId}' initialized`);
    }

    setupElements() {
        this.track = this.slider.querySelector('.testimonial-track');
        this.slides = this.slider.querySelectorAll('.testimonial-slide');
        this.prevBtn = this.slider.parentElement.querySelector('.slider-prev');
        this.nextBtn = this.slider.parentElement.querySelector('.slider-next');
        this.indicators = this.slider.parentElement.querySelectorAll('.slider-indicator');
        this.sliderContainer = this.slider.closest('.testimonial-slider-container');
    }

    calculateSlides() {
        this.totalSlides = this.slides.length;
        this.updateSlideWidth();
    }

    updateSlideWidth() {
        this.slides.forEach(slide => {
            slide.style.flex = '0 0 100%';
        });
    }

    setupEventListeners() {
        // Navigation buttons
        if (this.prevBtn) {
            this.prevBtn.addEventListener('click', () => this.prevSlide());
        }

        if (this.nextBtn) {
            this.nextBtn.addEventListener('click', () => this.nextSlide());
        }

        // Indicators
        this.indicators.forEach((indicator, index) => {
            indicator.addEventListener('click', () => this.goToSlide(index));
        });

        // Hover pause/resume
        if (this.options.enableHoverPause && this.sliderContainer) {
            this.sliderContainer.addEventListener('mouseenter', () => this.pauseAutoPlay());
            this.sliderContainer.addEventListener('mouseleave', () => this.resumeAutoPlay());
        }

        // Focus pause/resume
        this.slider.addEventListener('focusin', () => this.pauseAutoPlay());
        this.slider.addEventListener('focusout', () => this.resumeAutoPlay());

        // Visibility change handling
        document.addEventListener('visibilitychange', () => {
            if (document.hidden) {
                this.pauseAutoPlay();
            } else {
                this.resumeAutoPlay();
            }
        });
    }

    setupAutoPlay() {
        if (this.options.autoPlay && this.totalSlides > 1) {
            this.startAutoPlay();
        }
    }

    setupKeyboardControls() {
        this.slider.addEventListener('keydown', (e) => {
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
                case ' ':
                    e.preventDefault();
                    this.toggleAutoPlay();
                    break;
            }
        });
    }

    setupTouchGestures() {
        let startX = 0;
        let currentX = 0;
        let isDragging = false;
        let startTime = 0;

        this.slider.addEventListener('touchstart', (e) => {
            startX = e.touches[0].clientX;
            currentX = startX;
            isDragging = true;
            startTime = Date.now();
            this.pauseAutoPlay();
        }, { passive: true });

        this.slider.addEventListener('touchmove', (e) => {
            if (!isDragging) return;
            currentX = e.touches[0].clientX;

            const diff = startX - currentX;
            const percentage = (diff / this.slider.offsetWidth) * 100;
            const currentTransform = -(this.currentSlide * 100);
            const newTransform = currentTransform - percentage;

            this.track.style.transform = `translateX(${newTransform}%)`;
        }, { passive: true });

        this.slider.addEventListener('touchend', () => {
            if (!isDragging) return;
            isDragging = false;

            const diff = startX - currentX;
            const threshold = this.slider.offsetWidth * 0.2; // 20% threshold
            const timeDiff = Date.now() - startTime;
            const velocity = Math.abs(diff) / timeDiff;

            // Quick swipe or significant movement
            if (velocity > 0.5 || Math.abs(diff) > threshold) {
                if (diff > 0) {
                    this.nextSlide();
                } else {
                    this.prevSlide();
                }
            } else {
                // Reset to current position
                this.updateSlider();
            }

            this.resumeAutoPlay();
        }, { passive: true });
    }

    nextSlide() {
        this.currentSlide = (this.currentSlide + 1) % this.totalSlides;
        this.updateSlider();
        this.trackSlideChange('next');
    }

    prevSlide() {
        this.currentSlide = this.currentSlide === 0 ? this.totalSlides - 1 : this.currentSlide - 1;
        this.updateSlider();
        this.trackSlideChange('prev');
    }

    goToSlide(slideIndex) {
        if (slideIndex >= 0 && slideIndex < this.totalSlides && slideIndex !== this.currentSlide) {
            this.currentSlide = slideIndex;
            this.updateSlider();
            this.trackSlideChange('indicator');
        }
    }

    updateSlider() {
        if (!this.track) return;

        const translateX = -(this.currentSlide * 100);
        this.track.style.transform = `translateX(${translateX}%)`;

        this.updateIndicators();
        this.updateNavigationButtons();
        this.updateSlideVisibility();
    }

    updateIndicators() {
        this.indicators.forEach((indicator, index) => {
            if (index === this.currentSlide) {
                indicator.classList.add('bg-blue-600');
                indicator.classList.remove('bg-gray-300');
                indicator.setAttribute('aria-current', 'true');
            } else {
                indicator.classList.remove('bg-blue-600');
                indicator.classList.add('bg-gray-300');
                indicator.removeAttribute('aria-current');
            }
        });
    }

    updateNavigationButtons() {
        if (this.prevBtn) {
            this.prevBtn.setAttribute('aria-label', `Previous testimonial (${this.currentSlide + 1} of ${this.totalSlides})`);
        }

        if (this.nextBtn) {
            this.nextBtn.setAttribute('aria-label', `Next testimonial (${this.currentSlide + 1} of ${this.totalSlides})`);
        }
    }

    updateSlideVisibility() {
        this.slides.forEach((slide, index) => {
            const isVisible = index === this.currentSlide;
            slide.setAttribute('aria-hidden', !isVisible);

            if (isVisible) {
                slide.setAttribute('tabindex', '0');
            } else {
                slide.setAttribute('tabindex', '-1');
            }
        });
    }

    startAutoPlay() {
        if (this.isPlaying || this.totalSlides <= 1) return;

        this.isPlaying = true;
        this.playInterval = setInterval(() => {
            if (!this.isPaused) {
                this.nextSlide();
            }
        }, this.options.autoPlayInterval);

        this.trackEvent('autoplay_start');
    }

    pauseAutoPlay() {
        this.isPaused = true;
        this.trackEvent('autoplay_pause');
    }

    resumeAutoPlay() {
        if (this.isPlaying) {
            this.isPaused = false;
            this.trackEvent('autoplay_resume');
        }
    }

    stopAutoPlay() {
        this.isPlaying = false;
        this.isPaused = false;
        if (this.playInterval) {
            clearInterval(this.playInterval);
            this.playInterval = null;
        }
        this.trackEvent('autoplay_stop');
    }

    toggleAutoPlay() {
        if (this.isPlaying) {
            this.stopAutoPlay();
        } else {
            this.startAutoPlay();
        }
    }

    trackSliderView() {
        this.trackEvent('slider_view', {
            total_testimonials: this.totalSlides,
            auto_play: this.options.autoPlay,
            display_type: this.options.displayType
        });
    }

    trackSlideChange(action) {
        const currentTestimonial = this.slides[this.currentSlide];
        const testimonialId = currentTestimonial?.dataset.testimonialId;
        const clientName = currentTestimonial?.dataset.client;
        const rating = currentTestimonial?.dataset.rating;

        this.trackEvent('slide_change', {
            action: action,
            slide_index: this.currentSlide + 1,
            total_slides: this.totalSlides,
            testimonial_id: testimonialId,
            client_name: clientName,
            rating: rating
        });
    }

    trackEvent(eventName, data = {}) {
        if (!this.options.enableAnalytics) return;

        // Google Analytics 4
        if (typeof gtag !== 'undefined') {
            gtag('event', eventName, {
                event_category: 'testimonial_slider',
                slider_id: this.sliderId,
                display_type: this.options.displayType,
                source: this.options.source,
                ...data
            });
        }

        // Custom analytics
        if (typeof window.analytics !== 'undefined' && window.analytics.track) {
            window.analytics.track(eventName, {
                sliderId: this.sliderId,
                displayType: this.options.displayType,
                source: this.options.source,
                ...data
            });
        }

        // Console logging in development
        if (window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1') {
            console.log('Testimonial Slider Analytics:', eventName, data);
        }
    }

    // Public methods
    getCurrentSlide() {
        return this.currentSlide;
    }

    getTotalSlides() {
        return this.totalSlides;
    }

    isAutoPlaying() {
        return this.isPlaying && !this.isPaused;
    }

    destroy() {
        this.stopAutoPlay();

        // Clean up event listeners
        if (this.prevBtn) {
            this.prevBtn.removeEventListener('click', this.prevSlide);
        }
        if (this.nextBtn) {
            this.nextBtn.removeEventListener('click', this.nextSlide);
        }

        this.indicators.forEach((indicator, index) => {
            indicator.removeEventListener('click', () => this.goToSlide(index));
        });
    }
}

// Global functions for external access
window.testimonialSliders = {};

function initializeTestimonialSlider(sliderId, options = {}) {
    window.testimonialSliders[sliderId] = new TestimonialSlider(sliderId, options);
    return window.testimonialSliders[sliderId];
}

function getTestimonialSlider(sliderId) {
    return window.testimonialSliders[sliderId] || null;
}

// Auto-initialize testimonial sliders
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('[data-component="testimonial-slider"]').forEach(slider => {
        const sliderId = slider.querySelector('.testimonial-slider-wrapper')?.id;
        if (!sliderId) return;

        const options = {
            displayType: slider.dataset.displayType || 'slider',
            source: slider.dataset.source || 'unknown',
            enableAnalytics: slider.dataset.analytics !== 'false',
            autoPlay: slider.dataset.autoplay !== 'false',
            autoPlayInterval: parseInt(slider.dataset.interval) || 5000,
            enableHoverPause: slider.dataset.hoverPause !== 'false',
            showNavigation: slider.dataset.navigation !== 'false',
            showIndicators: slider.dataset.indicators !== 'false'
        };

        if (!window.testimonialSliders[sliderId]) {
            initializeTestimonialSlider(sliderId, options);
        }
    });
});

// Utility functions
const TestimonialSliderUtils = {
    // Control all sliders
    pauseAll: function () {
        Object.values(window.testimonialSliders).forEach(slider => {
            slider.pauseAutoPlay();
        });
    },

    resumeAll: function () {
        Object.values(window.testimonialSliders).forEach(slider => {
            slider.resumeAutoPlay();
        });
    },

    // Get slider statistics
    getSliderStats: function (sliderId) {
        const slider = getTestimonialSlider(sliderId);
        if (!slider) return null;

        return {
            currentSlide: slider.getCurrentSlide() + 1,
            totalSlides: slider.getTotalSlides(),
            isPlaying: slider.isAutoPlaying(),
            options: slider.options
        };
    },

    // Navigate to specific testimonial
    goToTestimonial: function (sliderId, testimonialId) {
        const slider = getTestimonialSlider(sliderId);
        if (!slider) return;

        const slides = slider.slides;
        for (let i = 0; i < slides.length; i++) {
            if (slides[i].dataset.testimonialId === testimonialId.toString()) {
                slider.goToSlide(i);
                break;
            }
        }
    }
};

// Intersection Observer for lazy loading testimonial content
const observeTestimonialSliders = () => {
    if ('IntersectionObserver' in window) {
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const slider = entry.target;
                    const sliderId = slider.querySelector('.testimonial-slider-wrapper')?.id;

                    if (sliderId && !window.testimonialSliders[sliderId]) {
                        // Initialize slider when it comes into view
                        const options = {
                            displayType: slider.dataset.displayType || 'slider',
                            source: slider.dataset.source || 'unknown',
                            enableAnalytics: slider.dataset.analytics !== 'false'
                        };

                        initializeTestimonialSlider(sliderId, options);
                    }

                    observer.unobserve(entry.target);
                }
            });
        }, {
            rootMargin: '50px 0px',
            threshold: 0.1
        });

        document.querySelectorAll('[data-component="testimonial-slider"]').forEach(slider => {
            observer.observe(slider);
        });
    }
};

// Initialize observers when DOM is loaded
document.addEventListener('DOMContentLoaded', observeTestimonialSliders);

// Export for module usage
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { TestimonialSlider, TestimonialSliderUtils };
}