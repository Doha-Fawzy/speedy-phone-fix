using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class ServicesController : Controller
    {
        private readonly IServiceService _serviceService;

        public ServicesController(IServiceService serviceService)
        {
            _serviceService = serviceService ?? throw new ArgumentNullException(nameof(serviceService));
        }

        [HttpGet]
        [Route("services")]
        [Route("services/index")]
        public IActionResult Index() => Redirect("/#services");

        [HttpGet]
        [Route("services/{slug}")]
        [Route("service/{slug}")]
        [Route("Services/Details/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            var viewModel = await _serviceService.GetServiceDetailsAsync(slug);

            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }
    }
}

