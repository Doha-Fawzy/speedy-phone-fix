namespace SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.RepairPrice
{
    public class RepairPriceAdminListDto
    {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Brief { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public bool OutOfStock { get; set; }
        public bool IsActive { get; set; }
        public int Order { get; set; }
        public string? ImageUrl { get; set; }
    }
}
