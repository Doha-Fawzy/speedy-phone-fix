using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Application.Services;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class SubCategoryController : Controller
    {
        private readonly ISubCategory _subCategoryService;

        public SubCategoryController(ISubCategory subCategoryService)
        {
            _subCategoryService = subCategoryService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        [Route("categories/{categorySlug}/subcategories")]
        public async Task<IActionResult> SubCategories(string categorySlug)
        {
            var subCategories = await _subCategoryService.GetSubCategoriesByCategorySlugAsync(categorySlug);

            // تمرير الـ slug للـ ViewBag لاستخدامه في العرض أو العودة للخلف إن أردت
            ViewBag.CategorySlug = categorySlug;

            return View(subCategories);
        }
    }
}