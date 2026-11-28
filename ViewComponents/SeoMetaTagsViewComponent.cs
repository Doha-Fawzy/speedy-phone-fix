using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Seo;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.ViewComponents
{
    /// <summary>
    /// ViewComponent that dynamically resolves and renders SEO metadata (<title>, <meta name="description">, and <meta name="keywords">)
    /// in the active language based on cached SeoRecord entries.
    /// </summary>
    public class SeoMetaTagsViewComponent : ViewComponent
    {
        private readonly ISeoService _seoService;

        public SeoMetaTagsViewComponent(ISeoService seoService)
        {
            _seoService = seoService ?? throw new ArgumentNullException(nameof(seoService));
        }

        public async Task<IViewComponentResult> InvokeAsync(string sectionName = "home")
        {
            var record = await _seoService.GetBySectionAsync(sectionName);
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
            bool isSv = lang.Equals("sv", StringComparison.OrdinalIgnoreCase);

            // Default fallback metadata when no specific record or fields exist
            string defaultTitle = isSv
                ? "SpeedyPhoneFix - Mobil- & Datorreparation i Stockholm"
                : "SpeedyPhoneFix - Phone & Computer Repair in Stockholm";

            string defaultDesc = isSv
                ? "Snabb och professionell mobil- och datorreparation med garanti. Laga iPhone, Samsung, iPad & MacBook."
                : "Fast and professional mobile phone and computer repair with warranty. Fix iPhone, Samsung, iPad & MacBook.";

            string defaultKeywords = isSv
                ? "mobilreparation, laga iphone, skärmbyte, batteribyte, datorreparation, stockholm"
                : "phone repair, fix iphone, screen replacement, battery replacement, computer repair, stockholm";

            var model = new SeoMetaTagsViewModel
            {
                SectionName = sectionName,
                Language = isSv ? "sv" : "en",
                Title = isSv
                    ? (!string.IsNullOrWhiteSpace(record?.TitleSv) ? record.TitleSv : defaultTitle)
                    : (!string.IsNullOrWhiteSpace(record?.TitleEn) ? record.TitleEn : defaultTitle),
                Description = isSv
                    ? (!string.IsNullOrWhiteSpace(record?.DescriptionSv) ? record.DescriptionSv : defaultDesc)
                    : (!string.IsNullOrWhiteSpace(record?.DescriptionEn) ? record.DescriptionEn : defaultDesc),
                Keywords = isSv
                    ? (!string.IsNullOrWhiteSpace(record?.KeywordsSv) ? record.KeywordsSv : defaultKeywords)
                    : (!string.IsNullOrWhiteSpace(record?.KeywordsEn) ? record.KeywordsEn : defaultKeywords)
            };

            return View(model);
        }
    }
}
