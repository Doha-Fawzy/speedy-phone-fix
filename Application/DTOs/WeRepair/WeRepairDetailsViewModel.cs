using System;
using System.Globalization;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.WeRepair
{
    /// <summary>
    /// ViewModel for the public-facing "We Repair" SEO landing and details page.
    /// Supports bilingual content (Swedish primary with English translation and fallback).
    /// </summary>
    public class WeRepairDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? TitleEn { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public string? DescriptionEn { get; set; }
        public string? SeoKeywords { get; set; }
        public string? SeoDescription { get; set; }

        /// <summary>
        /// Resolved target URL to the matching Subcategory page (e.g. "/categories/laga-mac-lund/subcategories").
        /// </summary>
        public string SubCategoryUrl { get; set; } = "/categories";

        /// <summary>
        /// Resolved target URL to the matching Category repair / booking page (e.g. "/category/iphone" or "/categories").
        /// </summary>
        public string CategoryUrl { get; set; } = "/categories";
        public string? MatchedCategoryName { get; set; }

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

        /// <summary>
        /// Culture-aware rich HTML description.
        /// </summary>
        public string LocalizedDescription
        {
            get
            {
                var isSv = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("sv", StringComparison.OrdinalIgnoreCase);
                if (isSv)
                {
                    return !string.IsNullOrWhiteSpace(Description) ? Description : (DescriptionEn ?? string.Empty);
                }
                return !string.IsNullOrWhiteSpace(DescriptionEn) ? DescriptionEn : (Description ?? string.Empty);
            }
        }
    }
}
