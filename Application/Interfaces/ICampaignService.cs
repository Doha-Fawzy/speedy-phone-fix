using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Campaign;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    /// <summary>
    /// Provides contract methods for querying promotional and discounted repair campaigns.
    /// </summary>
    public interface ICampaignService
    {
        /// <summary>
        /// Retrieves all active repair campaigns with calculated discount percentages.
        /// Results are cached for high-performance delivery.
        /// </summary>
        Task<IEnumerable<CampaignItemDto>> GetActiveCampaignsAsync();
    }
}
