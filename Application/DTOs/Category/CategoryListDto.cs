namespace SPEEDYPHONEFIX.v2.Application.DTOs.Category
{
    public class CategoryListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? IconUrl { get; set; }
        public int SubCategoriesCount { get; set; }
    }
}
