using Microsoft.AspNetCore.Mvc;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class BusinessController : Controller
    {
        [Route("about-us")]
        public IActionResult AboutUs() => View();

        [Route("franchise")]
        public IActionResult Franchise() => View();

        [Route("faqs")]
        public IActionResult Faqs() => View();

        [Route("corporate-education")]
        public IActionResult Corporate() => View();
    }
}
