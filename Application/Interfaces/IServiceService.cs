using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Home;
using SPEEDYPHONEFIX.v2.Application.DTOs.Service;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface IServiceService
    {
        Task<IEnumerable<ServiceListDto>> GetActiveServicesAsync();
        Task<ServiceDetailsViewModel?> GetServiceDetailsAsync(string slugOrId);
    }
}
