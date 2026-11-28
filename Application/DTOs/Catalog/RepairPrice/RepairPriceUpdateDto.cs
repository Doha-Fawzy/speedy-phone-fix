using System.ComponentModel.DataAnnotations;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.RepairPrice
{
    public class RepairPriceUpdateDto : RepairPriceCreateDto
    {
        [Required]
        public long Id { get; set; }
    }
}
