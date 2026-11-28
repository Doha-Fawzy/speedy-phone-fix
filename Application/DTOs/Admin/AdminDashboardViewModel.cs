using System.Collections.Generic;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Admin
{
    public class AdminDashboardViewModel
    {
        // 1. Blog CMS Metrics
        public int TotalBlogPosts { get; set; }
        public int PublishedBlogPosts { get; set; }
        public int DraftBlogPosts { get; set; }

        // 2. Inbox & Customer Inquiries Metrics
        public int TotalInboxMessages { get; set; }
        public int UnreadInboxMessages { get; set; }

        // 3. Catalog Metrics
        public int TotalCategories { get; set; }
        public int TotalProducts { get; set; }

        // 4. Recent Live Data
        public List<ContactMessage> RecentMessages { get; set; } = new List<ContactMessage>();
        public List<BlogPost> RecentBlogPosts { get; set; } = new List<BlogPost>();
    }
}
