using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Seo;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/seo")]
    public class AdminSeoController : Controller
    {
        private readonly ISeoService _seoService;

        public AdminSeoController(ISeoService seoService)
        {
            _seoService = seoService ?? throw new ArgumentNullException(nameof(seoService));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var records = await _seoService.GetAllRecordsAsync();
            return View("~/Views/Admin/Seo/Index.cshtml", records);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View("~/Views/Admin/Seo/Create.cshtml", new SeoRecordUpsertDto());
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SeoRecordUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.SectionName))
            {
                ModelState.AddModelError("SectionName", "Section name is required.");
            }
            else if (await _seoService.SectionExistsAsync(dto.SectionName))
            {
                ModelState.AddModelError("SectionName", $"SEO metadata for section '{dto.SectionName}' already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Seo/Create.cshtml", dto);
            }

            try
            {
                await _seoService.CreateAsync(dto);
                TempData["SuccessMessage"] = $"SEO metadata for section '{dto.SectionName}' was successfully created.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("~/Views/Admin/Seo/Create.cshtml", dto);
            }
        }

        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _seoService.GetByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }

            var dto = new SeoRecordUpsertDto
            {
                Id = record.Id,
                SectionName = record.SectionName,
                TitleSv = record.TitleSv,
                DescriptionSv = record.DescriptionSv,
                KeywordsSv = record.KeywordsSv,
                TitleEn = record.TitleEn,
                DescriptionEn = record.DescriptionEn,
                KeywordsEn = record.KeywordsEn
            };

            return View("~/Views/Admin/Seo/Edit.cshtml", dto);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SeoRecordUpsertDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(dto.SectionName))
            {
                ModelState.AddModelError("SectionName", "Section name is required.");
            }
            else if (await _seoService.SectionExistsAsync(dto.SectionName, id))
            {
                ModelState.AddModelError("SectionName", $"SEO metadata for section '{dto.SectionName}' already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Seo/Edit.cshtml", dto);
            }

            try
            {
                bool updated = await _seoService.UpdateAsync(id, dto);
                if (!updated)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = $"SEO metadata for section '{dto.SectionName}' was successfully updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("~/Views/Admin/Seo/Edit.cshtml", dto);
            }
        }

        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _seoService.GetByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }

            return View("~/Views/Admin/Seo/Delete.cshtml", record);
        }

        [HttpPost("delete/{id:int}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                bool deleted = await _seoService.DeleteAsync(id);
                if (deleted)
                {
                    TempData["SuccessMessage"] = "SEO section record was successfully deleted.";
                }
                else
                {
                    TempData["ErrorMessage"] = "SEO section record not found.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the SEO section record.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
