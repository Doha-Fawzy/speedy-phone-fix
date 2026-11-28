using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Category;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/categories")]
    public class AdminCategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public AdminCategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAdminCategoriesAsync();
            return View("~/Views/Admin/Categories/Index.cshtml", categories);
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View("~/Views/Admin/Categories/Create.cshtml", new CategoryCreateDto());
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Categories/Create.cshtml", dto);
            }

            try
            {
                await _categoryService.CreateCategoryAsync(dto);
                TempData["SuccessMessage"] = $"Category '{dto.Name}' was successfully created.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("~/Views/Admin/Categories/Create.cshtml", dto);
            }
        }

        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryForEditAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            return View("~/Views/Admin/Categories/Edit.cshtml", category);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Categories/Edit.cshtml", dto);
            }

            try
            {
                bool updated = await _categoryService.UpdateCategoryAsync(dto);
                if (!updated)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = $"Category '{dto.Name}' was successfully updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("~/Views/Admin/Categories/Edit.cshtml", dto);
            }
        }

        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                bool deleted = await _categoryService.DeleteCategoryAsync(id);
                if (deleted)
                {
                    TempData["SuccessMessage"] = "Category was successfully deleted.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Category not found.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the category.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
