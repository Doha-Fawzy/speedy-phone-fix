using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SPEEDYPHONEFIX.v2.Application.DTOs.Booking;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class ContactController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ContactController> _logger;

        public ContactController(
            IBookingService bookingService,
            IConfiguration configuration,
            ILogger<ContactController> logger)
        {
            _bookingService = bookingService ?? throw new ArgumentNullException(nameof(bookingService));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet]
        [Route("contact-us", Name = "ContactUs")]
        [Route("contact")]
        public IActionResult Index()
        {
            var model = new BookingViewModel
            {
                Subject = "General Inquiry / Contact Us"
            };
            return View(model);
        }

        [HttpPost]
        [Route("contact-us")]
        [Route("contact")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(BookingViewModel model)
        {
            // 1. Intercept reCAPTCHA v2 token from the submitted form
            string encodedResponse = Request.Form["g-recaptcha-response"]!;

            // 2. Validate token against Google reCAPTCHA API
            bool isCaptchaValid = await ValidateReCaptchaAsync(encodedResponse);
            if (!isCaptchaValid)
            {
                ModelState.AddModelError(string.Empty, "Please verify that you are not a robot.");
                return View(model);
            }

            // 3. Model validation
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 4. Save message via BookingService to contacts_tbl
            bool isSuccess = await _bookingService.CreateBookingAsync(model);
            if (isSuccess)
            {
                TempData["SuccessMessage"] = "Ditt meddelande har skickats framgångsrikt!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Det uppstod ett fel vid sparandet. Vänligen kontakta oss direkt på telefon.");
            return View(model);
        }

        private async Task<bool> ValidateReCaptchaAsync(string responseToken)
        {
            if (string.IsNullOrEmpty(responseToken)) return false;
            
            // Retrieve secret key dynamically from configuration (appsettings.json / appsettings.Development.json)
            string secretKey = _configuration["ReCaptcha:SecretKey"] ?? "";
            if (string.IsNullOrEmpty(secretKey))
            {
                _logger.LogError("ReCaptcha:SecretKey configuration is missing.");
                return false;
            }

            try
            {
                using var client = new HttpClient();
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("secret", secretKey),
                    new KeyValuePair<string, string>("response", responseToken)
                });

                var response = await client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = System.Text.Json.JsonDocument.Parse(jsonString);
                    if (doc.RootElement.TryGetProperty("success", out var successProperty))
                    {
                        return successProperty.GetBoolean();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "reCAPTCHA verification request failed.");
            }

            return false;
        }
    }
}

