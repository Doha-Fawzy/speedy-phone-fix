using System;
using System.Globalization;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.StudentDiscount
{
    /// <summary>
    /// Data Transfer Object for bilingual student discount entries.
    /// Maps from StudentRabatt domain entity (student_rabatt_tbl).
    /// </summary>
    public class StudentDiscountDto
    {
        /// <summary>
        /// Mapped from [s_id] — the primary key of the student discount record.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Swedish rich HTML content (Primary Language).
        /// </summary>
        public string ContentSv { get; set; } = string.Empty;

        /// <summary>
        /// English rich HTML content (Translated/Secondary Language).
        /// </summary>
        public string? ContentEn { get; set; }

        /// <summary>
        /// Localized HTML content resolved according to the current UI culture.
        /// Returns ContentSv if culture is Swedish, or ContentEn if English (with Swedish fallback).
        /// </summary>
        public string Content
        {
            get
            {
                var isSv = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("sv", StringComparison.OrdinalIgnoreCase);
                if (isSv)
                {
                    return !string.IsNullOrWhiteSpace(ContentSv) ? ContentSv : (ContentEn ?? string.Empty);
                }
                return !string.IsNullOrWhiteSpace(ContentEn) ? ContentEn : ContentSv;
            }
        }

        /// <summary>
        /// Safe HTML output alias for <see cref="Content"/>.
        /// </summary>
        public string ProcessedHtml => Content;

        /// <summary>
        /// Mapped from [image] — optional URL to an image associated with the discount.
        /// </summary>
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Mapped from [rabatt_order] — the display order of this discount entry.
        /// </summary>
        public int Order { get; set; }
    }
}
