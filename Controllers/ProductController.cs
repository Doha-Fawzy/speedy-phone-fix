using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetActiveProductsWithPricesAsync();
            return View(products);
        }

        [Route("Product/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            var product = await _productService.GetProductBySlugAsync(slug);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
