using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.RepairPrice
{
    public class RepairPriceCreateDto
    {
        [Required(ErrorMessage = "Please select a product")]
        [Range(1, long.MaxValue, ErrorMessage = "Please select a valid product")]
        [Display(Name = "Product")]
        public long ProductId { get; set; }

        [Required(ErrorMessage = "Service title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        [Display(Name = "Service Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0, 100000, ErrorMessage = "Price must be between 0 and 100,000")]
        [Display(Name = "Price (kr)")]
        public decimal Price { get; set; }

        [Range(0, 100000, ErrorMessage = "Discount must be between 0 and 100,000")]
        [Display(Name = "Discount / Old Price (kr)")]
        public decimal? Discount { get; set; } = 0;

        [Display(Name = "Brief Description")]
        public string? Brief { get; set; }

        [StringLength(200)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Image File")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Out Of Stock")]
        public bool OutOfStock { get; set; } = false;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Display Order")]
        public int Order { get; set; } = 0;
    }
}
