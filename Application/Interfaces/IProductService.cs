using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetActiveProductsWithPricesAsync();
        Task<Product?> GetProductBySlugAsync(string slug);
    }
}
