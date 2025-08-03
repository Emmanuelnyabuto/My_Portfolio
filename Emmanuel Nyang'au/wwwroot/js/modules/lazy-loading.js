/**
 * Lazy Loading Module
 * Handles lazy loading of images, videos, and content sections
 * Provides intersection observer-based loading with fallbacks
 */

class LazyLoader {
    constructor(options = {}) {
        this.options = {
            // Default options
            rootMargin: '50px 0px',
            threshold: 0.1,
            enablePlaceholder: true,
            fadeInDuration: 300,
            retryAttempts: 3,
            retryDelay: 1000,
            loadingClass: 'lazy-loading',
            loadedClass: 'lazy-loaded',
            errorClass: 'lazy-error',
            ...options
        };

        this.observer = null;
        this.loadingQueue = new Map();
        this.retryCount = new Map();
        this.isSupported = 'IntersectionObserver' in window;

        this.init();
    }

    /**
     * Initialize the lazy loader
     */
    init() {
        if (this.isSupported) {
            this.setupIntersectionObserver();
        } else {
            // Fallback for older browsers
            this.loadAllImages();
        }

        this.setupEventListeners();
        this.observeElements();
    }

    /**
     * Setup intersection observer for modern browsers
     */
    setupIntersectionObserver() {
        this.observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    this.loadElement(entry.target);
                    this.observer.unobserve(entry.target);
                }
            });
        }, {
            rootMargin: this.options.rootMargin,
            threshold: this.options.threshold
        });
    }

    /**
     * Setup event listeners for dynamic content
     */
    setupEventListeners() {
        // Listen for new content being added to the DOM
        document.addEventListener('DOMContentLoaded', () => {
            this.observeElements();
        });

        // Listen for custom events to trigger lazy loading
        document.addEventListener('lazyload:refresh', () => {
            this.observeElements();
        });

        // Handle window resize for responsive images
        let resizeTimer;
        window.addEventListener('resize', () => {
            clearTimeout(resizeTimer);
            resizeTimer = setTimeout(() => {
                this.handleResize();
            }, 250);
        });
    }

    /**
     * Observe all lazy-loadable elements
     */
    observeElements() {
        const elements = document.querySelectorAll('[data-lazy]');

        elements.forEach(element => {
            if (!element.dataset.observed) {
                this.prepareElement(element);

                if (this.isSupported) {
                    this.observer.observe(element);
                } else {
                    this.loadElement(element);
                }

                element.dataset.observed = 'true';
            }
        });
    }

    /**
     * Prepare element for lazy loading
     */
    prepareElement(element) {
        const tagName = element.tagName.toLowerCase();

        // Add loading class
        element.classList.add(this.options.loadingClass);

        if (tagName === 'img') {
            this.prepareImage(element);
        } else if (tagName === 'video') {
            this.prepareVideo(element);
        } else if (tagName === 'iframe') {
            this.prepareIframe(element);
        } else {
            this.prepareBackgroundImage(element);
        }
    }

    /**
     * Prepare image element
     */
    prepareImage(img) {
        // Store original src
        if (img.src && !img.dataset.lazy) {
            img.dataset.lazy = img.src;
            img.removeAttribute('src');
        }

        // Add placeholder if enabled
        if (this.options.enablePlaceholder && !img.src) {
            img.src = this.generatePlaceholder(img);
        }

        // Handle srcset for responsive images
        if (img.srcset && !img.dataset.lazySrcset) {
            img.dataset.lazySrcset = img.srcset;
            img.removeAttribute('srcset');
        }

        // Add error handling
        img.addEventListener('error', () => this.handleError(img));
        img.addEventListener('load', () => this.handleLoad(img));
    }

    /**
     * Prepare video element
     */
    prepareVideo(video) {
        // Store original sources
        const sources = video.querySelectorAll('source');
        sources.forEach(source => {
            if (source.src && !source.dataset.lazy) {
                source.dataset.lazy = source.src;
                source.removeAttribute('src');
            }
        });

        // Store video poster
        if (video.poster && !video.dataset.lazyPoster) {
            video.dataset.lazyPoster = video.poster;
            video.removeAttribute('poster');
        }
    }

    /**
     * Prepare iframe element
     */
    prepareIframe(iframe) {
        if (iframe.src && !iframe.dataset.lazy) {
            iframe.dataset.lazy = iframe.src;
            iframe.removeAttribute('src');
        }
    }

    /**
     * Prepare background image
     */
    prepareBackgroundImage(element) {
        const bgImage = element.dataset.lazy;
        if (bgImage) {
            element.style.backgroundImage = 'none';
        }
    }

    /**
     * Load an element when it comes into view
     */
    async loadElement(element) {
        const tagName = element.tagName.toLowerCase();

        try {
            if (tagName === 'img') {
                await this.loadImage(element);
            } else if (tagName === 'video') {
                await this.loadVideo(element);
            } else if (tagName === 'iframe') {
                await this.loadIframe(element);
            } else {
                await this.loadBackgroundImage(element);
            }
        } catch (error) {
            console.warn('Lazy loading failed for element:', element, error);
            this.handleError(element);
        }
    }

    /**
     * Load image with proper error handling
     */
    loadImage(img) {
        return new Promise((resolve, reject) => {
            const tempImg = new Image();

            tempImg.onload = () => {
                // Set the actual image source
                img.src = tempImg.src;

                // Handle srcset
                if (img.dataset.lazySrcset) {
                    img.srcset = img.dataset.lazySrcset;
                    delete img.dataset.lazySrcset;
                }

                resolve();
            };

            tempImg.onerror = () => {
                reject(new Error('Image failed to load'));
            };

            // Start loading the image
            tempImg.src = img.dataset.lazy;
        });
    }

    /**
     * Load video element
     */
    loadVideo(video) {
        return new Promise((resolve) => {
            // Load poster image first
            if (video.dataset.lazyPoster) {
                video.poster = video.dataset.lazyPoster;
                delete video.dataset.lazyPoster;
            }

            // Load video sources
            const sources = video.querySelectorAll('source');
            sources.forEach(source => {
                if (source.dataset.lazy) {
                    source.src = source.dataset.lazy;
                    delete source.dataset.lazy;
                }
            });

            // Reload video to apply new sources
            video.load();

            video.addEventListener('loadeddata', resolve, { once: true });
            video.addEventListener('error', resolve, { once: true });
        });
    }

    /**
     * Load iframe element
     */
    loadIframe(iframe) {
        return new Promise((resolve) => {
            iframe.src = iframe.dataset.lazy;

            iframe.addEventListener('load', resolve, { once: true });
            iframe.addEventListener('error', resolve, { once: true });
        });
    }

    /**
     * Load background image
     */
    loadBackgroundImage(element) {
        return new Promise((resolve, reject) => {
            const bgImage = element.dataset.lazy;

            const tempImg = new Image();
            tempImg.onload = () => {
                element.style.backgroundImage = `url(${bgImage})`;
                resolve();
            };

            tempImg.onerror = () => {
                reject(new Error('Background image failed to load'));
            };

            tempImg.src = bgImage;
        });
    }

    /**
     * Handle successful load
     */
    handleLoad(element) {
        element.classList.remove(this.options.loadingClass);
        element.classList.add(this.options.loadedClass);

        // Add fade-in animation
        if (this.options.fadeInDuration > 0) {
            element.style.transition = `opacity ${this.options.fadeInDuration}ms ease-in-out`;
            element.style.opacity = '0';

            requestAnimationFrame(() => {
                element.style.opacity = '1';
            });
        }

        // Clear retry count
        this.retryCount.delete(element);

        // Dispatch custom event
        element.dispatchEvent(new CustomEvent('lazyloaded', {
            bubbles: true,
            detail: { element }
        }));
    }

    /**
     * Handle loading errors with retry logic
     */
    handleError(element) {
        const retries = this.retryCount.get(element) || 0;

        if (retries < this.options.retryAttempts) {
            this.retryCount.set(element, retries + 1);

            setTimeout(() => {
                this.loadElement(element);
            }, this.options.retryDelay * (retries + 1));
        } else {
            element.classList.remove(this.options.loadingClass);
            element.classList.add(this.options.errorClass);

            // Set fallback image for img elements
            if (element.tagName.toLowerCase() === 'img') {
                element.src = this.generateErrorPlaceholder(element);
            }

            // Dispatch error event
            element.dispatchEvent(new CustomEvent('lazyerror', {
                bubbles: true,
                detail: { element, retries }
            }));
        }
    }

    /**
     * Generate placeholder image
     */
    generatePlaceholder(img) {
        const width = img.dataset.width || img.width || 300;
        const height = img.dataset.height || img.height || 200;

        // Create SVG placeholder
        const svg = `
            <svg width="${width}" height="${height}" xmlns="http://www.w3.org/2000/svg">
                <rect width="100%" height="100%" fill="#f3f4f6"/>
                <rect x="50%" y="50%" width="20" height="20" fill="#d1d5db" 
                      transform="translate(-10, -10)"/>
                <text x="50%" y="60%" text-anchor="middle" fill="#9ca3af" 
                      font-family="Arial, sans-serif" font-size="12">Loading...</text>
            </svg>
        `;

        return `data:image/svg+xml;base64,${btoa(svg)}`;
    }

    /**
     * Generate error placeholder
     */
    generateErrorPlaceholder(img) {
        const width = img.dataset.width || img.width || 300;
        const height = img.dataset.height || img.height || 200;

        const svg = `
            <svg width="${width}" height="${height}" xmlns="http://www.w3.org/2000/svg">
                <rect width="100%" height="100%" fill="#fef2f2"/>
                <rect x="50%" y="50%" width="20" height="20" fill="#fca5a5" 
                      transform="translate(-10, -10)"/>
                <text x="50%" y="60%" text-anchor="middle" fill="#ef4444" 
                      font-family="Arial, sans-serif" font-size="12">Error</text>
            </svg>
        `;

        return `data:image/svg+xml;base64,${btoa(svg)}`;
    }

    /**
     * Handle window resize for responsive images
     */
    handleResize() {
        const images = document.querySelectorAll('img[data-lazy-srcset]');
        images.forEach(img => {
            if (img.classList.contains(this.options.loadedClass)) {
                // Reload image with new srcset
                this.loadImage(img);
            }
        });
    }

    /**
     * Load all images immediately (fallback for unsupported browsers)
     */
    loadAllImages() {
        const elements = document.querySelectorAll('[data-lazy]');
        elements.forEach(element => {
            this.loadElement(element);
        });
    }

    /**
     * Manually trigger loading of specific elements
     */
    loadNow(selector) {
        const elements = document.querySelectorAll(selector);
        elements.forEach(element => {
            if (this.observer) {
                this.observer.unobserve(element);
            }
            this.loadElement(element);
        });
    }

    /**
     * Refresh and observe new elements
     */
    refresh() {
        this.observeElements();
    }

    /**
     * Destroy the lazy loader and clean up
     */
    destroy() {
        if (this.observer) {
            this.observer.disconnect();
        }

        this.loadingQueue.clear();
        this.retryCount.clear();

        // Remove event listeners would require storing references
        // For now, just disconnect the observer
    }
}

// Utility functions for common lazy loading scenarios

/**
 * Initialize lazy loading with default settings
 */
function initLazyLoading(options = {}) {
    return new LazyLoader(options);
}

/**
 * Lazy load images in a specific container
 */
function lazyLoadContainer(container, options = {}) {
    const elements = container.querySelectorAll('[data-lazy]');
    const loader = new LazyLoader(options);

    elements.forEach(element => {
        loader.prepareElement(element);
        if (loader.isSupported) {
            loader.observer.observe(element);
        } else {
            loader.loadElement(element);
        }
    });

    return loader;
}

/**
 * Progressive image enhancement
 */
function progressiveImageLoad(img, lowQualityUrl, highQualityUrl) {
    return new Promise((resolve) => {
        // Load low quality first
        img.src = lowQualityUrl;
        img.style.filter = 'blur(2px)';

        // Preload high quality
        const highQualityImg = new Image();
        highQualityImg.onload = () => {
            img.src = highQualityUrl;
            img.style.filter = 'none';
            img.style.transition = 'filter 300ms ease-in-out';
            resolve();
        };
        highQualityImg.src = highQualityUrl;
    });
}

/**
 * Batch image preloader
 */
function preloadImages(urls, onProgress = null) {
    return Promise.all(
        urls.map((url, index) => {
            return new Promise((resolve, reject) => {
                const img = new Image();
                img.onload = () => {
                    if (onProgress) {
                        onProgress(index + 1, urls.length, url);
                    }
                    resolve(img);
                };
                img.onerror = () => reject(new Error(`Failed to load ${url}`));
                img.src = url;
            });
        })
    );
}

// Export for use in other modules
export {
    LazyLoader,
    initLazyLoading,
    lazyLoadContainer,
    progressiveImageLoad,
    preloadImages
};

// Auto-initialize if not using modules
if (typeof module === 'undefined') {
    // Auto-initialize when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', () => {
            window.lazyLoader = initLazyLoading();
        });
    } else {
        window.lazyLoader = initLazyLoading();
    }
}