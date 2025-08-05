/**
 * Contact Form Handler
 * Handles form validation, submission, progress tracking, and analytics
 */

class ContactForm {
    constructor(formId, options = {}) {
        this.formId = formId;
        this.form = document.getElementById(formId);
        this.options = {
            formType: 'default',
            source: 'unknown',
            enableAnalytics: true,
            showProgress: true,
            showCharacterCounter: true,
            validateOnBlur: true,
            submitUrl: '/Contact/Submit',
            ...options
        };

        this.currentStep = 1;
        this.totalSteps = 3;
        this.isSubmitting = false;
        this.validationRules = {};

        this.init();
    }

    init() {
        if (!this.form) {
            console.error(`Contact form with ID '${this.formId}' not found`);
            return;
        }

        this.setupElements();
        this.setupValidation();
        this.setupEventListeners();
        this.setupProgressBar();
        this.setupCharacterCounters();
        this.trackFormView();

        console.log(`Contact form '${this.formId}' initialized`);
    }

    setupElements() {
        // Get form elements
        this.submitBtn = this.form.querySelector('.form-submit-btn');
        this.nextBtn = this.form.querySelector('.form-next-btn');
        this.prevBtn = this.form.querySelector('.form-prev-btn');
        this.progressBar = this.form.querySelector('.contact-form-progress .bg-blue-600');
        this.progressText = this.form.querySelector('.progress-text');
        this.currentStepEl = this.form.querySelector('.current-step');
        this.totalStepsEl = this.form.querySelector('.total-steps');
        this.formSteps = this.form.querySelectorAll('.form-step');
        this.formGroups = this.form.querySelectorAll('.form-group');

        // Update total steps based on visible steps
        this.totalSteps = this.formSteps.length;
        if (this.totalStepsEl) {
            this.totalStepsEl.textContent = this.totalSteps;
        }
    }

    setupValidation() {
        // Define validation rules
        this.validationRules = {
            Name: {
                required: true,
                minLength: 2,
                maxLength: 100,
                pattern: /^[a-zA-Z\s'-]+$/,
                message: 'Please enter a valid name (2-100 characters, letters only)'
            },
            Email: {
                required: true,
                type: 'email',
                maxLength: 200,
                message: 'Please enter a valid email address'
            },
            Phone: {
                required: this.form.querySelector('#Phone')?.hasAttribute('required') || false,
                pattern: /^[\+]?[1-9][\d]{0,15}$/,
                message: 'Please enter a valid phone number'
            },
            Company: {
                required: this.form.querySelector('#Company')?.hasAttribute('required') || false,
                maxLength: 100,
                message: 'Company name cannot exceed 100 characters'
            },
            JobTitle: {
                maxLength: 100,
                message: 'Job title cannot exceed 100 characters'
            },
            ProjectType: {
                required: true,
                message: 'Please select a project type'
            },
            Subject: {
                required: true,
                minLength: 5,
                maxLength: 200,
                message: 'Subject must be between 5-200 characters'
            },
            Message: {
                required: true,
                minLength: 10,
                maxLength: 2000,
                message: 'Message must be between 10-2000 characters'
            }
        };
    }

    setupEventListeners() {
        // Form submission
        this.form.addEventListener('submit', (e) => this.handleSubmit(e));

        // Navigation buttons
        if (this.nextBtn) {
            this.nextBtn.addEventListener('click', () => this.nextStep());
        }
        if (this.prevBtn) {
            this.prevBtn.addEventListener('click', () => this.prevStep());
        }

        // Field validation on blur
        if (this.options.validateOnBlur) {
            this.form.querySelectorAll('input, select, textarea').forEach(field => {
                field.addEventListener('blur', () => this.validateField(field));
                field.addEventListener('input', () => this.clearFieldError(field));
            });
        }

        // Project type change analytics
        const projectTypeField = this.form.querySelector('#ProjectType');
        if (projectTypeField) {
            projectTypeField.addEventListener('change', (e) => {
                this.trackEvent('form_field_change', {
                    field: 'project_type',
                    value: e.target.options[e.target.selectedIndex]?.text || '',
                    step: this.currentStep
                });
            });
        }

        // Focus tracking for analytics
        this.form.querySelectorAll('input, select, textarea').forEach(field => {
            field.addEventListener('focus', () => {
                this.trackEvent('form_field_focus', {
                    field: field.name || field.id,
                    step: this.currentStep
                });
            });
        });
    }

    setupProgressBar() {
        if (!this.options.showProgress || !this.progressBar) return;

        this.updateProgress();
    }

    setupCharacterCounters() {
        if (!this.options.showCharacterCounter) return;

        this.form.querySelectorAll('[data-counter="true"]').forEach(field => {
            const counter = field.parentElement.querySelector('.character-counter');
            if (!counter) return;

            const currentEl = counter.querySelector('.current');
            const maxEl = counter.querySelector('.max');
            const maxLength = parseInt(field.getAttribute('maxlength')) || 0;

            const updateCounter = () => {
                const current = field.value.length;
                currentEl.textContent = current;

                // Color coding
                const percentage = current / maxLength;
                if (percentage > 0.9) {
                    counter.classList.add('text-red-500');
                    counter.classList.remove('text-yellow-500', 'text-gray-500');
                } else if (percentage > 0.75) {
                    counter.classList.add('text-yellow-500');
                    counter.classList.remove('text-red-500', 'text-gray-500');
                } else {
                    counter.classList.add('text-gray-500');
                    counter.classList.remove('text-red-500', 'text-yellow-500');
                }
            };

            field.addEventListener('input', updateCounter);
            updateCounter(); // Initial count
        });
    }

    validateField(field) {
        const name = field.name || field.id;
        const rule = this.validationRules[name];
        if (!rule) return true;

        const value = field.value.trim();
        const errorEl = field.parentElement.querySelector('.field-error');

        // Clear previous error
        this.clearFieldError(field);

        // Required check
        if (rule.required && !value) {
            this.showFieldError(field, rule.message || `${name} is required`);
            return false;
        }

        // Skip other validations if field is empty and not required
        if (!value && !rule.required) return true;

        // Type validation
        if (rule.type === 'email' && !this.isValidEmail(value)) {
            this.showFieldError(field, rule.message || 'Please enter a valid email address');
            return false;
        }

        // Length validation
        if (rule.minLength && value.length < rule.minLength) {
            this.showFieldError(field, rule.message || `Minimum ${rule.minLength} characters required`);
            return false;
        }

        if (rule.maxLength && value.length > rule.maxLength) {
            this.showFieldError(field, rule.message || `Maximum ${rule.maxLength} characters allowed`);
            return false;
        }

        // Pattern validation
        if (rule.pattern && !rule.pattern.test(value)) {
            this.showFieldError(field, rule.message || 'Invalid format');
            return false;
        }

        return true;
    }

    validateStep(stepNumber) {
        const step = this.form.querySelector(`[data-step="${stepNumber}"]`);
        if (!step) return true;

        let isValid = true;
        const fields = step.querySelectorAll('input, select, textarea');

        fields.forEach(field => {
            if (!this.validateField(field)) {
                isValid = false;
            }
        });

        return isValid;
    }

    validateForm() {
        let isValid = true;
        const fields = this.form.querySelectorAll('input, select, textarea');

        fields.forEach(field => {
            if (!this.validateField(field)) {
                isValid = false;
            }
        });

        return isValid;
    }

    showFieldError(field, message) {
        const errorEl = field.parentElement.querySelector('.field-error');
        if (errorEl) {
            errorEl.textContent = message;
            errorEl.classList.remove('hidden');
        }

        field.classList.add('border-red-500', 'focus:border-red-500', 'focus:ring-red-500');
        field.classList.remove('border-gray-300', 'focus:border-blue-500', 'focus:ring-blue-500');
    }

    clearFieldError(field) {
        const errorEl = field.parentElement.querySelector('.field-error');
        if (errorEl) {
            errorEl.classList.add('hidden');
            errorEl.textContent = '';
        }

        field.classList.remove('border-red-500', 'focus:border-red-500', 'focus:ring-red-500');
        field.classList.add('border-gray-300', 'focus:border-blue-500', 'focus:ring-blue-500');
    }

    nextStep() {
        if (!this.validateStep(this.currentStep)) {
            this.trackEvent('form_validation_error', {
                step: this.currentStep,
                action: 'next_step'
            });
            return;
        }

        if (this.currentStep < this.totalSteps) {
            this.currentStep++;
            this.updateProgress();
            this.trackEvent('form_step_advance', {
                from_step: this.currentStep - 1,
                to_step: this.currentStep
            });
        }
    }

    prevStep() {
        if (this.currentStep > 1) {
            this.currentStep--;
            this.updateProgress();
            this.trackEvent('form_step_back', {
                from_step: this.currentStep + 1,
                to_step: this.currentStep
            });
        }
    }

    updateProgress() {
        if (!this.options.showProgress) return;

        // Update step indicator
        if (this.currentStepEl) {
            this.currentStepEl.textContent = this.currentStep;
        }

        // Update progress bar
        if (this.progressBar) {
            const percentage = (this.currentStep / this.totalSteps) * 100;
            this.progressBar.style.width = `${percentage}%`;
        }

        // Update progress text
        if (this.progressText) {
            const stepTexts = {
                1: 'Basic Information',
                2: 'Project Details',
                3: 'Your Message'
            };
            this.progressText.textContent = stepTexts[this.currentStep] || 'Complete';
        }

        // Show/hide form steps
        this.formSteps.forEach((step, index) => {
            if (index + 1 === this.currentStep) {
                step.classList.remove('hidden');
                step.style.display = 'block';
            } else {
                step.classList.add('hidden');
                step.style.display = 'none';
            }
        });

        // Show/hide navigation buttons
        if (this.prevBtn) {
            if (this.currentStep === 1) {
                this.prevBtn.classList.add('hidden');
            } else {
                this.prevBtn.classList.remove('hidden');
            }
        }

        if (this.nextBtn && this.submitBtn) {
            if (this.currentStep === this.totalSteps) {
                this.nextBtn.classList.add('hidden');
                this.submitBtn.classList.remove('hidden');
            } else {
                this.nextBtn.classList.remove('hidden');
                this.submitBtn.classList.add('hidden');
            }
        }
    }

    async handleSubmit(e) {
        e.preventDefault();

        if (this.isSubmitting) return;

        // Validate form
        if (!this.validateForm()) {
            this.trackEvent('form_validation_error', {
                step: 'submit',
                action: 'form_submit'
            });
            this.showFormError('Please fix the errors above and try again.');
            return;
        }

        this.isSubmitting = true;
        this.showLoadingState();

        try {
            const formData = new FormData(this.form);
            const response = await fetch(this.options.submitUrl, {
                method: 'POST',
                body: formData,
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            });

            const result = await response.json();

            if (result.success) {
                this.handleSubmitSuccess(result);
            } else {
                this.handleSubmitError(result);
            }
        } catch (error) {
            console.error('Form submission error:', error);
            this.handleSubmitError({
                message: 'Network error. Please check your connection and try again.'
            });
        } finally {
            this.isSubmitting = false;
            this.hideLoadingState();
        }
    }

    handleSubmitSuccess(result) {
        this.trackEvent('form_submit_success', {
            form_type: this.options.formType,
            source: this.options.source
        });

        // Show success message
        this.showSuccessMessage(result.message || 'Thank you! Your message has been sent successfully.');

        // Reset form after delay
        setTimeout(() => {
            this.resetForm();
        }, 5000);
    }

    handleSubmitError(result) {
        this.trackEvent('form_submit_error', {
            form_type: this.options.formType,
            source: this.options.source,
            error: result.message || 'Unknown error'
        });

        this.showFormError(result.message || 'Something went wrong. Please try again.');

        // Handle field-specific errors
        if (result.errors) {
            Object.keys(result.errors).forEach(fieldName => {
                const field = this.form.querySelector(`[name="${fieldName}"]`);
                if (field) {
                    this.showFieldError(field, result.errors[fieldName][0]);
                }
            });
        }
    }

    showLoadingState() {
        if (this.submitBtn) {
            this.submitBtn.disabled = true;
            this.submitBtn.querySelector('.submit-text')?.classList.add('hidden');
            this.submitBtn.querySelector('.loading-text')?.classList.remove('hidden');
        }
    }

    hideLoadingState() {
        if (this.submitBtn) {
            this.submitBtn.disabled = false;
            this.submitBtn.querySelector('.submit-text')?.classList.remove('hidden');
            this.submitBtn.querySelector('.loading-text')?.classList.add('hidden');
        }
    }

    showSuccessMessage(message) {
        const formContainer = this.form.parentElement;
        const successHtml = `
            <div class="contact-form-success text-center p-8 bg-green-50 border border-green-200 rounded-lg">
                <div class="mb-4">
                    <svg class="mx-auto h-16 w-16 text-green-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path>
                    </svg>
                </div>
                <h3 class="text-xl font-semibold text-green-900 mb-2">Message Sent Successfully!</h3>
                <p class="text-green-700 mb-4">${message}</p>
                <button type="button" onclick="resetContactForm('${this.formId}')" 
                        class="inline-flex items-center px-4 py-2 border border-transparent text-sm font-medium rounded-md text-green-700 bg-green-100 hover:bg-green-200 transition-colors">
                    Send Another Message
                </button>
            </div>
        `;

        formContainer.innerHTML = successHtml;
    }

    showFormError(message) {
        // Remove existing error messages
        const existingError = this.form.querySelector('.contact-form-error');
        if (existingError) {
            existingError.remove();
        }

        // Create new error message
        const errorHtml = `
            <div class="contact-form-error bg-red-50 border border-red-200 rounded-lg p-4 mb-6">
                <div class="flex items-start">
                    <svg class="w-5 h-5 text-red-600 mt-0.5 mr-3 flex-shrink-0" fill="currentColor" viewBox="0 0 20 20">
                        <path fill-rule="evenodd" d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7 4a1 1 0 11-2 0 1 1 0 012 0zm-1-9a1 1 0 00-1 1v4a1 1 0 102 0V6a1 1 0 00-1-1z" clip-rule="evenodd"></path>
                    </svg>
                    <div>
                        <h4 class="text-red-800 font-medium">There was a problem</h4>
                        <p class="text-red-700 text-sm mt-1">${message}</p>
                    </div>
                </div>
            </div>
        `;

        // Insert error message at the top of the form
        this.form.insertAdjacentHTML('afterbegin', errorHtml);

        // Scroll to error message
        this.form.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }

    resetForm() {
        this.form.reset();
        this.currentStep = 1;
        this.updateProgress();

        // Clear all error messages
        this.form.querySelectorAll('.field-error').forEach(error => {
            error.classList.add('hidden');
            error.textContent = '';
        });

        // Reset field styles
        this.form.querySelectorAll('input, select, textarea').forEach(field => {
            this.clearFieldError(field);
        });

        // Remove form-level error messages
        const formError = this.form.querySelector('.contact-form-error');
        if (formError) {
            formError.remove();
        }

        // Reset character counters
        this.form.querySelectorAll('[data-counter="true"]').forEach(field => {
            const counter = field.parentElement.querySelector('.character-counter .current');
            if (counter) {
                counter.textContent = '0';
            }
        });

        this.trackEvent('form_reset', {
            form_type: this.options.formType,
            source: this.options.source
        });
    }

    trackFormView() {
        this.trackEvent('form_view', {
            form_type: this.options.formType,
            source: this.options.source
        });
    }

    trackEvent(eventName, data = {}) {
        if (!this.options.enableAnalytics) return;

        // Google Analytics 4
        if (typeof gtag !== 'undefined') {
            gtag('event', eventName, {
                event_category: 'contact_form',
                form_id: this.formId,
                form_type: this.options.formType,
                form_source: this.options.source,
                ...data
            });
        }

        // Custom analytics
        if (typeof window.analytics !== 'undefined' && window.analytics.track) {
            window.analytics.track(eventName, {
                formId: this.formId,
                formType: this.options.formType,
                source: this.options.source,
                ...data
            });
        }

        // Console logging in development
        if (window.location.hostname === 'localhost' || window.location.hostname === '127.0.0.1') {
            console.log('Contact Form Analytics:', eventName, data);
        }
    }

    isValidEmail(email) {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return emailRegex.test(email);
    }

    // Public methods for external access
    goToStep(stepNumber) {
        if (stepNumber >= 1 && stepNumber <= this.totalSteps) {
            this.currentStep = stepNumber;
            this.updateProgress();
        }
    }

    setFieldValue(fieldName, value) {
        const field = this.form.querySelector(`[name="${fieldName}"]`);
        if (field) {
            field.value = value;
            if (field.type === 'checkbox') {
                field.checked = !!value;
            }
        }
    }

    getFieldValue(fieldName) {
        const field = this.form.querySelector(`[name="${fieldName}"]`);
        if (field) {
            return field.type === 'checkbox' ? field.checked : field.value;
        }
        return null;
    }
}

// Global functions for external access
window.contactForms = {};

function initializeContactForm(formId, options = {}) {
    window.contactForms[formId] = new ContactForm(formId, options);
    return window.contactForms[formId];
}

function resetContactForm(formId) {
    if (window.contactForms[formId]) {
        window.contactForms[formId].resetForm();
    }
}

function getContactForm(formId) {
    return window.contactForms[formId] || null;
}

// Auto-initialize forms with data attributes
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('[data-contact-form]').forEach(form => {
        const formId = form.id;
        const options = {
            formType: form.dataset.formType || 'default',
            source: form.dataset.source || 'unknown',
            enableAnalytics: form.dataset.analytics !== 'false',
            showProgress: form.dataset.progress !== 'false',
            showCharacterCounter: form.dataset.characterCounter !== 'false'
        };

        if (formId && !window.contactForms[formId]) {
            initializeContactForm(formId, options);
        }
    });
});

// Utility functions for form enhancement
const ContactFormUtils = {
    // Pre-fill form based on URL parameters
    prefillFromUrl: function (formId) {
        const form = getContactForm(formId);
        if (!form) return;

        const urlParams = new URLSearchParams(window.location.search);
        const fieldMappings = {
            'subject': 'Subject',
            'type': 'ProjectType',
            'budget': 'BudgetRange',
            'timeline': 'Timeline',
            'name': 'Name',
            'email': 'Email',
            'phone': 'Phone',
            'company': 'Company'
        };

        Object.entries(fieldMappings).forEach(([urlParam, fieldName]) => {
            const value = urlParams.get(urlParam);
            if (value) {
                form.setFieldValue(fieldName, decodeURIComponent(value));
            }
        });
    },

    // Pre-fill form based on user data (if available)
    prefillFromUserData: function (formId, userData) {
        const form = getContactForm(formId);
        if (!form || !userData) return;

        const fieldMappings = {
            'name': 'Name',
            'email': 'Email',
            'phone': 'Phone',
            'company': 'Company',
            'jobTitle': 'JobTitle'
        };

        Object.entries(fieldMappings).forEach(([userField, fieldName]) => {
            if (userData[userField]) {
                form.setFieldValue(fieldName, userData[userField]);
            }
        });
    },

    // Track form abandonment
    trackAbandonment: function (formId) {
        const form = getContactForm(formId);
        if (!form) return;

        let hasInteracted = false;
        let abandonmentTimer;

        // Track initial interaction
        form.form.addEventListener('input', function () {
            if (!hasInteracted) {
                hasInteracted = true;
                form.trackEvent('form_start', {});
            }

            // Reset abandonment timer
            clearTimeout(abandonmentTimer);
            abandonmentTimer = setTimeout(() => {
                if (!form.isSubmitting) {
                    form.trackEvent('form_abandonment', {
                        step: form.currentStep,
                        time_spent: Date.now() - startTime
                    });
                }
            }, 30000); // 30 seconds of inactivity
        });

        const startTime = Date.now();

        // Track page unload
        window.addEventListener('beforeunload', function () {
            if (hasInteracted && !form.isSubmitting) {
                form.trackEvent('form_abandonment', {
                    step: form.currentStep,
                    time_spent: Date.now() - startTime,
                    reason: 'page_unload'
                });
            }
        });
    },

    // Add real-time validation feedback
    addRealTimeValidation: function (formId) {
        const form = getContactForm(formId);
        if (!form) return;

        form.form.querySelectorAll('input, textarea, select').forEach(field => {
            field.addEventListener('input', function () {
                // Debounce validation
                clearTimeout(field.validationTimeout);
                field.validationTimeout = setTimeout(() => {
                    form.validateField(field);
                }, 500);
            });
        });
    }
};

// Export for module usage
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { ContactForm, ContactFormUtils };
}