using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Category
{
    public class CategoryCreateDto
    {
        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(50, ErrorMessage = "Category Name cannot exceed 50 characters")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Slug { get; set; }

        public IFormFile? ImageFile { get; set; }

        public bool IsActive { get; set; } = true;

        public int Order { get; set; } = 0;

        public string? SeoKeywords { get; set; }

        public string? SeoDescription { get; set; }
    }
}
