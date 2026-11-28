using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class RepairPriceController : Controller
    {
        private readonly IRepairPriceService _repairPriceService;

        public RepairPriceController(IRepairPriceService repairPriceService)
        {
            _repairPriceService = repairPriceService;
        }

        [HttpGet]
        [Route("repair-prices")]
        public async Task<IActionResult> Index()
        {
            var prices = await _repairPriceService.GetAllRepairPricesAsync();
            return View(prices);
        }
    }
}