using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Product
{
    public class ProductUpdateDto
    {
        [Required]
        public long Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public IFormFile? ImageFile { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int? SubCategoryId { get; set; }

        public bool IsActive { get; set; } = true;

        public string? SeoKeywords { get; set; }

        public string? SeoDescription { get; set; }

        [Required]
        [MaxLength(200)]
        public string Slug { get; set; } = string.Empty;

        public decimal BasePrice { get; set; }
    }
}
