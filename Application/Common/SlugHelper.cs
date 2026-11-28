using System.Text.RegularExpressions;

namespace SPEEDYPHONEFIX.v2.Application.Common
{
    public static class SlugHelper
    {
        public static string GenerateSlug(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return string.Empty;

            var slug = title.Trim().ToLowerInvariant();
            slug = slug.Replace("å", "a").Replace("ä", "a").Replace("ö", "o");
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"\s+", "-").Trim('-');
            return slug;
        }
    }
}
