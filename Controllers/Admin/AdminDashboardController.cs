using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SPEEDYPHONEFIX.v2.Application.DTOs.Admin;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/dashboard")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var totalBlogPosts = await _context.BlogPosts.AsNoTracking().CountAsync();
            var publishedBlogPosts = await _context.BlogPosts.AsNoTracking().CountAsync(p => p.IsPublished);
            var draftBlogPosts = totalBlogPosts - publishedBlogPosts;

            var totalInboxMessages = await _context.ContactMessages.AsNoTracking().CountAsync();
            var unreadInboxMessages = await _context.ContactMessages.AsNoTracking().CountAsync(m => m.Status == ContactMessageStatus.New);

            var totalCategories = await _context.Categories.AsNoTracking().CountAsync();
            var totalProducts = await _context.Products.AsNoTracking().CountAsync();

            var recentMessages = await _context.ContactMessages
                .AsNoTracking()
                .OrderByDescending(m => m.CreationDate)
                .Take(5)
                .ToListAsync();

            var recentBlogPosts = await _context.BlogPosts
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreationDate)
                .Take(5)
                .ToListAsync();

            var viewModel = new AdminDashboardViewModel
            {
                TotalBlogPosts = totalBlogPosts,
                PublishedBlogPosts = publishedBlogPosts,
                DraftBlogPosts = draftBlogPosts,
                TotalInboxMessages = totalInboxMessages,
                UnreadInboxMessages = unreadInboxMessages,
                TotalCategories = totalCategories,
                TotalProducts = totalProducts,
                RecentMessages = recentMessages,
                RecentBlogPosts = recentBlogPosts
            };

            return View("~/Views/Admin/Dashboard/Index.cshtml", viewModel);
        }
    }
}
