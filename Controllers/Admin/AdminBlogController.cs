using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SPEEDYPHONEFIX.v2.Application.DTOs.Ai;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;
using Ganss.Xss;
using Microsoft.Extensions.Caching.Memory;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/blog")]
    public class AdminBlogController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAiBlogService _aiBlogService;
        private readonly IImageService _imageService;
        private readonly ILogger<AdminBlogController> _logger;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;

        private const string BlogsCacheKey = "ActiveBlogs_CacheKey";

        public AdminBlogController(
            ApplicationDbContext context,
            IAiBlogService aiBlogService,
            IImageService imageService,
            ILogger<AdminBlogController> logger,
            IMemoryCache cache,
            IConfiguration configuration)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _aiBlogService = aiBlogService ?? throw new ArgumentNullException(nameof(aiBlogService));
            _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        // ==========================================
        // 1. GET: /admin/blog (Article List)
        // ==========================================
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var posts = await _context.BlogPosts
                .Include(p => p.Category)
                .AsNoTracking()
                .OrderByDescending(p => p.CreationDate)
                .ToListAsync();

            return View("~/Views/Admin/Blog/Index.cshtml", posts);
        }

        // ==========================================
        // 2. GET: /admin/blog/create
        // ==========================================
        [HttpGet("create")]
        public async Task<IActionResult> Create()
        {
            await EnsureCategoriesAvailableAsync();

            var model = new BlogPost
            {
                IsPublished = false,
                CreationDate = DateTime.UtcNow
            };

            ViewBag.Categories = await _context.BlogCategories
                .AsNoTracking()
                .OrderBy(c => c.NameSv)
                .ToListAsync();

            return View("~/Views/Admin/Blog/Create.cshtml", model);
        }

        // ==========================================
        // 3. POST: /admin/blog/create
        // ==========================================
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BlogPost blogPost, IFormFile? featuredImageFile, string? generatedImageUrl)
        {
            // Sanitize rich HTML from both Quill.js editors with HtmlSanitizer
            var sanitizer = new HtmlSanitizer();
            blogPost.ContentSv = sanitizer.Sanitize(blogPost.ContentSv ?? string.Empty);
            blogPost.ContentEn = !string.IsNullOrWhiteSpace(blogPost.ContentEn)
                ? sanitizer.Sanitize(blogPost.ContentEn)
                : string.Empty;

            if (string.IsNullOrWhiteSpace(blogPost.ContentSv))
            {
                ModelState.AddModelError(nameof(blogPost.ContentSv), "Swedish content is required.");
            }

            ModelState.Remove(nameof(BlogPost.Category));

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.BlogCategories
                    .AsNoTracking()
                    .OrderBy(c => c.NameSv)
                    .ToListAsync();

                return View("~/Views/Admin/Blog/Create.cshtml", blogPost);
            }

            try
            {
                var finalImageUrl = !string.IsNullOrWhiteSpace(generatedImageUrl)
                    ? generatedImageUrl.Trim()
                    : blogPost.GeneratedImageUrl?.Trim();

                if (!string.IsNullOrWhiteSpace(finalImageUrl))
                {
                    blogPost.FeaturedImageUrl = finalImageUrl;
                }
                else if (featuredImageFile != null && featuredImageFile.Length > 0)
                {
                    blogPost.FeaturedImageUrl = await _imageService.UploadImageAsync(featuredImageFile, "images/blog");
                }

                blogPost.CreationDate = DateTime.UtcNow;
                _context.BlogPosts.Add(blogPost);
                await _context.SaveChangesAsync();
                _cache.Remove(BlogsCacheKey);

                TempData["SuccessMessage"] = $"Article '{blogPost.TitleSv}' was created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating blog post.");
                ModelState.AddModelError(string.Empty, "An error occurred: " + ex.Message);

                ViewBag.Categories = await _context.BlogCategories
                    .AsNoTracking()
                    .OrderBy(c => c.NameSv)
                    .ToListAsync();

                return View("~/Views/Admin/Blog/Create.cshtml", blogPost);
            }
        }

        // ==========================================
        // 4. GET: /admin/blog/edit/{id}
        // ==========================================
        [HttpGet("edit/{id:long}")]
        public async Task<IActionResult> Edit(long id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post == null)
            {
                TempData["ErrorMessage"] = "Article not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _context.BlogCategories
                .AsNoTracking()
                .OrderBy(c => c.NameSv)
                .ToListAsync();

            return View("~/Views/Admin/Blog/Edit.cshtml", post);
        }

        // ==========================================
        // 5. POST: /admin/blog/edit/{id}
        // ==========================================
        [HttpPost("edit/{id:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, BlogPost model, IFormFile? featuredImageFile, string? generatedImageUrl)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            // Sanitize rich HTML from both Quill.js editors with HtmlSanitizer
            var sanitizer = new HtmlSanitizer();
            model.ContentSv = sanitizer.Sanitize(model.ContentSv ?? string.Empty);
            model.ContentEn = !string.IsNullOrWhiteSpace(model.ContentEn)
                ? sanitizer.Sanitize(model.ContentEn)
                : string.Empty;

            if (string.IsNullOrWhiteSpace(model.ContentSv))
            {
                ModelState.AddModelError(nameof(model.ContentSv), "Swedish content is required.");
            }

            ModelState.Remove(nameof(BlogPost.Category));

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _context.BlogCategories
                    .AsNoTracking()
                    .OrderBy(c => c.NameSv)
                    .ToListAsync();

                return View("~/Views/Admin/Blog/Edit.cshtml", model);
            }

            var post = await _context.BlogPosts.FindAsync(id);
            if (post == null)
            {
                TempData["ErrorMessage"] = "Article not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var finalImageUrl = !string.IsNullOrWhiteSpace(generatedImageUrl)
                    ? generatedImageUrl.Trim()
                    : model.GeneratedImageUrl?.Trim();

                if (!string.IsNullOrWhiteSpace(finalImageUrl))
                {
                    if (!string.IsNullOrEmpty(post.FeaturedImageUrl) && !post.FeaturedImageUrl.Equals(finalImageUrl, StringComparison.OrdinalIgnoreCase))
                    {
                        _imageService.DeleteImage(post.FeaturedImageUrl);
                    }
                    post.FeaturedImageUrl = finalImageUrl;
                }
                else if (featuredImageFile != null && featuredImageFile.Length > 0)
                {
                    if (!string.IsNullOrEmpty(post.FeaturedImageUrl))
                    {
                        _imageService.DeleteImage(post.FeaturedImageUrl);
                    }
                    post.FeaturedImageUrl = await _imageService.UploadImageAsync(featuredImageFile, "images/blog");
                }

                // Update core properties
                post.CategoryId = model.CategoryId;
                post.IsPublished = model.IsPublished;

                // Update Swedish properties
                post.TitleSv = model.TitleSv;
                post.SlugSv = model.SlugSv;
                post.ContentSv = model.ContentSv;
                post.ExcerptSv = model.ExcerptSv;
                post.MetaTitleSv = model.MetaTitleSv;
                post.MetaDescriptionSv = model.MetaDescriptionSv;

                // Update English properties
                post.TitleEn = model.TitleEn;
                post.SlugEn = model.SlugEn;
                post.ContentEn = model.ContentEn;
                post.ExcerptEn = model.ExcerptEn;
                post.MetaTitleEn = model.MetaTitleEn;
                post.MetaDescriptionEn = model.MetaDescriptionEn;

                await _context.SaveChangesAsync();
                _cache.Remove(BlogsCacheKey);

                TempData["SuccessMessage"] = $"Article '{post.TitleSv}' was updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating article ID {Id}", id);
                ModelState.AddModelError(string.Empty, "An error occurred: " + ex.Message);

                ViewBag.Categories = await _context.BlogCategories
                    .AsNoTracking()
                    .OrderBy(c => c.NameSv)
                    .ToListAsync();

                return View("~/Views/Admin/Blog/Edit.cshtml", model);
            }
        }

        // ==========================================
        // 6. POST: /admin/blog/delete/{id}
        // ==========================================
        [HttpPost("delete/{id:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post == null)
            {
                TempData["ErrorMessage"] = "Article not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (!string.IsNullOrEmpty(post.FeaturedImageUrl))
                {
                    _imageService.DeleteImage(post.FeaturedImageUrl);
                }

                _context.BlogPosts.Remove(post);
                await _context.SaveChangesAsync();
                _cache.Remove(BlogsCacheKey);

                TempData["SuccessMessage"] = "Article has been deleted successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting article ID {Id}", id);
                TempData["ErrorMessage"] = "An error occurred during deletion: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 7. AJAX: Generate Swedish Content
        // ==========================================
        [HttpPost("generate-sv")]
        public async Task<IActionResult> GenerateSwedishContent([FromBody] AiRequest model)
        {
            if (string.IsNullOrWhiteSpace(model?.Topic))
            {
                return BadRequest(new { success = false, message = "Topic is required." });
            }

            try
            {
                var result = await _aiBlogService.GenerateSwedishArticleAsync(model.Topic, model.Keywords ?? string.Empty);

                string? imageUrl = null;
                string? imageError = null;
                try
                {
                    imageUrl = await _aiBlogService.GenerateBlogImageAsync(result.Title);
                }
                catch (Exception imgEx)
                {
                    imageError = imgEx.Message;
                    _logger.LogError(imgEx, "DALL-E Image generation failed for title: {Title}", result.Title);
                    Console.WriteLine($"[ADMIN BLOG CONTROLLER] DALL-E failed for '{result.Title}': {imgEx.Message}");
                }

                return Ok(new 
                { 
                    success = true, 
                    data = result,
                    imageUrl = imageUrl,
                    imageError = imageError
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI generation failed for topic: {Topic}", model.Topic);
                return StatusCode(500, new { success = false, message = "AI generation failed: " + ex.Message });
            }
        }

        // ==========================================
        // 8. AJAX: Translate to English
        // ==========================================
        [HttpPost("translate-en")]
        public async Task<IActionResult> TranslateToEnglish([FromBody] TranslateRequest model)
        {
            if (string.IsNullOrWhiteSpace(model?.TitleSv) || string.IsNullOrWhiteSpace(model?.ContentSv))
            {
                return BadRequest(new { success = false, message = "Swedish title and content are required for translation." });
            }

            try
            {
                var result = await _aiBlogService.TranslateToEnglishAsync(
                    model.TitleSv,
                    model.ContentSv,
                    model.ExcerptSv ?? string.Empty,
                    model.MetaTitleSv ?? string.Empty,
                    model.MetaDescSv ?? string.Empty);

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Translation to English failed.");
                return StatusCode(500, new { success = false, message = "Translation failed: " + ex.Message });
            }
        }

        // ==========================================
        // 9. Diagnostic: Inspect OpenAI Models
        // ==========================================
        [HttpGet("test-openai-models")]
        public async Task<IActionResult> TestOpenAiModels()
        {
            var apiKey = _configuration["OpenAI:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return Content("{\"error\": \"OpenAI:ApiKey is not configured in appsettings.json.\"}", "application/json");
            }

            using var httpClient = new HttpClient();
            using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.openai.com/v1/models");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            try
            {
                var response = await httpClient.SendAsync(request);
                var responseString = await response.Content.ReadAsStringAsync();

                return Content(responseString, "application/json");
            }
            catch (Exception ex)
            {
                return Content($"{{\"error\": \"Exception while calling OpenAI API: {ex.Message}\"}}", "application/json");
            }
        }

        private async Task EnsureCategoriesAvailableAsync()
        {
            if (!await _context.BlogCategories.AnyAsync())
            {
                _context.BlogCategories.AddRange(
                    new BlogCategory
                    {
                        NameSv = "Mobilreparation",
                        SlugSv = "mobilreparation",
                        NameEn = "Mobile Repair",
                        SlugEn = "mobile-repair"
                    },
                    new BlogCategory
                    {
                        NameSv = "Tips & Guider",
                        SlugSv = "tips-och-guider",
                        NameEn = "Tips & Guides",
                        SlugEn = "tips-and-guides"
                    }
                );
                await _context.SaveChangesAsync();
            }
        }
    }

    public class AiRequest
    {
        public string Topic { get; set; } = string.Empty;
        public string Keywords { get; set; } = string.Empty;
    }

    public class TranslateRequest
    {
        public string TitleSv { get; set; } = string.Empty;
        public string ContentSv { get; set; } = string.Empty;
        public string? ExcerptSv { get; set; }
        public string? MetaTitleSv { get; set; }
        public string? MetaDescSv { get; set; }
    }
}
