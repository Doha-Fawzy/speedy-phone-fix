using System.Collections.Generic;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Category
{
    public class CategoryDetailsViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public string? CategoryDescription { get; set; }
        public string? CategoryImageUrl { get; set; }

        public List<CategorySubCategoryFilterDto> Subcategories { get; set; } = new();
        public List<CategoryProductItemDto> Products { get; set; } = new();
    }

    public class CategorySubCategoryFilterDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? IconUrl { get; set; }
        public int Order { get; set; }
    }

    public class CategoryProductItemDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public decimal BasePrice { get; set; }
        public decimal Discount { get; set; }
        public int? SubcategoryId { get; set; }
        public int? SubCategoryId { get => SubcategoryId; set => SubcategoryId = value; }
        public string? SubCategoryName { get; set; }
        public int Order { get; set; }
    }
}

