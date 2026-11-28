using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Home;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Models;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategory _categoryService;
        private readonly IServiceService _serviceService;
        private readonly IWeRepairService _weRepairService;
        private readonly IReviewService _reviewService;

        public HomeController(
            ICategory categoryService,
            IServiceService serviceService,
            IWeRepairService weRepairService,
            IReviewService reviewService)
        {
            _categoryService = categoryService ?? throw new ArgumentNullException(nameof(categoryService));
            _serviceService = serviceService ?? throw new ArgumentNullException(nameof(serviceService));
            _weRepairService = weRepairService ?? throw new ArgumentNullException(nameof(weRepairService));
            _reviewService = reviewService ?? throw new ArgumentNullException(nameof(reviewService));
        }

        public async Task<IActionResult> Index()
        {
            // Local review queries safely commented out while using external Trustmary widget:
            // var summary = await _reviewService.GetReviewSummaryAsync();

            var viewModel = new HomeViewModel
            {
                Categories = await _categoryService.GetAllActiveCategoriesAsync(),
                Services = await _serviceService.GetActiveServicesAsync(),
                WeRepairs = await _weRepairService.GetActiveWeRepairsAsync(),
                // Reviews = await _reviewService.GetApprovedReviewsAsync(),
                // AverageRating = summary.AverageRating,
                // TotalReviewsCount = summary.TotalCount
            };

            return View(viewModel);
        }

        [HttpGet]
        [Route("privacy")]
        public IActionResult Privacy([FromQuery] string lang = "sv")
        {
            ViewData["CurrentLang"] = lang.ToLower() == "en" ? "en" : "sv";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
