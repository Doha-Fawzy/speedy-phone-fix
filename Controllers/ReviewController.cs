using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.DTOs.Review;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    /// <summary>
    /// Controller handling customer review submission and related storefront actions.
    /// </summary>
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService ?? throw new ArgumentNullException(nameof(reviewService));
        }

        [HttpGet]
        [Route("reviews")]
        public IActionResult Index()
        {
            return Redirect("/#reviews");
        }

        // Local review submission routes safely commented out while using external Trustmary widget:
        /*
        [HttpGet]
        [Route("reviews/write")]
        [Route("review/write")]
        public IActionResult Write()
        {
            var model = new CreateReviewDto { Rating = 5 };
            return View(model);
        }

        [HttpPost]
        [Route("reviews/write")]
        [Route("review/write")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Write(CreateReviewDto model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var success = await _reviewService.SubmitReviewAsync(model);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, "Unable to save your review at this time. Please try again.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Thank you! Your review has been submitted successfully.";
            return Redirect("/#reviews");
        }
        */
    }
}

