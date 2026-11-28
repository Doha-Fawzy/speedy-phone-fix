using System;

namespace SPEEDYPHONEFIX.v2
{
    public static class ImageHelper
    {
        public static string Resolve(string? url, string defaultFolder = "images")
        {
            if (string.IsNullOrWhiteSpace(url))
                return string.Empty;

            var trimmed = url.Trim();

            if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            string encodedUrl = trimmed.Replace(" ", "%20");

            if (encodedUrl.StartsWith("/"))
            {
                return encodedUrl;
            }

            if (encodedUrl.StartsWith("images/", StringComparison.OrdinalIgnoreCase) ||
                encodedUrl.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
            {
                return "/" + encodedUrl;
            }

            var folder = string.IsNullOrWhiteSpace(defaultFolder) ? "images" : defaultFolder.Trim('/', '\\');
            return $"/{folder}/{encodedUrl}";
        }

        public static string ToImageUrl(this string? url, string defaultFolder = "images") => Resolve(url, defaultFolder);
    }
}
