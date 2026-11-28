using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.RepairPrice;
using SPEEDYPHONEFIX.v2.Application.DTOs.RepairPrice;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class RepairPriceService : IRepairPriceService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IImageService _imageService;
        private const string RepairPricesCacheKey = "AllRepairPrices_CacheKey";

        public RepairPriceService(ApplicationDbContext context, IMemoryCache cache, IImageService imageService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
        }

        public async Task<IEnumerable<RepairPriceListDto>> GetAllRepairPricesAsync()
        {
            var prices = await _cache.GetOrCreateAsync(RepairPricesCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(15));
                entry.SetSlidingExpiration(TimeSpan.FromMinutes(5));

                return await _context.RepairPrices
                    .AsNoTracking()
                    .Include(rp => rp.Product)
                    .Select(rp => new RepairPriceListDto
                    {
                        Id = rp.Id,
                        Title = rp.Title ?? "Standard Repair",
                        Price = rp.Price,
                        Discount = rp.Discount,
                        OutOfStock = rp.OutOfStock,
                        ProductName = rp.Product != null ? rp.Product.Name : "N/A",
                        ProductSlug = rp.Product != null ? rp.Product.Slug : string.Empty
                    })
                    .ToListAsync();
            });

            return prices ?? Enumerable.Empty<RepairPriceListDto>();
        }

        public async Task<IEnumerable<RepairPriceListDto>> GetRepairPricesByProductIdAsync(int productId)
        {
            var repairPrices = await _context.RepairPrices
                .AsNoTracking()
                .Where(rp => rp.ProductId == productId)
                .Include(rp => rp.Product) // مهم جداً لجلب بيانات المنتج المرتبط
                .Select(rp => new RepairPriceListDto
                {
                    Id = rp.Id,
                    Title = rp.Title ?? "Standard Repair", // معالجة القيمة الفارغة
                    Price = rp.Price,
                    ImageUrl = rp.ImageUrl ?? string.Empty,
                    Discount = rp.Discount,
                    OutOfStock = rp.OutOfStock,
                    ProductName = rp.Product != null ? rp.Product.Name : "N/A", // حماية ضد الـ Null
                    ProductSlug = rp.Product != null ? rp.Product.Slug : string.Empty // حماية ضد الـ Null
                })
                .ToListAsync();

            return repairPrices ?? Enumerable.Empty<RepairPriceListDto>();
        }

        // ==========================================
        // Admin Catalog CRUD Operations
        // ==========================================

        public async Task<IEnumerable<RepairPriceAdminListDto>> GetAdminRepairPricesAsync(long? productId = null)
        {
            var query = _context.RepairPrices
                .AsNoTracking()
                .Include(rp => rp.Product)
                    .ThenInclude(p => p!.Category)
                .AsQueryable();

            if (productId.HasValue && productId.Value > 0)
            {
                query = query.Where(rp => rp.ProductId == productId.Value);
            }

            return await query
                .OrderBy(rp => rp.Product != null ? rp.Product.Name : "")
                .ThenBy(rp => rp.Order)
                .ThenBy(rp => rp.Price)
                .Select(rp => new RepairPriceAdminListDto
                {
                    Id = rp.Id,
                    ProductId = rp.ProductId ?? 0,
                    ProductName = rp.Product != null ? rp.Product.Name : "N/A",
                    CategoryName = (rp.Product != null && rp.Product.Category != null && rp.Product.Category.Name != null) ? rp.Product.Category.Name : "N/A",
                    Title = rp.Title ?? "Standard Repair",
                    Brief = rp.Brief,
                    Price = rp.Price,
                    Discount = rp.Discount,
                    OutOfStock = rp.OutOfStock,
                    IsActive = rp.IsActive,
                    Order = rp.Order,
                    ImageUrl = rp.ImageUrl
                })
                .ToListAsync();
        }

        public async Task<RepairPriceUpdateDto?> GetRepairPriceForEditAsync(long id)
        {
            var rp = await _context.RepairPrices
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (rp == null) return null;

            return new RepairPriceUpdateDto
            {
                Id = rp.Id,
                ProductId = rp.ProductId ?? 0,
                Title = rp.Title ?? string.Empty,
                Brief = rp.Brief,
                Price = rp.Price,
                Discount = rp.Discount,
                OutOfStock = rp.OutOfStock,
                IsActive = rp.IsActive,
                Order = rp.Order,
                ImageUrl = rp.ImageUrl
            };
        }

        public async Task<long> CreateRepairPriceAdminAsync(RepairPriceCreateDto dto)
        {
            string? imageUrl = dto.ImageUrl?.Trim();

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                string? uploadedUrl = await _imageService.UploadImageAsync(dto.ImageFile, "uploads/repair-prices");
                if (!string.IsNullOrEmpty(uploadedUrl))
                {
                    imageUrl = uploadedUrl;
                }
            }

            var entity = new RepairPrice
            {
                ProductId = dto.ProductId,
                Title = dto.Title.Trim(),
                Brief = dto.Brief?.Trim(),
                Price = dto.Price,
                Discount = dto.Discount ?? 0,
                OutOfStock = dto.OutOfStock,
                IsActive = dto.IsActive,
                Order = dto.Order,
                ImageUrl = imageUrl,
                CreationDate = DateTime.UtcNow
            };

            _context.RepairPrices.Add(entity);
            await _context.SaveChangesAsync();

            _cache.Remove(RepairPricesCacheKey);
            _cache.Remove("ActiveCampaigns_CacheKey");
            return entity.Id;
        }

        public async Task<bool> UpdateRepairPriceAdminAsync(RepairPriceUpdateDto dto)
        {
            var entity = await _context.RepairPrices.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (entity == null) return false;

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                string? oldImageUrl = entity.ImageUrl;
                string? uploadedUrl = await _imageService.UploadImageAsync(dto.ImageFile, "uploads/repair-prices");
                if (!string.IsNullOrEmpty(uploadedUrl))
                {
                    entity.ImageUrl = uploadedUrl;

                    if (!string.IsNullOrEmpty(oldImageUrl) && oldImageUrl.StartsWith("/uploads/repair-prices/"))
                    {
                        _imageService.DeleteImage(oldImageUrl);
                    }
                }
            }
            else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            {
                entity.ImageUrl = dto.ImageUrl.Trim();
            }

            entity.ProductId = dto.ProductId;
            entity.Title = dto.Title.Trim();
            entity.Brief = dto.Brief?.Trim();
            entity.Price = dto.Price;
            entity.Discount = dto.Discount ?? 0;
            entity.OutOfStock = dto.OutOfStock;
            entity.IsActive = dto.IsActive;
            entity.Order = dto.Order;

            await _context.SaveChangesAsync();

            _cache.Remove(RepairPricesCacheKey);
            _cache.Remove("ActiveCampaigns_CacheKey");
            return true;
        }

        public async Task<bool> DeleteRepairPriceAdminAsync(long id)
        {
            var entity = await _context.RepairPrices.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) return false;

            if (!string.IsNullOrEmpty(entity.ImageUrl) && entity.ImageUrl.StartsWith("/uploads/repair-prices/"))
            {
                _imageService.DeleteImage(entity.ImageUrl);
            }

            _context.RepairPrices.Remove(entity);
            await _context.SaveChangesAsync();

            _cache.Remove(RepairPricesCacheKey);
            _cache.Remove("ActiveCampaigns_CacheKey");
            return true;
        }

        public async Task<IEnumerable<(long Id, string Name, string CategoryName)>> GetProductsForDropdownAsync()
        {
            var list = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.Name)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    CategoryName = p.Category != null ? p.Category.Name : "General"
                })
                .ToListAsync();

            return list.Select(x => (x.Id, x.Name, x.CategoryName ?? "General"));
        }
    }
}