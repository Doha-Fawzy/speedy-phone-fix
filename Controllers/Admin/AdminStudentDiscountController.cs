using System;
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
    [Route("admin/student-discount")]
    [Route("admin/student-discounts")]
    public class AdminStudentDiscountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly IMemoryCache _cache;

        private const string CacheKey1 = "ActiveStudentDiscounts_CacheKey";
        private const string CacheKey2 = "StudentDiscounts_CacheKey";

        public AdminStudentDiscountController(
            ApplicationDbContext context,
            IImageService imageService,
            IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        private void InvalidateCache()
        {
            _cache.Remove(CacheKey1);
            _cache.Remove(CacheKey2);
        }

        // GET: /admin/student-discount
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var discounts = await _context.StudentDiscounts
                .AsNoTracking()
                .OrderBy(s => s.RabattOrder)
                .ThenByDescending(s => s.CreationDate)
                .ToListAsync();

            return View("~/Views/Admin/StudentDiscount/Index.cshtml", discounts);
        }

        // GET: /admin/student-discount/create
        [HttpGet("create")]
        public IActionResult Create()
        {
            var model = new StudentRabatt
            {
                IsActive = true,
                RabattOrder = 0,
                CreationDate = DateTime.UtcNow
            };
            return View("~/Views/Admin/StudentDiscount/Create.cshtml", model);
        }

        // POST: /admin/student-discount/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentRabatt model, IFormFile? imageFile)
        {
            // Sanitize rich HTML from both Quill.js editors with HtmlSanitizer
            var sanitizer = new HtmlSanitizer();
            model.ContentSv = sanitizer.Sanitize(model.ContentSv ?? string.Empty);
            model.ContentEn = !string.IsNullOrWhiteSpace(model.ContentEn) 
                ? sanitizer.Sanitize(model.ContentEn) 
                : null;

            if (string.IsNullOrWhiteSpace(model.ContentSv))
            {
                ModelState.AddModelError(nameof(model.ContentSv), "Swedish content is required.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/StudentDiscount/Create.cshtml", model);
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    model.Image = await _imageService.UploadImageAsync(imageFile, "images/studentdiscount");
                }

                model.CreationDate = DateTime.UtcNow;
                _context.StudentDiscounts.Add(model);
                await _context.SaveChangesAsync();

                InvalidateCache();

                TempData["SuccessMessage"] = "Student discount was created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error creating student discount: " + ex.Message);
                return View("~/Views/Admin/StudentDiscount/Create.cshtml", model);
            }
        }

        // GET: /admin/student-discount/edit/{id}
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.StudentDiscounts.FindAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Student discount record not found.";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Admin/StudentDiscount/Edit.cshtml", item);
        }

        // POST: /admin/student-discount/edit/{id}
        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentRabatt model, IFormFile? imageFile)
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
                : null;

            if (string.IsNullOrWhiteSpace(model.ContentSv))
            {
                ModelState.AddModelError(nameof(model.ContentSv), "Swedish content is required.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/StudentDiscount/Edit.cshtml", model);
            }

            try
            {
                var existing = await _context.StudentDiscounts.FindAsync(id);
                if (existing == null)
                {
                    TempData["ErrorMessage"] = "Student discount record not found.";
                    return RedirectToAction(nameof(Index));
                }

                if (imageFile != null && imageFile.Length > 0)
                {
                    if (!string.IsNullOrWhiteSpace(existing.Image))
                    {
                        _imageService.DeleteImage(existing.Image);
                    }
                    existing.Image = await _imageService.UploadImageAsync(imageFile, "images/studentdiscount");
                }

                existing.ContentSv = model.ContentSv;
                existing.ContentEn = model.ContentEn;
                existing.RabattOrder = model.RabattOrder;
                existing.IsActive = model.IsActive;

                await _context.SaveChangesAsync();

                InvalidateCache();

                TempData["SuccessMessage"] = "Student discount was updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error updating student discount: " + ex.Message);
                return View("~/Views/Admin/StudentDiscount/Edit.cshtml", model);
            }
        }

        // POST: /admin/student-discount/delete/{id}
        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.StudentDiscounts.FindAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Student discount record not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(item.Image))
                {
                    _imageService.DeleteImage(item.Image);
                }

                _context.StudentDiscounts.Remove(item);
                await _context.SaveChangesAsync();

                InvalidateCache();

                TempData["SuccessMessage"] = "Student discount was deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting student discount: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
