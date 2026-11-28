using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Application.Services;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategory _categoryService;

        public CategoryController(ICategory categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [Route("categories")]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllActiveCategoriesAsync();
            return View(categories);
        }

        [HttpGet]
        [Route("categories/{slug}")]
        [Route("category/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            var viewModel = await _categoryService.GetCategoryDetailsWithProductsAndSubCategoriesAsync(slug);

            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}
