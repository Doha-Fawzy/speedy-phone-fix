namespace SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.SubCategory
{
    public class SubCategoryAdminListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public int Order { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int ProductsCount { get; set; }
    }
}
