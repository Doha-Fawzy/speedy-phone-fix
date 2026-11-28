using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Product;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/products")]
    public class AdminProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ISubCategoryService _subCategoryService;

        public AdminProductsController(
            IProductService productService,
            ICategoryService categoryService,
            ISubCategoryService subCategoryService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
            _subCategoryService = subCategoryService ?? throw new ArgumentNullException(nameof(subCategoryService));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(
            [FromQuery] int page = 1,
            [FromQuery] string? search = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] int? subCategoryId = null)
        {
            int pageSize = 15;
            var (items, totalCount) = await _productService.GetAdminProductsPagedAsync(page, pageSize, search, categoryId, subCategoryId);

            ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                ViewBag.SubCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync(categoryId.Value);
            }
            else
            {
                ViewBag.SubCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync();
            }

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.Search = search;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SelectedSubCategoryId = subCategoryId;

            return View("~/Views/Admin/Products/Index.cshtml", items);
        }

        [HttpGet("create")]
        public async Task<IActionResult> Create([FromQuery] int? categoryId = null)
        {
            ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
            ViewBag.SubCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync(categoryId);

            var dto = new ProductAdminCreateDto
            {
                CategoryId = categoryId ?? 0
            };
            return View("~/Views/Admin/Products/Create.cshtml", dto);
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductAdminCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
                ViewBag.SubCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync(dto.CategoryId);
                return View("~/Views/Admin/Products/Create.cshtml", dto);
            }

            try
            {
                await _productService.CreateProductAdminAsync(dto);
                TempData["SuccessMessage"] = $"Product '{dto.Name}' was successfully created.";
                return RedirectToAction(nameof(Index), new { categoryId = dto.CategoryId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
                ViewBag.SubCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync(dto.CategoryId);
                return View("~/Views/Admin/Products/Create.cshtml", dto);
            }
        }

        [HttpGet("edit/{id:long}")]
        public async Task<IActionResult> Edit(long id)
        {
            var product = await _productService.GetProductForEditAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
            ViewBag.SubCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync(product.CategoryId);

            return View("~/Views/Admin/Products/Edit.cshtml", product);
        }

        [HttpPost("edit/{id:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, ProductAdminUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
                ViewBag.SubCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync(dto.CategoryId);
                return View("~/Views/Admin/Products/Edit.cshtml", dto);
            }

            try
            {
                bool updated = await _productService.UpdateProductAdminAsync(dto);
                if (!updated)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = $"Product '{dto.Name}' was successfully updated.";
                return RedirectToAction(nameof(Index), new { categoryId = dto.CategoryId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Categories = await _categoryService.GetAllAdminCategoriesAsync();
                ViewBag.SubCategories = await _subCategoryService.GetAllAdminSubCategoriesAsync(dto.CategoryId);
                return View("~/Views/Admin/Products/Edit.cshtml", dto);
            }
        }

        [HttpPost("delete/{id:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                bool deleted = await _productService.DeleteProductAdminAsync(id);
                if (deleted)
                {
                    TempData["SuccessMessage"] = "Product was successfully deleted.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Product not found.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the product.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Helper JSON endpoint for dynamic cascading dropdown
        [HttpGet("subcategories-by-category/{categoryId:int}")]
        public async Task<IActionResult> GetSubCategoriesByCategory(int categoryId)
        {
            var list = await _subCategoryService.GetAllAdminSubCategoriesAsync(categoryId);
            return Json(list);
        }
    }
}
