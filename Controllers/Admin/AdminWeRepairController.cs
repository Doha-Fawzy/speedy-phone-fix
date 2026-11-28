using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/werepair")]
    public class AdminWeRepairController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "ActiveWeRepairs_CacheKey";

        public AdminWeRepairController(ApplicationDbContext context, IImageService imageService, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        private void InvalidateCache()
        {
            _cache.Remove(CacheKey);
        }

        // GET: /admin/werepair
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var items = await _context.WeRepairs
                .AsNoTracking()
                .OrderBy(w => w.Order)
                .ThenByDescending(w => w.DateAdded)
                .ToListAsync();

            return View("~/Views/Admin/WeRepair/Index.cshtml", items);
        }

        // GET: /admin/werepair/create
        [HttpGet("create")]
        public IActionResult Create()
        {
            var model = new WeRepair
            {
                IsActive = true,
                Order = 0
            };
            return View("~/Views/Admin/WeRepair/Create.cshtml", model);
        }

        // POST: /admin/werepair/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WeRepair model, IFormFile? imageFile)
        {
            var sanitizer = new HtmlSanitizer();
            model.Description = !string.IsNullOrWhiteSpace(model.Description) 
                ? sanitizer.Sanitize(model.Description) 
                : null;
            model.DescriptionEn = !string.IsNullOrWhiteSpace(model.DescriptionEn) 
                ? sanitizer.Sanitize(model.DescriptionEn) 
                : null;

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "Swedish title is required.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/WeRepair/Create.cshtml", model);
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    model.ImageUrl = await _imageService.UploadImageAsync(imageFile, "images/werepair");
                }

                model.DateAdded = DateTime.UtcNow;
                _context.WeRepairs.Add(model);
                await _context.SaveChangesAsync();
                InvalidateCache();

                TempData["SuccessMessage"] = $"We Repair item '{model.Title}' was successfully created.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the item: " + ex.Message);
                return View("~/Views/Admin/WeRepair/Create.cshtml", model);
            }
        }

        // GET: /admin/werepair/edit/{id}
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.WeRepairs.FindAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "We Repair item not found.";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Admin/WeRepair/Edit.cshtml", item);
        }

        // POST: /admin/werepair/edit/{id}
        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WeRepair model, IFormFile? imageFile)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var sanitizer = new HtmlSanitizer();
            model.Description = !string.IsNullOrWhiteSpace(model.Description) 
                ? sanitizer.Sanitize(model.Description) 
                : null;
            model.DescriptionEn = !string.IsNullOrWhiteSpace(model.DescriptionEn) 
                ? sanitizer.Sanitize(model.DescriptionEn) 
                : null;

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "Swedish title is required.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/WeRepair/Edit.cshtml", model);
            }

            var item = await _context.WeRepairs.FindAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "We Repair item not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                item.Title = model.Title;
                item.TitleEn = model.TitleEn;
                item.Description = model.Description;
                item.DescriptionEn = model.DescriptionEn;
                item.Order = model.Order;
                item.IsActive = model.IsActive;
                item.SeoKeywords = model.SeoKeywords;
                item.SeoDescription = model.SeoDescription;

                if (imageFile != null && imageFile.Length > 0)
                {
                    if (!string.IsNullOrWhiteSpace(item.ImageUrl))
                    {
                        _imageService.DeleteImage(item.ImageUrl);
                    }
                    item.ImageUrl = await _imageService.UploadImageAsync(imageFile, "images/werepair");
                }

                await _context.SaveChangesAsync();
                InvalidateCache();
                TempData["SuccessMessage"] = $"We Repair item '{item.Title}' was successfully updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the item: " + ex.Message);
                return View("~/Views/Admin/WeRepair/Edit.cshtml", model);
            }
        }

        // POST: /admin/werepair/delete/{id}
        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.WeRepairs.FindAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "We Repair item not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(item.ImageUrl))
                {
                    _imageService.DeleteImage(item.ImageUrl);
                }

                _context.WeRepairs.Remove(item);
                await _context.SaveChangesAsync();
                InvalidateCache();

                TempData["SuccessMessage"] = $"We Repair item '{item.Title}' was successfully deleted.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the item: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
