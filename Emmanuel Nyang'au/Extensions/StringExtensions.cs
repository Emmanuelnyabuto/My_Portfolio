using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace PortfolioSite.Extensions
{
    /// <summary>
    /// Extension methods for string manipulation and utilities
    /// </summary>
    public static class StringExtensions
    {
        #region Slug Generation

        /// <summary>
        /// Converts a string to a URL-friendly slug
        /// </summary>
        /// <param name="text">The text to convert</param>
        /// <param name="maxLength">Maximum length of the slug (default: 50)</param>
        /// <returns>URL-friendly slug</returns>
        public static string ToSlug(this string text, int maxLength = 50)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Convert to lowercase and normalize
            text = text.ToLowerInvariant().Trim();

            // Remove diacritics (accents)
            text = text.RemoveDiacritics();

            // Replace spaces and invalid characters with hyphens
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");
            text = Regex.Replace(text, @"\s+", "-");
            text = Regex.Replace(text, @"-+", "-");

            // Remove leading/trailing hyphens
            text = text.Trim('-');

            // Truncate if too long
            if (text.Length > maxLength)
            {
                text = text.Substring(0, maxLength).Trim('-');
            }

            return text;
        }

        /// <summary>
        /// Removes diacritics (accent marks) from text
        /// </summary>
        /// <param name="text">Text to process</param>
        /// <returns>Text without diacritics</returns>
        public static string RemoveDiacritics(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        #endregion

        #region Text Manipulation

        /// <summary>
        /// Truncates text to specified length with ellipsis
        /// </summary>
        /// <param name="text">Text to truncate</param>
        /// <param name="maxLength">Maximum length</param>
        /// <param name="ellipsis">Ellipsis character(s) to append</param>
        /// <returns>Truncated text</returns>
        public static string Truncate(this string text, int maxLength, string ellipsis = "...")
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length <= maxLength)
                return text ?? string.Empty;

            var truncatedLength = maxLength - ellipsis.Length;
            if (truncatedLength <= 0)
                return ellipsis;

            var truncated = text.Substring(0, truncatedLength);

            // Try to break at word boundary
            var lastSpace = truncated.LastIndexOf(' ');
            if (lastSpace > truncatedLength * 0.75) // Only if we don't lose too much
            {
                truncated = truncated.Substring(0, lastSpace);
            }

            return truncated + ellipsis;
        }

        /// <summary>
        /// Truncates text to specified number of words
        /// </summary>
        /// <param name="text">Text to truncate</param>
        /// <param name="wordCount">Maximum number of words</param>
        /// <param name="ellipsis">Ellipsis to append if truncated</param>
        /// <returns>Truncated text</returns>
        public static string TruncateWords(this string text, int wordCount, string ellipsis = "...")
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var words = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length <= wordCount)
                return text;

            var truncated = string.Join(" ", words.Take(wordCount));
            return truncated + ellipsis;
        }

        /// <summary>
        /// Capitalizes the first letter of each word
        /// </summary>
        /// <param name="text">Text to process</param>
        /// <returns>Title cased text</returns>
        public static string ToTitleCase(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(text.ToLowerInvariant());
        }

        /// <summary>
        /// Converts text to sentence case (first letter uppercase, rest lowercase)
        /// </summary>
        /// <param name="text">Text to process</param>
        /// <returns>Sentence cased text</returns>
        public static string ToSentenceCase(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.ToLowerInvariant().Trim();
            return char.ToUpperInvariant(text[0]) + text.Substring(1);
        }

        /// <summary>
        /// Extracts words from text (removes punctuation and extra spaces)
        /// </summary>
        /// <param name="text">Text to process</param>
        /// <returns>List of words</returns>
        public static List<string> ExtractWords(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            // Remove punctuation and split by whitespace
            var cleanText = Regex.Replace(text, @"[^\w\s]", " ");
            var words = cleanText.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                               .Where(word => word.Length > 1) // Filter out single characters
                               .Select(word => word.ToLowerInvariant())
                               .Distinct()
                               .ToList();

            return words;
        }

        #endregion

        #region Validation and Checking

        /// <summary>
        /// Checks if string is a valid email address
        /// </summary>
        /// <param name="email">Email to validate</param>
        /// <returns>True if valid email format</returns>
        public static bool IsValidEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
                return emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if string is a valid URL
        /// </summary>
        /// <param name="url">URL to validate</param>
        /// <returns>True if valid URL format</returns>
        public static bool IsValidUrl(this string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return Uri.TryCreate(url, UriKind.Absolute, out var result) &&
                   (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>
        /// Checks if string contains only alphanumeric characters
        /// </summary>
        /// <param name="text">Text to check</param>
        /// <returns>True if alphanumeric only</returns>
        public static bool IsAlphanumeric(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return text.All(char.IsLetterOrDigit);
        }

        /// <summary>
        /// Checks if string is a valid phone number (basic validation)
        /// </summary>
        /// <param name="phoneNumber">Phone number to validate</param>
        /// <returns>True if valid phone number format</returns>
        public static bool IsValidPhoneNumber(this string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            // Remove common formatting characters
            var cleaned = Regex.Replace(phoneNumber, @"[\s\-\(\)\+\.]", "");

            // Check if it contains only digits and is reasonable length
            return cleaned.All(char.IsDigit) && cleaned.Length >= 7 && cleaned.Length <= 15;
        }

        #endregion

        #region Security and Hashing

        /// <summary>
        /// Generates a hash of the string using SHA256
        /// </summary>
        /// <param name="text">Text to hash</param>
        /// <returns>SHA256 hash as hexadecimal string</returns>
        public static string ToSha256Hash(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(text);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        /// <summary>
        /// Generates a simple hash code for the string (for non-cryptographic use)
        /// </summary>
        /// <param name="text">Text to hash</param>
        /// <returns>Hash code as string</returns>
        public static string ToSimpleHash(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return "0";

            return text.GetHashCode().ToString();
        }

        /// <summary>
        /// Masks sensitive information (like email, phone) for display
        /// </summary>
        /// <param name="text">Text to mask</param>
        /// <param name="visibleStart">Number of characters visible at start</param>
        /// <param name="visibleEnd">Number of characters visible at end</param>
        /// <param name="maskChar">Character to use for masking</param>
        /// <returns>Masked text</returns>
        public static string MaskSensitiveData(this string text, int visibleStart = 2, int visibleEnd = 2, char maskChar = '*')
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length <= visibleStart + visibleEnd)
                return text;

            var start = text.Substring(0, visibleStart);
            var end = text.Substring(text.Length - visibleEnd);
            var maskLength = text.Length - visibleStart - visibleEnd;
            var mask = new string(maskChar, Math.Max(3, Math.Min(maskLength, 8))); // Limit mask length

            return start + mask + end;
        }

        #endregion

        #region HTML and Encoding

        /// <summary>
        /// Strips HTML tags from text
        /// </summary>
        /// <param name="html">HTML text</param>
        /// <returns>Plain text without HTML tags</returns>
        public static string StripHtml(this string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            // Remove HTML tags
            var withoutTags = Regex.Replace(html, @"<[^>]+>", " ");

            // Decode HTML entities
            withoutTags = System.Net.WebUtility.HtmlDecode(withoutTags);

            // Clean up extra whitespace
            withoutTags = Regex.Replace(withoutTags, @"\s+", " ").Trim();

            return withoutTags;
        }

        /// <summary>
        /// Converts line breaks to HTML br tags
        /// </summary>
        /// <param name="text">Text with line breaks</param>
        /// <returns>HTML with br tags</returns>
        public static string NormalizeLineBreaks(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return text.Replace("\r\n", "\n").Replace("\r", "\n");
        }

        /// <summary>
        /// Converts line breaks to HTML br tags
        /// </summary>
        /// <param name="text">Text with line breaks</param>
        /// <returns>HTML with br tags</returns>
        public static string ToHtmlLineBreaks(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return text.NormalizeLineBreaks().Replace("\n", "<br>");
        }

        #endregion

        #region Formatting and Display

        /// <summary>
        /// Formats a string as a human-readable file size
        /// </summary>
        /// <param name="bytes">Size in bytes as string</param>
        /// <returns>Formatted file size</returns>
        public static string ToFileSize(this string bytes)
        {
            if (!long.TryParse(bytes, out var size))
                return bytes;

            return ToFileSize(size);
        }

        /// <summary>
        /// Formats a number as a human-readable file size
        /// </summary>
        /// <param name="bytes">Size in bytes</param>
        /// <returns>Formatted file size</returns>
        public static string ToFileSize(this long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        /// <summary>
        /// Formats a string as a readable number with thousands separators
        /// </summary>
        /// <param name="number">Number as string</param>
        /// <returns>Formatted number</returns>
        public static string ToFormattedNumber(this string number)
        {
            if (long.TryParse(number, out var longValue))
                return longValue.ToString("N0");

            if (double.TryParse(number, out var doubleValue))
                return doubleValue.ToString("N2");

            return number;
        }

        /// <summary>
        /// Converts a string to kebab-case (lowercase with hyphens)
        /// </summary>
        /// <param name="text">Text to convert</param>
        /// <returns>Kebab-cased text</returns>
        public static string ToKebabCase(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Insert hyphens before uppercase letters (except at start)
            var kebab = Regex.Replace(text, @"(?<!^)([A-Z])", "-$1");

            // Convert to lowercase and replace spaces/underscores with hyphens
            kebab = kebab.ToLowerInvariant()
                        .Replace(" ", "-")
                        .Replace("_", "-");

            // Remove multiple consecutive hyphens
            kebab = Regex.Replace(kebab, @"-+", "-");

            // Remove leading/trailing hyphens
            return kebab.Trim('-');
        }

        /// <summary>
        /// Converts a string to camelCase
        /// </summary>
        /// <param name="text">Text to convert</param>
        /// <returns>CamelCased text</returns>
        public static string ToCamelCase(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var words = text.Split(new[] { ' ', '-', '_' }, StringSplitOptions.RemoveEmptyEntries);

            if (!words.Any())
                return string.Empty;

            var result = words[0].ToLowerInvariant();

            for (int i = 1; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    result += char.ToUpperInvariant(words[i][0]) + words[i].Substring(1).ToLowerInvariant();
                }
            }

            return result;
        }

        /// <summary>
        /// Converts a string to PascalCase
        /// </summary>
        /// <param name="text">Text to convert</param>
        /// <returns>PascalCased text</returns>
        public static string ToPascalCase(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var camelCase = text.ToCamelCase();

            if (camelCase.Length == 0)
                return string.Empty;

            return char.ToUpperInvariant(camelCase[0]) + camelCase.Substring(1);
        }

        #endregion

        #region Search and Comparison

        /// <summary>
        /// Performs a case-insensitive contains check
        /// </summary>
        /// <param name="source">Source string</param>
        /// <param name="value">Value to search for</param>
        /// <returns>True if source contains value (case-insensitive)</returns>
        public static bool ContainsIgnoreCase(this string source, string value)
        {
            if (source == null || value == null)
                return false;

            return source.Contains(value, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Calculates the Levenshtein distance between two strings
        /// </summary>
        /// <param name="source">First string</param>
        /// <param name="target">Second string</param>
        /// <returns>Levenshtein distance</returns>
        public static int LevenshteinDistance(this string source, string target)
        {
            if (string.IsNullOrEmpty(source))
                return target?.Length ?? 0;

            if (string.IsNullOrEmpty(target))
                return source.Length;

            var sourceLength = source.Length;
            var targetLength = target.Length;
            var distance = new int[sourceLength + 1, targetLength + 1];

            // Initialize first column and row
            for (var i = 0; i <= sourceLength; i++)
                distance[i, 0] = i;

            for (var j = 0; j <= targetLength; j++)
                distance[0, j] = j;

            // Calculate distances
            for (var i = 1; i <= sourceLength; i++)
            {
                for (var j = 1; j <= targetLength; j++)
                {
                    var cost = source[i - 1] == target[j - 1] ? 0 : 1;
                    distance[i, j] = Math.Min(
                        Math.Min(distance[i - 1, j] + 1, distance[i, j - 1] + 1),
                        distance[i - 1, j - 1] + cost);
                }
            }

            return distance[sourceLength, targetLength];
        }

        /// <summary>
        /// Calculates similarity percentage between two strings
        /// </summary>
        /// <param name="source">First string</param>
        /// <param name="target">Second string</param>
        /// <returns>Similarity percentage (0-100)</returns>
        public static double SimilarityPercentage(this string source, string target)
        {
            if (source == target)
                return 100.0;

            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target))
                return 0.0;

            var distance = source.LevenshteinDistance(target);
            var maxLength = Math.Max(source.Length, target.Length);

            return Math.Round((1.0 - (double)distance / maxLength) * 100, 2);
        }

        #endregion

        #region Null and Empty Handling

        /// <summary>
        /// Returns the string or a default value if null or empty
        /// </summary>
        /// <param name="value">String value</param>
        /// <param name="defaultValue">Default value to return</param>
        /// <returns>Original string or default value</returns>
        public static string OrDefault(this string? value, string defaultValue = "")
        {
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }

        /// <summary>
        /// Returns null if string is empty or whitespace, otherwise returns the string
        /// </summary>
        /// <param name="value">String value</param>
        /// <returns>String or null</returns>
        public static string? NullIfEmpty(this string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        /// <summary>
        /// Returns empty string if value is null, otherwise returns the string
        /// </summary>
        /// <param name="value">String value</param>
        /// <returns>String or empty string</returns>
        public static string EmptyIfNull(this string? value)
        {
            return value ?? string.Empty;
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Repeats a string a specified number of times
        /// </summary>
        /// <param name="text">Text to repeat</param>
        /// <param name="count">Number of times to repeat</param>
        /// <returns>Repeated text</returns>
        public static string Repeat(this string text, int count)
        {
            if (string.IsNullOrEmpty(text) || count <= 0)
                return string.Empty;

            return string.Concat(Enumerable.Repeat(text, count));
        }

        /// <summary>
        /// Reverses the string
        /// </summary>
        /// <param name="text">Text to reverse</param>
        /// <returns>Reversed text</returns>
        public static string Reverse(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return text ?? string.Empty;

            return new string(text.ToCharArray().Reverse().ToArray());
        }

        /// <summary>
        /// Counts the number of words in the text
        /// </summary>
        /// <param name="text">Text to count words in</param>
        /// <returns>Number of words</returns>
        public static int WordCount(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            return text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        /// <summary>
        /// Estimates reading time in minutes based on average reading speed
        /// </summary>
        /// <param name="text">Text to analyze</param>
        /// <param name="wordsPerMinute">Average reading speed (default: 200 WPM)</param>
        /// <returns>Estimated reading time in minutes</returns>
        public static int EstimateReadingTime(this string text, int wordsPerMinute = 200)
        {
            var wordCount = text.WordCount();
            return Math.Max(1, (int)Math.Ceiling((double)wordCount / wordsPerMinute));
        }

        /// <summary>
        /// Generates a random string of specified length
        /// </summary>
        /// <param name="length">Length of random string</param>
        /// <param name="includeNumbers">Include numbers in random string</param>
        /// <param name="includeSpecialChars">Include special characters</param>
        /// <returns>Random string</returns>
        public static string GenerateRandom(int length, bool includeNumbers = true, bool includeSpecialChars = false)
        {
            const string letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string numbers = "0123456789";
            const string specialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

            var chars = letters;
            if (includeNumbers) chars += numbers;
            if (includeSpecialChars) chars += specialChars;

            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        #endregion
    }
}