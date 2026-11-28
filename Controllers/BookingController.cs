using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SPEEDYPHONEFIX.v2.Application.Common;
using SPEEDYPHONEFIX.v2.Application.DTOs.Booking;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class BookingController : Controller
    {
        private readonly IProductService _productService;
        private readonly IBookingService _bookingService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public BookingController(
            IProductService productService,
            IBookingService bookingService,
            IStringLocalizer<SharedResource> localizer)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _bookingService = bookingService ?? throw new ArgumentNullException(nameof(bookingService));
            _localizer = localizer ?? throw new ArgumentNullException(nameof(localizer));
        }

        [HttpGet]
        [Route("booking")]
        [Route("booking/{productSlug}")]
        public async Task<IActionResult> Index(string? productSlug, [FromQuery] long? repairId)
        {
            bool isEnglish = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(productSlug))
            {
                var generalModel = new BookingViewModel
                {
                    Subject = isEnglish ? "General Inquiry / Contact Us" : "Allmän förfrågan / Kontakta oss"
                };
                return View(generalModel);
            }

            var product = await _productService.GetProductDetailsBySlugAsync(productSlug, repairId);

            if (product == null)
            {
                return NotFound();
            }

            string localizedRepairTitle = !string.IsNullOrWhiteSpace(product.SelectedRepairTitle)
                ? RepairLocalizationHelper.LocalizeRepairTitle(product.SelectedRepairTitle, _localizer)
                : string.Empty;

            string repairPrefix = isEnglish ? "Repair:" : "Reparation:";
            string subject = !string.IsNullOrWhiteSpace(localizedRepairTitle)
                ? $"{repairPrefix} {localizedRepairTitle} - {product.Name}"
                : $"{repairPrefix} {product.Name}";

            if (subject.Length > 50)
            {
                subject = subject[..50];
            }

            var viewModel = new BookingViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductPrice = product.Price,
                ProductSlug = product.Slug,
                SubCategoryName = product.SubCategoryName,
                CategorySlug = product.CategorySlug,
                CategoryName = product.CategoryName,
                RepairPriceId = product.SelectedRepairId,
                RepairServiceTitle = !string.IsNullOrWhiteSpace(localizedRepairTitle) ? localizedRepairTitle : product.SelectedRepairTitle,
                Subject = subject
            };

            return View(viewModel);
        }

        [HttpPost]
        [Route("booking/submit")]
        public async Task<IActionResult> Submit([FromBody] BookingViewModel model)
        {
            if (model == null)
            {
                return Json(new { success = false, message = "Ogiltig information skickades." });
            }

            // Defensively ensure Subject does not exceed 50 characters (con_subject limit)
            if (!string.IsNullOrWhiteSpace(model.Subject) && model.Subject.Length > 50)
            {
                model.Subject = model.Subject[..50];
                ModelState.Remove(nameof(BookingViewModel.Subject));
            }

            // For general inquiries (ProductId is null), clear any accidental product-related validation errors
            if (model.ProductId == null)
            {
                ModelState.Remove(nameof(BookingViewModel.ProductId));
                ModelState.Remove(nameof(BookingViewModel.ProductName));
                ModelState.Remove(nameof(BookingViewModel.ProductSlug));
                ModelState.Remove(nameof(BookingViewModel.ProductPrice));
                ModelState.Remove(nameof(BookingViewModel.SubCategoryName));
                ModelState.Remove(nameof(BookingViewModel.CategorySlug));
                ModelState.Remove(nameof(BookingViewModel.CategoryName));
                ModelState.Remove(nameof(BookingViewModel.RepairPriceId));
                ModelState.Remove(nameof(BookingViewModel.RepairServiceTitle));
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                );

                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Vänligen kontrollera obligatoriska fält.";

                return Json(new { 
                    success = false, 
                    message = firstError,
                    errors = errors 
                });
            }

            bool isSuccess = await _bookingService.CreateBookingAsync(model);

            if (isSuccess)
            {
                var successMsg = model.ProductId.HasValue || !string.IsNullOrWhiteSpace(model.ProductName)
                    ? "Din bokning har registrerats framgångsrikt!"
                    : "Ditt meddelande har skickats framgångsrikt!";

                return Json(new { success = true, message = successMsg });
            }

            return Json(new { success = false, message = "Det uppstod ett fel vid sparandet. Vänligen ring oss direkt på +46 (0)46 260 90 05." });
        }
    }
}
