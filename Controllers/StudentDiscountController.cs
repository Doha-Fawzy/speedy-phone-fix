using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    /// <summary>
    /// Handles requests for the Student Discount page.
    /// Supports both the new English URL (/student-discount) and the legacy Swedish URL (/studentrabatt).
    /// </summary>
    public class StudentDiscountController : Controller
    {
        private readonly IStudentDiscountService _studentDiscountService;

        /// <summary>
        /// Initializes a new instance of the <see cref="StudentDiscountController"/> class.
        /// </summary>
        /// <param name="studentDiscountService">The service for retrieving active student discounts.</param>
        /// <exception cref="ArgumentNullException">Thrown when studentDiscountService is null.</exception>
        public StudentDiscountController(IStudentDiscountService studentDiscountService)
        {
            _studentDiscountService = studentDiscountService
                ?? throw new ArgumentNullException(nameof(studentDiscountService));
        }

        /// <summary>
        /// Displays the student discount page with all active discount entries.
        /// Accessible via /student-discount (new) and /studentrabatt (legacy Swedish URL, 301 redirect).
        /// </summary>
        [HttpGet]
        [Route("student-discount")]
        [Route("studentrabatt")]
        public async Task<IActionResult> Index()
        {
            var discounts = await _studentDiscountService.GetActiveStudentDiscountsAsync();
            return View(discounts);
        }
    }
}
