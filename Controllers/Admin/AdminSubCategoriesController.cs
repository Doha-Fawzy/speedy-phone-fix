using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.SubCategory;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/subcategories")]
    public class AdminSubCategoriesController : Controller
    {
        private readonly ISubCategoryService _subCategoryService;
        private readonly ICategoryService _categoryService;

        public AdminSubCategoriesController(
            ISubCategoryService subCategoryService,
            ICategoryService categoryService)
        {
            _subCategoryService = subCategoryService ?? throw new ArgumentNullException(nameof(subCategoryService));
            _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index([FromQuery] int? categoryId = null)
        {
            ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
            ViewBag.SelectedCategoryId = categoryId;

            var subCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync(categoryId);
            return View("~/Views/Admin/SubCategories/Index.cshtml", subCategories);
        }

        [HttpGet("create")]
        public async Task<IActionResult> Create([FromQuery] int? categoryId = null)
        {
            ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
            var dto = new SubCategoryCreateDto
            {
                CategoryId = categoryId ?? 0
            };
            return View("~/Views/Admin/SubCategories/Create.cshtml", dto);
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubCategoryCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
                return View("~/Views/Admin/SubCategories/Create.cshtml", dto);
            }

            try
            {
                await _subCategoryService.CreateSubCategoryAsync(dto);
                TempData["SuccessMessage"] = $"Subcategory '{dto.Name}' was successfully created.";
                return RedirectToAction(nameof(Index), new { categoryId = dto.CategoryId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
                return View("~/Views/Admin/SubCategories/Create.cshtml", dto);
            }
        }

        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var subCategory = await _subCategoryService.GetSubCategoryForEditAsync(id);
            if (subCategory == null)
            {
                return NotFound();
            }

            ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
            return View("~/Views/Admin/SubCategories/Edit.cshtml", subCategory);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SubCategoryUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
                return View("~/Views/Admin/SubCategories/Edit.cshtml", dto);
            }

            try
            {
                bool updated = await _subCategoryService.UpdateSubCategoryAsync(dto);
                if (!updated)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = $"Subcategory '{dto.Name}' was successfully updated.";
                return RedirectToAction(nameof(Index), new { categoryId = dto.CategoryId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
                return View("~/Views/Admin/SubCategories/Edit.cshtml", dto);
            }
        }

        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool deleted = await _subCategoryService.DeleteSubCategoryAsync(id);
                if (deleted)
                {
                    TempData["SuccessMessage"] = "Subcategory was successfully deleted.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Subcategory not found.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the subcategory.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
