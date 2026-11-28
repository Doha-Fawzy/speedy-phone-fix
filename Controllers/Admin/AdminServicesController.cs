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
    [Route("admin/services")]
    public class AdminServicesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "ActiveServices_CacheKey";

        public AdminServicesController(ApplicationDbContext context, IImageService imageService, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        private void InvalidateCache()
        {
            _cache.Remove(CacheKey);
        }

        // GET: /admin/services
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var services = await _context.Services
                .AsNoTracking()
                .OrderBy(s => s.Order)
                .ThenByDescending(s => s.CreationDate)
                .ToListAsync();

            return View("~/Views/Admin/Services/Index.cshtml", services);
        }

        // GET: /admin/services/create
        [HttpGet("create")]
        public IActionResult Create()
        {
            var model = new Service
            {
                IsActive = true,
                Order = 0
            };
            return View("~/Views/Admin/Services/Create.cshtml", model);
        }

        // POST: /admin/services/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service service, IFormFile? imageFile)
        {
            var sanitizer = new HtmlSanitizer();
            service.Description = !string.IsNullOrWhiteSpace(service.Description) 
                ? sanitizer.Sanitize(service.Description) 
                : null;
            service.DescriptionEn = !string.IsNullOrWhiteSpace(service.DescriptionEn) 
                ? sanitizer.Sanitize(service.DescriptionEn) 
                : null;

            if (string.IsNullOrWhiteSpace(service.Title))
            {
                ModelState.AddModelError(nameof(service.Title), "Swedish title is required.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Services/Create.cshtml", service);
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    service.ImageUrl = await _imageService.UploadImageAsync(imageFile, "images/services");
                }

                service.CreationDate = DateTime.UtcNow;
                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                InvalidateCache();

                TempData["SuccessMessage"] = $"Service '{service.Title}' was successfully created.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while creating the service: " + ex.Message);
                return View("~/Views/Admin/Services/Create.cshtml", service);
            }
        }

        // GET: /admin/services/edit/{id}
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                TempData["ErrorMessage"] = "Service not found.";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Admin/Services/Edit.cshtml", service);
        }

        // POST: /admin/services/edit/{id}
        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Service model, IFormFile? imageFile)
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
                return View("~/Views/Admin/Services/Edit.cshtml", model);
            }

            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                TempData["ErrorMessage"] = "Service not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                service.Title = model.Title;
                service.TitleEn = model.TitleEn;
                service.Description = model.Description;
                service.DescriptionEn = model.DescriptionEn;
                service.Order = model.Order;
                service.IsActive = model.IsActive;
                service.SeoKeywords = model.SeoKeywords;
                service.SeoDescription = model.SeoDescription;

                if (imageFile != null && imageFile.Length > 0)
                {
                    if (!string.IsNullOrWhiteSpace(service.ImageUrl))
                    {
                        _imageService.DeleteImage(service.ImageUrl);
                    }
                    service.ImageUrl = await _imageService.UploadImageAsync(imageFile, "images/services");
                }

                await _context.SaveChangesAsync();
                InvalidateCache();
                TempData["SuccessMessage"] = $"Service '{service.Title}' was successfully updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating the service: " + ex.Message);
                return View("~/Views/Admin/Services/Edit.cshtml", model);
            }
        }

        // POST: /admin/services/delete/{id}
        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                TempData["ErrorMessage"] = "Service not found.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(service.ImageUrl))
                {
                    _imageService.DeleteImage(service.ImageUrl);
                }

                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
                InvalidateCache();

                TempData["SuccessMessage"] = $"Service '{service.Title}' was successfully deleted.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the service: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
