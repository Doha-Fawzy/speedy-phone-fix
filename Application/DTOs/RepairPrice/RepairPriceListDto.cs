namespace SPEEDYPHONEFIX.v2.Application.DTOs.RepairPrice
{
    public class RepairPriceListDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Discount { get; set; }
        public bool OutOfStock { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSlug { get; set; } = string.Empty;
    }
}
