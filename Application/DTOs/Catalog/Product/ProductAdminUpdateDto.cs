using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Product
{
    public class ProductAdminUpdateDto
    {
        [Required]
        public long Id { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(500, ErrorMessage = "Product Name cannot exceed 500 characters")]
        public string Name { get; set; } = string.Empty;

        public string? Slug { get; set; }

        [Range(0, 1000000, ErrorMessage = "Base Price must be non-negative")]
        public decimal BasePrice { get; set; }

        public decimal Discount { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Please select a Category")]
        public int CategoryId { get; set; }

        public int? SubCategoryId { get; set; }

        public string? ExistingImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }

        public bool IsActive { get; set; } = true;

        public int Order { get; set; } = 0;

        public string? SeoKeywords { get; set; }

        public string? SeoDescription { get; set; }
    }
}
