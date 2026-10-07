using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string ActiveProductsCacheKey = "ActiveProducts_CacheKey";

        public ProductService(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IEnumerable<Product>> GetActiveProductsWithPricesAsync()
        {
            var products = await _cache.GetOrCreateAsync(ActiveProductsCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(10));
                entry.SetSlidingExpiration(TimeSpan.FromMinutes(5));

                return await _context.Products
                    .Include(p => p.RepairPrices)
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.Order)
                    .AsNoTracking()
                    .ToListAsync();
            });

            return products ?? Enumerable.Empty<Product>();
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
                    .ThenInclude(sc => sc.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }
    }
}