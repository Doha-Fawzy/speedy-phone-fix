using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.SubCategory;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface ISubCategoryService : ISubCategory
    {
        Task<IEnumerable<SubCategoryAdminListDto>> GetAllAdminSubCategoriesAsync(int? categoryId = null);
        Task<SubCategoryUpdateDto?> GetSubCategoryForEditAsync(int id);
        Task<int> CreateSubCategoryAsync(SubCategoryCreateDto dto);
        Task<bool> UpdateSubCategoryAsync(SubCategoryUpdateDto dto);
        Task<bool> DeleteSubCategoryAsync(int id);
    }
}
