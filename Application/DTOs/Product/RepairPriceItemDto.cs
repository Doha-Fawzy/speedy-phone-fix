namespace SPEEDYPHONEFIX.v2.Application.DTOs.Product
{
    public class RepairPriceItemDto
    {
        public long Id { get; set; }
        public string? Title { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public bool OutOfStock { get; set; }
    }
}
