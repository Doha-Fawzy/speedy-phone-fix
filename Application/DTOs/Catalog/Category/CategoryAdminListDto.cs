namespace SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Category
{
    public class CategoryAdminListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public int Order { get; set; }
        public int SubCategoriesCount { get; set; }
        public int ProductsCount { get; set; }
    }
}
