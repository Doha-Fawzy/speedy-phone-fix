using System;
using System.Globalization;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Home
{
    /// <summary>
    /// Data Transfer Object representing a "We Repair" device offering on the storefront.
    /// Supports bilingual title with culture-aware resolution.
    /// </summary>
    public class WeRepairListDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? TitleEn { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public string? DescriptionEn { get; set; }
        public int Order { get; set; }

        /// <summary>
        /// Culture-aware device/item title.
        /// </summary>
        public string LocalizedTitle
        {
            get
            {
                var isSv = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("sv", StringComparison.OrdinalIgnoreCase);
                if (isSv)
                {
                    return !string.IsNullOrWhiteSpace(Title) ? Title : (TitleEn ?? string.Empty);
                }
                return !string.IsNullOrWhiteSpace(TitleEn) ? TitleEn : Title;
            }
        }
    }
}
