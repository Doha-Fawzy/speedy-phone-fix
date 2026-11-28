namespace SPEEDYPHONEFIX.v2.Application.DTOs.Campaign
{
    /// <summary>
    /// Represents a discounted repair service campaign item displayed on the campaigns page.
    /// </summary>
    public class CampaignItemDto
    {
        public long ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSlug { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string RepairServiceTitle { get; set; } = string.Empty;
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int DiscountPercentage { get; set; }
    }
}
