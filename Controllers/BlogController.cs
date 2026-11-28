using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    [Route("{lang:regex(^(sv|en)$)}/blog")]
    public class BlogController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string BlogsCacheKey = "ActiveBlogs_CacheKey";

        public BlogController(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        // ==========================================
        // 0. Fallback Root Redirect: /blog -> /sv/blog
        // ==========================================
        [HttpGet("/blog")]
        public IActionResult LegacyBlogRedirect()
        {
            return RedirectPermanent("/sv/blog");
        }

        // ==========================================
        // 1. GET: /{lang}/blog (Articles Listing)
        // ==========================================
        [HttpGet("")]
        public async Task<IActionResult> Index(string lang)
        {
            lang = lang.ToLowerInvariant();
            ViewBag.Lang = lang;

            var posts = await GetPublishedBlogPostsAsync();
            return View("~/Views/Blog/Index.cshtml", posts);
        }

        // ==========================================
        // 2. GET: /{lang}/blog/{slug} (Article Details)
        // ==========================================
        [HttpGet("{slug}")]
        public async Task<IActionResult> Details(string lang, string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            lang = lang.ToLowerInvariant();
            slug = slug.Trim().ToLowerInvariant();

            var posts = await GetPublishedBlogPostsAsync();
            var post = posts.FirstOrDefault(p =>
                lang == "sv"
                    ? p.SlugSv.Equals(slug, StringComparison.OrdinalIgnoreCase)
                    : p.SlugEn.Equals(slug, StringComparison.OrdinalIgnoreCase));

            if (post == null)
            {
                return NotFound();
            }

            ViewBag.Lang = lang;
            return View("~/Views/Blog/Details.cshtml", post);
        }

        private async Task<List<BlogPost>> GetPublishedBlogPostsAsync()
        {
            var posts = await _cache.GetOrCreateAsync(BlogsCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(15));
                entry.SetSlidingExpiration(TimeSpan.FromMinutes(5));

                return await _context.BlogPosts
                    .Include(p => p.Category)
                    .AsNoTracking()
                    .Where(p => p.IsPublished)
                    .OrderByDescending(p => p.CreationDate)
                    .ToListAsync();
            });

            return posts ?? new List<BlogPost>();
        }
    }
}
