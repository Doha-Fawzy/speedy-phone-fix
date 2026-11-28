using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Category;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface ICategoryService : ICategory
    {
        Task<IEnumerable<CategoryAdminListDto>> GetAllAdminCategoriesAsync();
        Task<CategoryUpdateDto?> GetCategoryForEditAsync(int id);
        Task<int> CreateCategoryAsync(CategoryCreateDto dto);
        Task<bool> UpdateCategoryAsync(CategoryUpdateDto dto);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
