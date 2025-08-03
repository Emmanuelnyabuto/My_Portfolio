/**
 * Contact Form Module
 * Advanced form handling with validation, submission, and user experience enhancements
 * Supports real-time validation, progress tracking, and conversion optimization
 */

'use strict';

class ContactForm {
    constructor(options = {}) {
        // Default configuration
        this.config = {
            formSelector: '#contact-form',
            submitButtonSelector: '#submit-btn',

            // Validation settings
            validation: {
                realTime: true,
                showErrors: true,
                debounceDelay: 300
            },

            // UI enhancement settings
            progressBar: true,
            characterCounter: true,
            smartAutofill: true,

            // Security settings
            honeyPot: true,
            rateLimiting: true,

            // Analytics settings
            trackEvents: true,
            trackFieldInteractions: true,

            // Messages
            messages: {
                required: 'This field is required',
                email: 'Please enter a valid email address',
                phone: 'Please enter a valid phone number',
                minLength: 'Please enter at least {min} characters',
                maxLength: 'Please keep it under {max} characters',
                submitting: 'Sending your message...',
                success: 'Message sent successfully!',
                error: 'There was an error sending your message. Please try again.',
                rateLimited: 'Please wait before sending another message'
            },

            ...options
        };

        // Form state
        this.state = {
            isValid: false,
            isSubmitting: false,
            hasBeenSubmitted: false,
            completionPercentage: 0,
            fieldErrors: {},
            startTime: null,
            interactions: {}
        };

        // Form elements cache
        this.elements = {};
        this.validators = {};

        this.init();
    }

    /**
     * Initialize the contact form
     */
    init() {
        this.cacheElements();

        if (!this.elements.form) {
            console.warn('Contact form not found');
            return;
        }

        this.setupValidation();
        this.bindEvents();
        this.enhanceUI();
        this.initializeTracking();

        console.log('Contact Form initialized');
    }

    /**
     * Cache form elements for performance
     */
    cacheElements() {
        this.elements.form = document.querySelector(this.config.formSelector);
        if (!this.elements.form) return;

        this.elements.submitButton = this.elements.form.querySelector(this.config.submitButtonSelector);
        this.elements.fields = this.elements.form.querySelectorAll('input, select, textarea');
        this.elements.requiredFields = this.elements.form.querySelectorAll('[required]');

        // Cache specific field types
        this.elements.emailFields = this.elements.form.querySelectorAll('input[type="email"]');
        this.elements.phoneFields = this.elements.form.querySelectorAll('input[type="tel"]');
        this.elements.textareas = this.elements.form.querySelectorAll('textarea');

        // UI enhancement elements
        this.elements.progressBar = this.elements.form.querySelector('.form-progress');
        this.elements.characterCounters = this.elements.form.querySelectorAll('.character-counter');
    }

    /**
     * Setup form validation rules
     */
    setupValidation() {
        // Email validation
        this.validators.email = (value) => {
            const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return emailRegex.test(value);
        };

        // Phone validation (flexible international format)
        this.validators.phone = (value) => {
            const phoneRegex = /^[\+]?[\d\s\-\(\)]{10,}$/;
            return phoneRegex.test(value.replace(/\s/g, ''));
        };

        // Name validation (letters, spaces, hyphens, apostrophes)
        this.validators.name = (value) => {
            const nameRegex = /^[a-zA-Z\s\-\'\.]+$/;
            return nameRegex.test(value) && value.trim().length >= 2;
        };

        // URL validation
        this.validators.url = (value) => {
            try {
                new URL(value);
                return true;
            } catch {
                return false;
            }
        };
    }

    /**
     * Bind all event listeners
     */
    bindEvents() {
        // Form submission
        this.elements.form.addEventListener('submit', this.handleSubmit.bind(this));

        // Real-time validation
        if (this.config.validation.realTime) {
            this.elements.fields.forEach(field => {
                // Debounced validation on input
                field.addEventListener('input',
                    this.debounce(this.validateField.bind(this, field), this.config.validation.debounceDelay)
                );

                // Immediate validation on blur
                field.addEventListener('blur', () => this.validateField(field));

                // Track field interactions
                field.addEventListener('focus', () => this.trackFieldInteraction(field, 'focus'));
                field.addEventListener('change', () => this.trackFieldInteraction(field, 'change'));
            });
        }

        // Character counters for textareas
        this.elements.textareas.forEach(textarea => {
            textarea.addEventListener('input', () => this.updateCharacterCounter(textarea));
        });

        // Smart form enhancements
        this.setupSmartAutofill();
        this.setupKeyboardShortcuts();

        // Prevent accidental form abandonment
        window.addEventListener('beforeunload', this.handleBeforeUnload.bind(this));
    }

    /**
     * Enhance form UI with progress indicators and helpers
     */
    enhanceUI() {
        if (this.config.progressBar) {
            this.createProgressBar();
        }

        if (this.config.characterCounter) {
            this.createCharacterCounters();
        }

        this.setupFieldGroups();
        this.setupConditionalFields();
    }

    /**
     * Create progress bar for form completion
     */
    createProgressBar() {
        if (this.elements.progressBar) return;

        const progressContainer = document.createElement('div');
        progressContainer.className = 'form-progress-container mb-6';
        progressContainer.innerHTML = `
            <div class="flex justify-between items-center mb-2">
                <span class="text-sm font-medium text-gray-700">Form Progress</span>
                <span class="text-sm text-gray-500"><span id="progress-percentage">0</span>% Complete</span>
            </div>
            <div class="w-full bg-gray-200 rounded-full h-2">
                <div class="form-progress bg-blue-600 h-2 rounded-full transition-all duration-300" style="width: 0%"></div>
            </div>
        `;

        this.elements.form.insertBefore(progressContainer, this.elements.form.firstChild);
        this.elements.progressBar = progressContainer.querySelector('.form-progress');
        this.elements.progressPercentage = progressContainer.querySelector('#progress-percentage');
    }

    /**
     * Create character counters for text fields
     */
    createCharacterCounters() {
        this.elements.textareas.forEach(textarea => {
            const maxLength = textarea.getAttribute('maxlength');
            if (!maxLength) return;

            const counter = document.createElement('div');
            counter.className = 'character-counter text-sm text-gray-500 mt-1 text-right';
            counter.innerHTML = `<span class="current">0</span>/<span class="max">${maxLength}</span>`;

            textarea.parentNode.appendChild(counter);
            this.updateCharacterCounter(textarea);
        });
    }

    /**
     * Setup smart autofill suggestions
     */
    setupSmartAutofill() {
        if (!this.config.smartAutofill) return;

        // Auto-format phone numbers
        this.elements.phoneFields.forEach(field => {
            field.addEventListener('input', (e) => {
                e.target.value = this.formatPhoneNumber(e.target.value);
            });
        });

        // Auto-capitalize names
        const nameFields = this.elements.form.querySelectorAll('input[name*="name"], input[name*="Name"]');
        nameFields.forEach(field => {
            field.addEventListener('blur', (e) => {
                e.target.value = this.capitalizeWords(e.target.value);
            });
        });
    }

    /**
     * Setup keyboard shortcuts
     */
    setupKeyboardShortcuts() {
        document.addEventListener('keydown', (e) => {
            // Ctrl/Cmd + Enter to submit form
            if ((e.ctrlKey || e.metaKey) && e.key === 'Enter' && this.isFormInView()) {
                e.preventDefault();
                if (this.state.isValid && !this.state.isSubmitting) {
                    this.elements.form.dispatchEvent(new Event('submit'));
                }
            }
        });
    }

    /**
     * Initialize form tracking
     */
    initializeTracking() {
        this.state.startTime = Date.now();

        // Track form view
        this.trackEvent('form_view');

        // Track scroll to form
        this.setupScrollTracking();
    }

    /**
     * Setup scroll tracking for form visibility
     */
    setupScrollTracking() {
        if (!('IntersectionObserver' in window)) return;

        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting && !this.state.interactions.formViewed) {
                    this.trackEvent('form_visible');
                    this.state.interactions.formViewed = true;
                }
            });
        }, { threshold: 0.5 });

        observer.observe(this.elements.form);
    }

    /**
     * Handle form submission
     */
    async handleSubmit(e) {
        e.preventDefault();

        if (this.state.isSubmitting) return;

        // Final validation
        if (!this.validateForm()) {
            this.trackEvent('form_validation_failed');
            this.showValidationSummary();
            return;
        }

        // Check rate limiting
        if (!this.checkRateLimit()) {
            this.showError(this.config.messages.rateLimited);
            return;
        }

        this.startSubmission();

        try {
            const formData = this.collectFormData();
            const response = await this.submitForm(formData);

            if (response.ok) {
                this.handleSubmissionSuccess(response);
            } else {
                throw new Error('Submission failed');
            }
        } catch (error) {
            this.handleSubmissionError(error);
        }
    }

    /**
     * Start form submission process
     */
    startSubmission() {
        this.state.isSubmitting = true;
        this.state.hasBeenSubmitted = true;

        // Update UI
        this.updateSubmitButton(true);
        this.showSubmissionProgress();

        // Track submission attempt
        this.trackEvent('form_submit_attempt', {
            completion_time: Date.now() - this.state.startTime,
            completion_percentage: this.state.completionPercentage
        });
    }

    /**
     * Collect and prepare form data
     */
    collectFormData() {
        const formData = new FormData(this.elements.form);

        // Add metadata
        formData.append('form_start_time', this.state.startTime);
        formData.append('form_completion_time', Date.now() - this.state.startTime);
        formData.append('user_agent', navigator.userAgent);
        formData.append('page_url', window.location.href);
        formData.append('referrer', document.referrer);

        // Add UTM parameters if available
        const urlParams = new URLSearchParams(window.location.search);
        ['utm_source', 'utm_medium', 'utm_campaign', 'utm_term', 'utm_content'].forEach(param => {
            if (urlParams.has(param)) {
                formData.append(param, urlParams.get(param));
            }
        });

        return formData;
    }

    /**
     * Submit form data to server
     */
    async submitForm(formData) {
        const response = await fetch(this.elements.form.action || window.location.pathname, {
            method: 'POST',
            body: formData,
            headers: {
                'X-Requested-With': 'XMLHttpRequest'
            }
        });

        return response;
    }

    /**
     * Handle successful form submission
     */
    handleSubmissionSuccess(response) {
        this.state.isSubmitting = false;

        // Show success message
        this.showSuccess(this.config.messages.success);

        // Track successful submission
        this.trackEvent('form_submit_success');

        // Redirect or show success state
        setTimeout(() => {
            if (response.redirected) {
                window.location.href = response.url;
            } else {
                this.showSuccessState();
            }
        }, 2000);
    }

    /**
     * Handle form submission error
     */
    handleSubmissionError(error) {
        this.state.isSubmitting = false;

        console.error('Form submission error:', error);

        // Update UI
        this.updateSubmitButton(false);
        this.hideSubmissionProgress();
        this.showError(this.config.messages.error);

        // Track error
        this.trackEvent('form_submit_error', {
            error_message: error.message
        });
    }

    /**
     * Validate entire form
     */
    validateForm() {
        let isValid = true;
        this.state.fieldErrors = {};

        this.elements.fields.forEach(field => {
            if (!this.validateField(field)) {
                isValid = false;
            }
        });

        this.state.isValid = isValid;
        this.updateFormProgress();

        return isValid;
    }

    /**
     * Validate individual field
     */
    validateField(field) {
        const value = field.value.trim();
        const fieldName = field.name || field.id;
        let isValid = true;
        let errorMessage = '';

        // Required field validation
        if (field.hasAttribute('required') && !value) {
            isValid = false;
            errorMessage = this.config.messages.required;
        }
        // Type-specific validation
        else if (value) {
            if (field.type === 'email' && !this.validators.email(value)) {
                isValid = false;
                errorMessage = this.config.messages.email;
            } else if (field.type === 'tel' && !this.validators.phone(value)) {
                isValid = false;
                errorMessage = this.config.messages.phone;
            } else if (field.hasAttribute('minlength')) {
                const minLength = parseInt(field.getAttribute('minlength'));
                if (value.length < minLength) {
                    isValid = false;
                    errorMessage = this.config.messages.minLength.replace('{min}', minLength);
                }
            }
        }

        // Update field state
        if (isValid) {
            delete this.state.fieldErrors[fieldName];
            this.clearFieldError(field);
        } else {
            this.state.fieldErrors[fieldName] = errorMessage;
            if (this.config.validation.showErrors) {
                this.showFieldError(field, errorMessage);
            }
        }

        this.updateFormProgress();
        return isValid;
    }

    /**
     * Show field validation error
     */
    showFieldError(field, message) {
        // Remove existing error
        this.clearFieldError(field);

        // Add error styling
        field.classList.add('border-red-300', 'focus:border-red-500', 'focus:ring-red-500');
        field.classList.remove('border-gray-300');

        // Create error message element
        const errorElement = document.createElement('div');
        errorElement.className = 'field-error text-red-600 text-sm mt-1';
        errorElement.textContent = message;
        errorElement.setAttribute('role', 'alert');

        // Insert error message
        field.parentNode.appendChild(errorElement);

        // Announce to screen readers
        field.setAttribute('aria-describedby', errorElement.id = `error-${field.name || field.id}`);
        field.setAttribute('aria-invalid', 'true');
    }

    /**
     * Clear field validation error
     */
    clearFieldError(field) {
        // Remove error styling
        field.classList.remove('border-red-300', 'focus:border-red-500', 'focus:ring-red-500');
        field.classList.add('border-gray-300');

        // Remove error message
        const errorElement = field.parentNode.querySelector('.field-error');
        if (errorElement) {
            errorElement.remove();
        }

        // Clear ARIA attributes
        field.removeAttribute('aria-describedby');
        field.removeAttribute('aria-invalid');
    }

    /**
     * Update form completion progress
     */
    updateFormProgress() {
        const totalFields = this.elements.requiredFields.length;
        const completedFields = Array.from(this.elements.requiredFields).filter(field => {
            return field.value.trim() !== '' && !this.state.fieldErrors[field.name || field.id];
        }).length;

        this.state.completionPercentage = Math.round((completedFields / totalFields) * 100);

        if (this.elements.progressBar) {
            this.elements.progressBar.style.width = `${this.state.completionPercentage}%`;
        }

        if (this.elements.progressPercentage) {
            this.elements.progressPercentage.textContent = this.state.completionPercentage;
        }
    }

    /**
     * Update character counter for textarea
     */
    updateCharacterCounter(textarea) {
        const counter = textarea.parentNode.querySelector('.character-counter');
        if (!counter) return;

        const current = textarea.value.length;
        const max = parseInt(textarea.getAttribute('maxlength'));
        const currentSpan = counter.querySelector('.current');

        if (currentSpan) {
            currentSpan.textContent = current;

            // Color coding based on usage
            if (current > max * 0.9) {
                currentSpan.className = 'current text-red-500';
            } else if (current > max * 0.75) {
                currentSpan.className = 'current text-orange-500';
            } else {
                currentSpan.className = 'current text-gray-500';
            }
        }
    }

    /**
     * Update submit button state
     */
    updateSubmitButton(isSubmitting) {
        if (!this.elements.submitButton) return;

        const submitText = this.elements.submitButton.querySelector('.submit-text');
        const loadingText = this.elements.submitButton.querySelector('.loading-text');

        if (isSubmitting) {
            this.elements.submitButton.disabled = true;
            submitText?.classList.add('hidden');
            loadingText?.classList.remove('hidden');
            this.elements.submitButton.textContent = this.config.messages.submitting;
        } else {
            this.elements.submitButton.disabled = false;
            submitText?.classList.remove('hidden');
            loadingText?.classList.add('hidden');
        }
    }

    /**
     * Show submission progress
     */
    showSubmissionProgress() {
        // Could add a progress modal or inline indicator
        document.body.style.cursor = 'wait';
    }

    /**
     * Hide submission progress
     */
    hideSubmissionProgress() {
        document.body.style.cursor = '';
    }

    /**
     * Show success message
     */
    showSuccess(message) {
        this.showNotification(message, 'success');
    }

    /**
     * Show error message
     */
    showError(message) {
        this.showNotification(message, 'error');
    }

    /**
     * Show notification
     */
    showNotification(message, type = 'info') {
        // Create notification element
        const notification = document.createElement('div');
        notification.className = `notification fixed top-4 right-4 p-4 rounded-lg shadow-lg z-50 ${type === 'success' ? 'bg-green-500 text-white' :
                type === 'error' ? 'bg-red-500 text-white' :
                    'bg-blue-500 text-white'
            }`;
        notification.textContent = message;
        notification.setAttribute('role', 'alert');

        document.body.appendChild(notification);

        // Auto-remove after 5 seconds
        setTimeout(() => {
            notification.remove();
        }, 5000);
    }

    /**
     * Check rate limiting
     */
    checkRateLimit() {
        const lastSubmission = localStorage.getItem('lastFormSubmission');
        if (lastSubmission) {
            const timeSinceLastSubmission = Date.now() - parseInt(lastSubmission);
            if (timeSinceLastSubmission < 60000) { // 1 minute cooldown
                return false;
            }
        }

        localStorage.setItem('lastFormSubmission', Date.now().toString());
        return true;
    }

    /**
     * Track field interactions
     */
    trackFieldInteraction(field, action) {
        if (!this.config.trackFieldInteractions) return;

        const fieldName = field.name || field.id;
        if (!this.state.interactions[fieldName]) {
            this.state.interactions[fieldName] = [];
        }

        this.state.interactions[fieldName].push({
            action,
            timestamp: Date.now(),
            value_length: field.value.length
        });
    }

    /**
     * Track analytics events
     */
    trackEvent(action, data = {}) {
        if (!this.config.trackEvents) return;

        if (typeof gtag !== 'undefined') {
            gtag('event', action, {
                event_category: 'contact_form',
                ...data
            });
        }
    }

    /**
     * Utility functions
     */

    formatPhoneNumber(value) {
        const cleaned = value.replace(/\D/g, '');
        if (cleaned.length >= 10) {
            return cleaned.replace(/(\d{3})(\d{3})(\d{4})/, '($1) $2-$3');
        }
        return value;
    }

    capitalizeWords(str) {
        return str.replace(/\b\w/g, char => char.toUpperCase());
    }

    isFormInView() {
        if (!this.elements.form) return false;
        const rect = this.elements.form.getBoundingClientRect();
        return rect.top >= 0 && rect.bottom <= window.innerHeight;
    }

    debounce(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }

    handleBeforeUnload(e) {
        if (this.state.completionPercentage > 25 && !this.state.hasBeenSubmitted) {
            e.preventDefault();
            e.returnValue = 'You have unsaved changes. Are you sure you want to leave?';
            return e.returnValue;
        }
    }

    /**
     * Additional setup methods
     */
    setupFieldGroups() {
        // Group related fields for better UX
        const fieldGroups = this.elements.form.querySelectorAll('.form-group');
        fieldGroups.forEach(group => {
            const fields = group.querySelectorAll('input, select, textarea');
            fields.forEach(field => {
                field.addEventListener('focus', () => {
                    group.classList.add('active');
                });
                field.addEventListener('blur', () => {
                    if (!Array.from(fields).some(f => f === document.activeElement)) {
                        group.classList.remove('active');
                    }
                });
            });
        });
    }

    setupConditionalFields() {
        // Show/hide fields based on other field values
        const conditionalFields = this.elements.form.querySelectorAll('[data-show-if]');
        conditionalFields.forEach(field => {
            const condition = field.getAttribute('data-show-if');
            const [targetField, expectedValue] = condition.split('=');

            const targetElement = this.elements.form.querySelector(`[name="${targetField}"]`);
            if (targetElement) {
                const checkCondition = () => {
                    if (targetElement.value === expectedValue) {
                        field.style.display = 'block';
                        field.setAttribute('required', '');
                    } else {
                        field.style.display = 'none';
                        field.removeAttribute('required');
                        field.value = '';
                    }
                };

                targetElement.addEventListener('change', checkCondition);
                checkCondition(); // Initial check
            }
        });
    }

    showSuccessState() {
        // Replace form with success message
        this.elements.form.innerHTML = `
            <div class="text-center py-12">
                <div class="w-16 h-16 bg-green-100 rounded-full flex items-center justify-center mx-auto mb-4">
                    <svg class="w-8 h-8 text-green-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7"></path>
                    </svg>
                </div>
                <h3 class="text-xl font-bold text-gray-900 mb-2">Message Sent Successfully!</h3>
                <p class="text-gray-600 mb-6">Thank you for your inquiry. I'll get back to you within 24 hours.</p>
                <a href="/" class="btn-primary">Return to Home</a>
            </div>
        `;
    }

    showValidationSummary() {
        const errors = Object.values(this.state.fieldErrors);
        if (errors.length === 0) return;

        this.showError(`Please fix ${errors.length} error${errors.length > 1 ? 's' : ''} before submitting.`);
    }

    // Public API methods
    getState() {
        return { ...this.state };
    }

    reset() {
        this.elements.form.reset();
        this.state.fieldErrors = {};
        this.state.completionPercentage = 0;
        this.updateFormProgress();
        this.elements.fields.forEach(field => this.clearFieldError(field));
    }

    destroy() {
        // Clean up event listeners and state
        this.elements = {};
        this.state = {};
        console.log('Contact Form destroyed');
    }
}

// Export for use in other modules
window.ContactForm = ContactForm;

// Auto-initialize if contact form is present
document.addEventListener('DOMContentLoaded', () => {
    if (document.querySelector('#contact-form')) {
        window.contactForm = new ContactForm();
    }
});