namespace SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Product
{
    public class ProductAdminListDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal Discount { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public int Order { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public int RepairPricesCount { get; set; }
    }
}
