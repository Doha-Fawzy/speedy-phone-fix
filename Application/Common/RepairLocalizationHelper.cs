using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.Extensions.Localization;

namespace SPEEDYPHONEFIX.v2.Application.Common
{
    /// <summary>
    /// Centralized hybrid localization helper for repair service titles and subtitles.
    /// Normalizes raw Swedish database titles and maps them into canonical resource keys,
    /// providing full Swedish and English support with safe fallbacks for custom repairs.
    /// </summary>
    public static class RepairLocalizationHelper
    {
        private static readonly Dictionary<string, string> TitleToKeyMap = new(StringComparer.OrdinalIgnoreCase)
        {
            // 1. General inquiries / diagnostics
            { "för övriga frågor", "OtherInquiries" },
            { "for ovriga fragor", "OtherInquiries" },
            { "övriga frågor", "OtherInquiries" },
            { "ovriga fragor", "OtherInquiries" },
            { "övriga fel", "OtherInquiries" },
            { "ovriga fel", "OtherInquiries" },

            // 2. Back glass replacement
            { "baksida glasbyte", "BackGlass" },
            { "baksidabyte", "BackGlass" },

            // 3. Battery replacement
            { "batteribyte", "Battery" },
            { "batteri byte", "Battery" },

            // 4. Original screen replacement
            { "skärmbyte orginal", "ScreenOriginal" },
            { "skärmbyte original", "ScreenOriginal" },
            { "skarmbyte orginal", "ScreenOriginal" },
            { "skarmbyte original", "ScreenOriginal" },

            // 5. Camera replacement
            { "kamera byte", "Camera" },
            { "kamerabyte", "Camera" },

            // 6. Speaker replacement
            { "byte av högtalare", "Speaker" },
            { "byte av hogtalare", "Speaker" },
            { "högtalarbyte", "Speaker" },
            { "hogtalarbyte", "Speaker" },

            // 7. Charging port replacement (including database typo "laddkontak")
            { "byte av laddkontakt", "ChargingPort" },
            { "byte av laddkontak", "ChargingPort" },
            { "laddkontaktbyte", "ChargingPort" },
            { "laddkontakt byte", "ChargingPort" },

            // 8. Camera lens glass replacement
            { "kameralins glasbyte", "CameraLens" },
            { "kameralinsbyte", "CameraLens" },
            { "kameralins byte", "CameraLens" },

            // 9. Replacement screen (aftermarket)
            { "skärmbyte ersättning", "ScreenReplacement" },
            { "skarmbyte ersattning", "ScreenReplacement" },

            // 10. iPad glass / touch replacement
            { "ipad glas/touch byte", "IpadGlassTouch" },
            { "ipad glas / touch byte", "IpadGlassTouch" },
            { "ipad glas touch byte", "IpadGlassTouch" },

            // 11. iPad battery replacement
            { "ipad batteri byte", "IpadBattery" },
            { "ipad batteribyte", "IpadBattery" },

            // 12. iPad full screen replacement (LCD & glass)
            { "ipad skärm med lcd & glas byte", "IpadFullScreen" },
            { "ipad skarm med lcd & glas byte", "IpadFullScreen" },
            { "ipad skärm med lcd och glas byte", "IpadFullScreen" },

            // 13. Premium OLED screen replacement
            { "premium oled-skärm", "PremiumOled" },
            { "premium oled-skarm", "PremiumOled" },
            { "premium oled skärm", "PremiumOled" },
            { "premium oled skarm", "PremiumOled" },

            // 14. iPhone charging port replacement
            { "iphone laddkontakt byte", "IphoneChargingPort" },
            { "iphone laddkontaktbyte", "IphoneChargingPort" },

            // 15. Original battery replacement
            { "batteri byte orginal", "BatteryOriginal" },
            { "batteri byte original", "BatteryOriginal" },
            { "batteribyte orginal", "BatteryOriginal" },
            { "batteribyte original", "BatteryOriginal" },

            // 16. Original LCD screen replacement
            { "lcd skärmbyte original", "LcdScreenOriginal" },
            { "lcd skarmbyte original", "LcdScreenOriginal" },
            { "lcd skärmbyte orginal", "LcdScreenOriginal" },
            { "lcd skarmbyte orginal", "LcdScreenOriginal" },

            // 17. iPad charging port replacement
            { "ipad laddkontakt byte", "IpadChargingPort" },
            { "ipad laddkontaktbyte", "IpadChargingPort" }
        };

        /// <summary>
        /// Normalizes raw database titles (trimmed, lowercased, multiple spaces collapsed)
        /// and resolves the canonical resource key.
        /// </summary>
        public static string GetCanonicalKey(string? rawTitle)
        {
            if (string.IsNullOrWhiteSpace(rawTitle))
            {
                return string.Empty;
            }

            var normalized = Regex.Replace(rawTitle.Trim().ToLowerInvariant(), @"\s+", " ");
            return TitleToKeyMap.TryGetValue(normalized, out var canonicalKey) ? canonicalKey : string.Empty;
        }

        /// <summary>
        /// Localizes a repair service title for string-based localizers (Controllers / Services).
        /// Falls back to rawTitle if no resource key is matched or found.
        /// </summary>
        public static string LocalizeRepairTitle(string? rawTitle, IStringLocalizer localizer)
        {
            if (string.IsNullOrWhiteSpace(rawTitle))
            {
                return string.Empty;
            }

            var canonicalKey = GetCanonicalKey(rawTitle);
            if (!string.IsNullOrEmpty(canonicalKey))
            {
                var localized = localizer[$"RepairTitle_{canonicalKey}"];
                if (!localized.ResourceNotFound && !string.IsNullOrWhiteSpace(localized.Value))
                {
                    return localized.Value;
                }
            }

            return rawTitle;
        }

        /// <summary>
        /// Localizes a repair service title for HTML-based localizers (Razor Views).
        /// Falls back to rawTitle if no resource key is matched or found.
        /// </summary>
        public static string LocalizeRepairTitle(string? rawTitle, IHtmlLocalizer localizer)
        {
            if (string.IsNullOrWhiteSpace(rawTitle))
            {
                return string.Empty;
            }

            var canonicalKey = GetCanonicalKey(rawTitle);
            if (!string.IsNullOrEmpty(canonicalKey))
            {
                var localized = localizer[$"RepairTitle_{canonicalKey}"];
                if (!localized.IsResourceNotFound && !string.IsNullOrWhiteSpace(localized.Value))
                {
                    return localized.Value;
                }
            }

            return rawTitle;
        }

        /// <summary>
        /// Localizes a repair card subtitle for string-based localizers.
        /// Falls back to GenericRepairFallback if no matching description is found.
        /// </summary>
        public static string LocalizeRepairSubtitle(string? rawTitle, IStringLocalizer localizer)
        {
            var canonicalKey = GetCanonicalKey(rawTitle);
            if (!string.IsNullOrEmpty(canonicalKey))
            {
                var localized = localizer[$"RepairDesc_{canonicalKey}"];
                if (!localized.ResourceNotFound && !string.IsNullOrWhiteSpace(localized.Value))
                {
                    return localized.Value;
                }
            }

            return localizer["GenericRepairFallback"]?.Value ?? "Professional repair with warranty and quality parts";
        }

        /// <summary>
        /// Localizes a repair card subtitle for HTML-based localizers (Razor Views).
        /// Falls back to GenericRepairFallback if no matching description is found.
        /// </summary>
        public static string LocalizeRepairSubtitle(string? rawTitle, IHtmlLocalizer localizer)
        {
            var canonicalKey = GetCanonicalKey(rawTitle);
            if (!string.IsNullOrEmpty(canonicalKey))
            {
                var localized = localizer[$"RepairDesc_{canonicalKey}"];
                if (!localized.IsResourceNotFound && !string.IsNullOrWhiteSpace(localized.Value))
                {
                    return localized.Value;
                }
            }

            return localizer["GenericRepairFallback"]?.Value ?? "Professional repair with warranty and quality parts";
        }
    }
}

