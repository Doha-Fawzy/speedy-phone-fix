using System;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Review
{
    /// <summary>
    /// DTO representing a customer review for display on the storefront.
    /// </summary>
    public class ReviewDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? City { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public bool IsVerified { get; set; }
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Generates a 2-character initials string for fallback circular avatars.
        /// </summary>
        public string Initials
        {
            get
            {
                if (string.IsNullOrWhiteSpace(CustomerName)) return "SF";
                var parts = CustomerName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
                return $"{parts[0][0]}{parts[^1][0]}".ToUpper();
            }
        }

        /// <summary>
        /// Formats elapsed time with singular/plural support from minutes up to years.
        /// </summary>
        public string TimeAgo
        {
            get
            {
                var span = DateTime.UtcNow - CreatedAt;
                if (span.TotalDays >= 365)
                {
                    int years = (int)(span.TotalDays / 365);
                    return years == 1 ? "1 year ago" : $"{years} years ago";
                }
                if (span.TotalDays >= 30)
                {
                    int months = (int)(span.TotalDays / 30);
                    return months == 1 ? "1 month ago" : $"{months} months ago";
                }
                if (span.TotalDays >= 7)
                {
                    int weeks = (int)(span.TotalDays / 7);
                    return weeks == 1 ? "1 week ago" : $"{weeks} weeks ago";
                }
                if (span.TotalDays >= 1)
                {
                    int days = (int)span.TotalDays;
                    return days == 1 ? "1 day ago" : $"{days} days ago";
                }
                if (span.TotalHours >= 1)
                {
                    int hours = (int)span.TotalHours;
                    return hours == 1 ? "1 hour ago" : $"{hours} hours ago";
                }
                if (span.TotalMinutes >= 1)
                {
                    int minutes = (int)span.TotalMinutes;
                    return minutes == 1 ? "1 minute ago" : $"{minutes} minutes ago";
                }
                return "Just now";
            }
        }
    }
}

