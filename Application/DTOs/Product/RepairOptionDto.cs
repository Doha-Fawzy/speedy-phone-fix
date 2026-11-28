namespace SPEEDYPHONEFIX.v2.Application.DTOs.Product
{
    /// <summary>
    /// Represents an individual selectable repair service option for a product model.
    /// </summary>
    public class RepairOptionDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? BriefDescription { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public bool OutOfStock { get; set; }
        public string? ImageUrl { get; set; }
        public int Order { get; set; }
    }
}

