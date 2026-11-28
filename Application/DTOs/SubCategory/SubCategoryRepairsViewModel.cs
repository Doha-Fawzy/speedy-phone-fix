using System.Collections.Generic;
using SPEEDYPHONEFIX.v2.Application.DTOs.RepairPrice;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.SubCategory
{
    public class SubCategoryRepairsViewModel
    {
        public string SubCategoryName { get; set; } = string.Empty;
        public string SubCategorySlug { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public List<RepairPriceListDto> RepairPrices { get; set; } = new();
    }
}
