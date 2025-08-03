using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Filters
{
    /// <summary>
    /// Enhanced model validation filter with detailed error handling and logging
    /// </summary>
    public class ModelValidationFilter : IActionFilter
    {
        private readonly ILogger<ModelValidationFilter> _logger;

        public ModelValidationFilter(ILogger<ModelValidationFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var request = context.HttpContext.Request;
                var clientIp = GetClientIpAddress(context.HttpContext);

                // Log validation failures for monitoring
                _logger.LogWarning("Model validation failed for {Method} {Path} from IP {ClientIP}. Errors: {Errors}",
                    request.Method, request.Path, clientIp, GetValidationErrorSummary(context.ModelState));

                // Handle validation based on request type
                if (IsAjaxRequest(request))
                {
                    HandleAjaxValidationFailure(context);
                }
                else if (IsApiRequest(request))
                {
                    HandleApiValidationFailure(context);
                }
                else
                {
                    HandlePageValidationFailure(context);
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // No action needed after execution
        }

        /// <summary>
        /// Handles validation failures for AJAX requests
        /// </summary>
        private void HandleAjaxValidationFailure(ActionExecutingContext context)
        {
            var errors = GetFormattedValidationErrors(context.ModelState);

            context.Result = new JsonResult(new
            {
                success = false,
                error = "VALIDATION_FAILED",
                message = "Please correct the highlighted errors and try again.",
                errors = errors,
                fieldErrors = GetFieldErrors(context.ModelState)
            })
            {
                StatusCode = 400
            };
        }

        /// <summary>
        /// Handles validation failures for API requests
        /// </summary>
        private void HandleApiValidationFailure(ActionExecutingContext context)
        {
            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "One or more validation errors occurred.",
                Status = 400,
                Detail = "Please refer to the errors property for additional details.",
                Instance = context.HttpContext.Request.Path
            };

            // Add additional context
            problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

            context.Result = new BadRequestObjectResult(problemDetails);
        }

        /// <summary>
        /// Handles validation failures for regular page requests
        /// </summary>
        private void HandlePageValidationFailure(ActionExecutingContext context)
        {
            // For page requests, we typically want to return to the form with errors
            // The ModelState will be automatically available in the view

            // Add a general error message to TempData for display
            var tempData = context.Controller is Controller controller ? controller.TempData : null;
            if (tempData != null)
            {
                tempData["ValidationErrors"] = "Please correct the errors below and try again.";
                tempData["ValidationErrorCount"] = context.ModelState.ErrorCount;
            }

            // Let the action continue to render the form with validation errors
            // Don't set context.Result here to allow the normal flow
        }

        /// <summary>
        /// Gets formatted validation errors for display
        /// </summary>
        private List<string> GetFormattedValidationErrors(ModelStateDictionary modelState)
        {
            var errors = new List<string>();

            foreach (var kvp in modelState)
            {
                foreach (var error in kvp.Value.Errors)
                {
                    var fieldName = kvp.Key;
                    var errorMessage = error.ErrorMessage;

                    // Format field name for display (convert from property name to friendly name)
                    var displayFieldName = FormatFieldName(fieldName);

                    if (string.IsNullOrEmpty(errorMessage))
                    {
                        errors.Add($"The {displayFieldName} field is invalid.");
                    }
                    else
                    {
                        // If error message doesn't contain field name, prepend it
                        if (!errorMessage.Contains(displayFieldName, StringComparison.OrdinalIgnoreCase))
                        {
                            errors.Add($"{displayFieldName}: {errorMessage}");
                        }
                        else
                        {
                            errors.Add(errorMessage);
                        }
                    }
                }
            }

            return errors;
        }

        /// <summary>
        /// Gets field-specific errors for client-side validation
        /// </summary>
        private Dictionary<string, List<string>> GetFieldErrors(ModelStateDictionary modelState)
        {
            var fieldErrors = new Dictionary<string, List<string>>();

            foreach (var kvp in modelState)
            {
                if (kvp.Value.Errors.Any())
                {
                    var fieldName = kvp.Key;
                    var errors = kvp.Value.Errors
                        .Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Invalid value" : e.ErrorMessage)
                        .ToList();

                    fieldErrors[fieldName] = errors;
                }
            }

            return fieldErrors;
        }

        /// <summary>
        /// Gets a summary of validation errors for logging
        /// </summary>
        private string GetValidationErrorSummary(ModelStateDictionary modelState)
        {
            var errors = new List<string>();

            foreach (var kvp in modelState)
            {
                if (kvp.Value.Errors.Any())
                {
                    var fieldName = kvp.Key;
                    var errorCount = kvp.Value.Errors.Count;
                    errors.Add($"{fieldName}({errorCount})");
                }
            }

            return string.Join(", ", errors);
        }

        /// <summary>
        /// Formats field names for user-friendly display
        /// </summary>
        private string FormatFieldName(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName))
                return "Field";

            // Handle nested properties (e.g., "Address.Street" -> "Street")
            var parts = fieldName.Split('.');
            var actualFieldName = parts.Last();

            // Convert PascalCase to space-separated words
            var result = System.Text.RegularExpressions.Regex.Replace(actualFieldName, "([a-z])([A-Z])", "$1 $2");

            // Capitalize first letter
            return char.ToUpperInvariant(result[0]) + result.Substring(1);
        }

        /// <summary>
        /// Checks if the request is an AJAX request
        /// </summary>
        private static bool IsAjaxRequest(HttpRequest request)
        {
            return request.Headers.ContainsKey("X-Requested-With") &&
                   request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                   request.Headers.Accept.Any(h => h?.Contains("application/json") == true);
        }

        /// <summary>
        /// Checks if the request is an API request
        /// </summary>
        private static bool IsApiRequest(HttpRequest request)
        {
            return request.Path.StartsWithSegments("/api") ||
                   request.Headers.Accept.Any(h => h?.Contains("application/json") == true) ||
                   request.ContentType?.Contains("application/json") == true;
        }

        /// <summary>
        /// Gets the client IP address from the request
        /// </summary>
        private static string GetClientIpAddress(HttpContext context)
        {
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',')[0].Trim();
            }

            var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(realIp))
            {
                return realIp;
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }

    /// <summary>
    /// Attribute to apply model validation filter to controllers or actions
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ValidateModelAttribute : ServiceFilterAttribute
    {
        public ValidateModelAttribute() : base(typeof(ModelValidationFilter))
        {
        }
    }

    /// <summary>
    /// Enhanced model validation filter with custom validation logic
    /// </summary>
    public class CustomModelValidationFilter : IActionFilter
    {
        private readonly ILogger<CustomModelValidationFilter> _logger;
        private readonly IServiceProvider _serviceProvider;

        public CustomModelValidationFilter(ILogger<CustomModelValidationFilter> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // First check standard model validation
            if (!context.ModelState.IsValid)
            {
                HandleStandardValidationFailure(context);
                return;
            }

            // Perform custom business rule validation
            PerformCustomValidation(context);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // No action needed
        }

        /// <summary>
        /// Performs custom business rule validation
        /// </summary>
        private void PerformCustomValidation(ActionExecutingContext context)
        {
            foreach (var parameter in context.ActionArguments)
            {
                if (parameter.Value != null)
                {
                    var validationResults = new List<ValidationResult>();
                    var validationContext = new ValidationContext(parameter.Value, _serviceProvider, null);

                    // Perform validation using validation attributes
                    if (!Validator.TryValidateObject(parameter.Value, validationContext, validationResults, true))
                    {
                        foreach (var validationResult in validationResults)
                        {
                            foreach (var memberName in validationResult.MemberNames)
                            {
                                context.ModelState.AddModelError(memberName, validationResult.ErrorMessage ?? "Validation failed");
                            }
                        }
                    }

                    // Perform custom validation if object implements IValidatableObject
                    if (parameter.Value is IValidatableObject validatableObject)
                    {
                        var customValidationResults = validatableObject.Validate(validationContext);
                        foreach (var result in customValidationResults)
                        {
                            foreach (var memberName in result.MemberNames)
                            {
                                context.ModelState.AddModelError(memberName, result.ErrorMessage ?? "Custom validation failed");
                            }
                        }
                    }
                }
            }

            // If custom validation failed, handle the errors
            if (!context.ModelState.IsValid)
            {
                HandleStandardValidationFailure(context);
            }
        }

        /// <summary>
        /// Handles standard validation failures
        /// </summary>
        private void HandleStandardValidationFailure(ActionExecutingContext context)
        {
            var filter = new ModelValidationFilter(_logger);
            filter.OnActionExecuting(context);
        }
    }

    /// <summary>
    /// Validation filter specifically for contact form submissions
    /// </summary>
    public class ContactFormValidationFilter : IActionFilter
    {
        private readonly ILogger<ContactFormValidationFilter> _logger;

        public ContactFormValidationFilter(ILogger<ContactFormValidationFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                // Log contact form validation issues
                var clientIp = GetClientIpAddress(context.HttpContext);
                _logger.LogInformation("Contact form validation failed from IP {ClientIP}", clientIp);

                // Return JSON response for contact form
                var errors = GetContactFormErrors(context.ModelState);

                context.Result = new JsonResult(new
                {
                    success = false,
                    message = "Please correct the errors below and try again.",
                    errors = errors
                })
                {
                    StatusCode = 400
                };
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Log successful contact form submissions
            if (context.Result is JsonResult jsonResult)
            {
                var resultValue = jsonResult.Value;
                if (resultValue != null)
                {
                    var successProperty = resultValue.GetType().GetProperty("success");
                    if (successProperty?.GetValue(resultValue) is true)
                    {
                        var clientIp = GetClientIpAddress(context.HttpContext);
                        _logger.LogInformation("Contact form successfully submitted from IP {ClientIP}", clientIp);
                    }
                }
            }
        }

        /// <summary>
        /// Gets formatted errors specific to contact form fields
        /// </summary>
        private Dictionary<string, string> GetContactFormErrors(ModelStateDictionary modelState)
        {
            var errors = new Dictionary<string, string>();

            var fieldMappings = new Dictionary<string, string>
            {
                ["Name"] = "Please enter your name",
                ["Email"] = "Please enter a valid email address",
                ["Subject"] = "Please enter a subject for your message",
                ["Message"] = "Please enter your message",
                ["Phone"] = "Please enter a valid phone number",
                ["Company"] = "Please enter your company name"
            };

            foreach (var kvp in modelState)
            {
                if (kvp.Value.Errors.Any())
                {
                    var fieldName = kvp.Key;
                    var firstError = kvp.Value.Errors.First().ErrorMessage;

                    if (fieldMappings.ContainsKey(fieldName))
                    {
                        errors[fieldName.ToLowerInvariant()] = fieldMappings[fieldName];
                    }
                    else
                    {
                        errors[fieldName.ToLowerInvariant()] = firstError ?? "This field is required";
                    }
                }
            }

            return errors;
        }

        /// <summary>
        /// Gets the client IP address from the request
        /// </summary>
        private static string GetClientIpAddress(HttpContext context)
        {
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedFor))
            {
                return forwardedFor.Split(',')[0].Trim();
            }

            return context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }
}