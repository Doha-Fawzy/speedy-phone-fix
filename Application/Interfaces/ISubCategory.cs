using SPEEDYPHONEFIX.v2.Application.DTOs.SubCategory;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface ISubCategory
    {
        Task<IEnumerable<SubCategoryListDto>> GetSubCategoriesByCategorySlugAsync(string categorySlug); // 🚀 دالة جديدة

    }
}
