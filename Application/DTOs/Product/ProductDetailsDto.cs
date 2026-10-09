using System.Collections.Generic;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Product
{
    public class ProductDetailsDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string? SeoKeywords { get; set; }
        public string? SeoDescription { get; set; }
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }
        public List<RepairPriceItemDto> RepairPrices { get; set; } = new();
    }
}
