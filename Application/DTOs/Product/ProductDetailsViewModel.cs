using System.Collections.Generic;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Product
{
    public class ProductDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductName => Name;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? BriefDescription { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public bool OutOfStock { get; set; }
        public string SubCategoryName { get; set; } = string.Empty;
        public string SubCategorySlug { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public long? SelectedRepairId { get; set; }
        public string? SelectedRepairTitle { get; set; }
        public bool HasExplicitRepairSelection { get; set; }
        public List<RepairOptionDto> AvailableRepairs { get; set; } = new();
        public List<string> Features { get; set; } = new()
        {
            "Original Quality Parts",
            "12 Months Warranty",
            "Fast 30-Minute Service"
        };
    }
}
