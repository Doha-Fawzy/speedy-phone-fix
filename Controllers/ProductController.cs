using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Product;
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

        [HttpGet]
        [Route("Product")]
        [Route("Product/Index")]
        [Route("products")]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetActiveProductsWithPricesAsync();
            return View(products);
        }

        [HttpGet]
        [Route("Product/Create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new ProductCreateDto());
        }

        [HttpPost]
        [Route("Product/Create")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _productService.CreateProductAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "An unexpected error occurred while creating the product.");
            }

            return View(dto);
        }

        [HttpGet]
        [Route("products/{slug}")]
        [Route("Product/{slug}")]
        [Route("product/details/{slug}")]
        public async Task<IActionResult> Details(string slug, [FromQuery] long? repairId)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            var viewModel = await _productService.GetProductDetailsBySlugAsync(slug, repairId);

            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}