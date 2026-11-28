using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers.Api
{
    [Route("api/search")]
    [ApiController]
    public class SearchApiController : ControllerBase
    {
        private readonly IProductService _productService;

        public SearchApiController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("live")]
        public async Task<IActionResult> LiveSearch([FromQuery] string q, [FromQuery] string lang = "sv")
        {
            var results = await _productService.SearchLiveAsync(q, lang);
            return Ok(results);
        }
    }
}
