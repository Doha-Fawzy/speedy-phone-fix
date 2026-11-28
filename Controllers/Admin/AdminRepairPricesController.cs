using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.RepairPrice;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("admin/repair-prices")]
    public class AdminRepairPricesController : Controller
    {
        private readonly IRepairPriceService _repairPriceService;

        public AdminRepairPricesController(IRepairPriceService repairPriceService)
        {
            _repairPriceService = repairPriceService ?? throw new ArgumentNullException(nameof(repairPriceService));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index([FromQuery] long? productId = null)
        {
            var items = await _repairPriceService.GetAdminRepairPricesAsync(productId);
            ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();
            ViewBag.SelectedProductId = productId;

            return View("~/Views/Admin/RepairPrices/Index.cshtml", items);
        }

        [HttpGet("create")]
        public async Task<IActionResult> Create([FromQuery] long? productId = null)
        {
            ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();

            var dto = new RepairPriceCreateDto
            {
                ProductId = productId ?? 0,
                IsActive = true
            };

            return View("~/Views/Admin/RepairPrices/Create.cshtml", dto);
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RepairPriceCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();
                return View("~/Views/Admin/RepairPrices/Create.cshtml", dto);
            }

            if (dto.Discount.HasValue && dto.Discount.Value > 0 && (dto.Price - dto.Discount.Value) <= 0)
            {
                TempData["ErrorMessage"] = "Invalid entry: The Discount amount cannot be greater than or equal to the Original Price.";
                ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();
                return View("~/Views/Admin/RepairPrices/Create.cshtml", dto);
            }

            try
            {
                await _repairPriceService.CreateRepairPriceAdminAsync(dto);
                TempData["SuccessMessage"] = $"Repair service '{dto.Title}' was successfully created.";
                return RedirectToAction(nameof(Index), new { productId = dto.ProductId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();
                return View("~/Views/Admin/RepairPrices/Create.cshtml", dto);
            }
        }

        [HttpGet("edit/{id:long}")]
        public async Task<IActionResult> Edit(long id)
        {
            var dto = await _repairPriceService.GetRepairPriceForEditAsync(id);
            if (dto == null)
            {
                return NotFound();
            }

            ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();
            return View("~/Views/Admin/RepairPrices/Edit.cshtml", dto);
        }

        [HttpPost("edit/{id:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, RepairPriceUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();
                return View("~/Views/Admin/RepairPrices/Edit.cshtml", dto);
            }

            if (dto.Discount.HasValue && dto.Discount.Value > 0 && (dto.Price - dto.Discount.Value) <= 0)
            {
                TempData["ErrorMessage"] = "Invalid entry: The Discount amount cannot be greater than or equal to the Original Price.";
                ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();
                return View("~/Views/Admin/RepairPrices/Edit.cshtml", dto);
            }

            try
            {
                bool updated = await _repairPriceService.UpdateRepairPriceAdminAsync(dto);
                if (!updated)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] = $"Repair service '{dto.Title}' was successfully updated.";
                return RedirectToAction(nameof(Index), new { productId = dto.ProductId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Products = await _repairPriceService.GetProductsForDropdownAsync();
                return View("~/Views/Admin/RepairPrices/Edit.cshtml", dto);
            }
        }

        [HttpPost("delete/{id:long}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id, [FromForm] long? productId = null)
        {
            try
            {
                bool deleted = await _repairPriceService.DeleteRepairPriceAdminAsync(id);
                if (deleted)
                {
                    TempData["SuccessMessage"] = "Repair service was successfully deleted.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Repair service not found.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the repair service.";
            }

            return RedirectToAction(nameof(Index), new { productId });
        }
    }
}
