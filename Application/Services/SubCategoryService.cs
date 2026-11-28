using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.Common;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.SubCategory;
using SPEEDYPHONEFIX.v2.Application.DTOs.SubCategory;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class SubCategoryService : ISubCategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IImageService _imageService;

        public SubCategoryService(ApplicationDbContext context, IMemoryCache cache, IImageService imageService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
        }

        // Public website catalog retrieval
        public async Task<IEnumerable<SubCategoryListDto>> GetSubCategoriesByCategorySlugAsync(string categorySlug)
        {
            if (string.IsNullOrWhiteSpace(categorySlug))
                return Enumerable.Empty<SubCategoryListDto>();

            var subCategories = await _context.SubCategories
                .AsNoTracking()
                .Where(sc => sc.IsActive && sc.Category != null && sc.Category.Slug == categorySlug)
                .OrderBy(sc => sc.Order)
                .Select(sc => new SubCategoryListDto
                {
                    Id = sc.Id,
                    Name = sc.Name ?? string.Empty,
                    Slug = sc.Slug ?? string.Empty,
                    IconUrl = sc.ImageUrl
                })
                .ToListAsync();

            return subCategories ?? Enumerable.Empty<SubCategoryListDto>();
        }

        // Admin CRUD operations
        public async Task<IEnumerable<SubCategoryAdminListDto>> GetAllAdminSubCategoriesAsync(int? categoryId = null)
        {
            var query = _context.SubCategories
                .AsNoTracking()
                .Include(sc => sc.Category)
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(sc => sc.CategoryId == categoryId.Value);
            }

            return await query
                .OrderBy(sc => sc.CategoryId)
                .ThenBy(sc => sc.Order)
                .ThenBy(sc => sc.Name)
                .Select(sc => new SubCategoryAdminListDto
                {
                    Id = sc.Id,
                    Name = sc.Name ?? string.Empty,
                    Slug = sc.Slug ?? string.Empty,
                    ImageUrl = sc.ImageUrl,
                    IsActive = sc.IsActive,
                    Order = sc.Order,
                    CategoryId = sc.CategoryId,
                    CategoryName = sc.Category != null ? (sc.Category.Name ?? string.Empty) : "Unassigned",
                    ProductsCount = sc.Products.Count()
                })
                .ToListAsync();
        }

        public async Task<SubCategoryUpdateDto?> GetSubCategoryForEditAsync(int id)
        {
            var subCategory = await _context.SubCategories.FindAsync(id);
            if (subCategory == null) return null;

            return new SubCategoryUpdateDto
            {
                Id = subCategory.Id,
                CategoryId = subCategory.CategoryId ?? 0,
                Name = subCategory.Name ?? string.Empty,
                Slug = subCategory.Slug,
                Description = subCategory.Description,
                ExistingImageUrl = subCategory.ImageUrl,
                IsActive = subCategory.IsActive,
                Order = subCategory.Order,
                SeoKeywords = subCategory.SeoKeywords,
                SeoDescription = subCategory.SeoDescription
            };
        }

        public async Task<int> CreateSubCategoryAsync(SubCategoryCreateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            string slug = !string.IsNullOrWhiteSpace(dto.Slug)
                ? SlugHelper.GenerateSlug(dto.Slug)
                : SlugHelper.GenerateSlug(dto.Name);

            // Ensure unique slug
            if (await _context.SubCategories.AnyAsync(sc => sc.Slug == slug))
            {
                slug = $"{slug}-{DateTime.UtcNow.Ticks % 10000}";
            }

            string? imageUrl = null;
            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                imageUrl = await _imageService.UploadImageAsync(dto.ImageFile, "uploads/subcategories");
            }

            var subCategory = new SubCategory
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name.Trim(),
                Slug = slug,
                Description = dto.Description,
                ImageUrl = imageUrl,
                IsActive = dto.IsActive,
                Order = dto.Order,
                SeoKeywords = dto.SeoKeywords,
                SeoDescription = dto.SeoDescription,
                AddedDate = DateTime.UtcNow
            };

            _context.SubCategories.Add(subCategory);
            await _context.SaveChangesAsync();

            return subCategory.Id;
        }

        public async Task<bool> UpdateSubCategoryAsync(SubCategoryUpdateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var subCategory = await _context.SubCategories.FindAsync(dto.Id);
            if (subCategory == null) return false;

            string slug = !string.IsNullOrWhiteSpace(dto.Slug)
                ? SlugHelper.GenerateSlug(dto.Slug)
                : SlugHelper.GenerateSlug(dto.Name);

            if (subCategory.Slug != slug && await _context.SubCategories.AnyAsync(sc => sc.Id != dto.Id && sc.Slug == slug))
            {
                slug = $"{slug}-{DateTime.UtcNow.Ticks % 10000}";
            }

            string? oldImageUrl = subCategory.ImageUrl;
            string? newImageUrl = null;

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                newImageUrl = await _imageService.UploadImageAsync(dto.ImageFile, "uploads/subcategories");
                subCategory.ImageUrl = newImageUrl;
            }

            subCategory.CategoryId = dto.CategoryId;
            subCategory.Name = dto.Name.Trim();
            subCategory.Slug = slug;
            subCategory.Description = dto.Description;
            subCategory.IsActive = dto.IsActive;
            subCategory.Order = dto.Order;
            subCategory.SeoKeywords = dto.SeoKeywords;
            subCategory.SeoDescription = dto.SeoDescription;

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(newImageUrl) && !string.IsNullOrEmpty(oldImageUrl))
            {
                _imageService.DeleteImage(oldImageUrl);
            }

            return true;
        }

        public async Task<bool> DeleteSubCategoryAsync(int id)
        {
            var subCategory = await _context.SubCategories
                .Include(sc => sc.Products)
                .FirstOrDefaultAsync(sc => sc.Id == id);

            if (subCategory == null) return false;

            if (subCategory.Products.Any())
            {
                throw new InvalidOperationException("Cannot delete subcategory that has assigned products.");
            }

            string? imageUrl = subCategory.ImageUrl;
            _context.SubCategories.Remove(subCategory);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(imageUrl))
            {
                _imageService.DeleteImage(imageUrl);
            }

            return true;
        }
    }
}
