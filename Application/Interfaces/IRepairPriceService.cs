using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.RepairPrice;
using SPEEDYPHONEFIX.v2.Application.DTOs.RepairPrice;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface IRepairPriceService
    {
        // Public Storefront Methods
        Task<IEnumerable<RepairPriceListDto>> GetAllRepairPricesAsync();
        Task<IEnumerable<RepairPriceListDto>> GetRepairPricesByProductIdAsync(int productId);

        // Admin Operations
        Task<IEnumerable<RepairPriceAdminListDto>> GetAdminRepairPricesAsync(long? productId = null);
        Task<RepairPriceUpdateDto?> GetRepairPriceForEditAsync(long id);
        Task<long> CreateRepairPriceAdminAsync(RepairPriceCreateDto dto);
        Task<bool> UpdateRepairPriceAdminAsync(RepairPriceUpdateDto dto);
        Task<bool> DeleteRepairPriceAdminAsync(long id);
        Task<IEnumerable<(long Id, string Name, string CategoryName)>> GetProductsForDropdownAsync();
    }
}