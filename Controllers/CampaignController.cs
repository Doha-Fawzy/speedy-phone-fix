using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SPEEDYPHONEFIX.v2.Application.Interfaces;

namespace SPEEDYPHONEFIX.v2.Controllers
{
    public class CampaignController : Controller
    {
        private readonly ICampaignService _campaignService;

        public CampaignController(ICampaignService campaignService)
        {
            _campaignService = campaignService ?? throw new ArgumentNullException(nameof(campaignService));
        }

        [HttpGet]
        [Route("campaigns", Name = "Campaigns")]
        public async Task<IActionResult> Index()
        {
            var campaigns = await _campaignService.GetActiveCampaignsAsync();
            return View(campaigns);
        }
    }
}
