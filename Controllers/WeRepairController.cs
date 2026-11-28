using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class WeRepairController : Controller
    {
        private readonly IWeRepairService _weRepairService;

        public WeRepairController(IWeRepairService weRepairService)
        {
            _weRepairService = weRepairService ?? throw new ArgumentNullException(nameof(weRepairService));
        }

        [HttpGet]
        [Route("we-repair/{slug}")]
        [Route("werepair/{slug}")]
        [Route("WeRepair/Details/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            var viewModel = await _weRepairService.GetDetailsBySlugAsync(slug);

            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}

