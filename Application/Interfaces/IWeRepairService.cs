using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Home;
using SPEEDYPHONEFIX.v2.Application.DTOs.WeRepair;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface IWeRepairService
    {
        Task<IEnumerable<WeRepairListDto>> GetActiveWeRepairsAsync();
        Task<WeRepairDetailsViewModel?> GetDetailsBySlugAsync(string slug);
    }
}
