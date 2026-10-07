using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetActiveProductsWithPricesAsync()
        {
            return await _context.Products
                .Include(p => p.RepairPrices)
                .Where(p => p.IsActive)
                .OrderBy(p => p.Order)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Product?> GetProductBySlugAsync(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return null;
            }

            return await _context.Products
                .Include(p => p.RepairPrices)
                .Include(p => p.SubCategory)
                    .ThenInclude(sc => sc.Category) // تم إضافة هذا السطر لجلب الفئة الرئيسية بنجاح
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }
    }
}