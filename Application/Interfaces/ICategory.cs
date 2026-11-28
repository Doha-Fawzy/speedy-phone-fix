using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Category;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface ICategory
    {
        Task<IEnumerable<CategoryListDto>> GetAllActiveCategoriesAsync();
        Task<CategoryDetailsViewModel?> GetCategoryDetailsWithProductsAndSubCategoriesAsync(string categorySlug);
    }
}
