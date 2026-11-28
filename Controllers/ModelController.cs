using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class ModelController : Controller
    {
        private readonly IProductService _productService;

        public ModelController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        [Route("models/{subCategorySlug}/repairs")]
        public async Task<IActionResult> Repairs(string subCategorySlug)
        {
            if (string.IsNullOrWhiteSpace(subCategorySlug))
            {
                return NotFound();
            }

            var model = await _productService.GetRepairsBySubCategorySlugAsync(subCategorySlug);

            if (model == null)
            {
                return NotFound();
            }

            ViewBag.SubCategorySlug = model.SubCategorySlug;
            ViewBag.SubCategoryName = model.SubCategoryName;
            ViewBag.CategorySlug = model.CategorySlug;
            ViewBag.CategoryName = model.CategoryName;

            return View(model);
        }
    }
}
