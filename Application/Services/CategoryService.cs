using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.Common;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Category;
using SPEEDYPHONEFIX.v2.Application.DTOs.Category;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IImageService _imageService;
        private const string CategoriesCacheKey = "ActiveCategories_CacheKey";

        public CategoryService(ApplicationDbContext context, IMemoryCache cache, IImageService imageService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
        }

        // Public website catalog retrieval
        public async Task<IEnumerable<CategoryListDto>> GetAllActiveCategoriesAsync()
        {
            var categories = await _cache.GetOrCreateAsync(CategoriesCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(15));
                entry.SetSlidingExpiration(TimeSpan.FromMinutes(5));

                return await _context.Categories
                    .AsNoTracking()
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Order)
                    .Select(c => new CategoryListDto
                    {
                        Id = c.Id,
                        Name = c.Name ?? string.Empty,
                        Slug = c.Slug ?? string.Empty,
                        IconUrl = c.ImageUrl,
                        SubCategoriesCount = c.SubCategories.Count(sc => sc.IsActive)
                    })
                    .ToListAsync();
            });

            return categories ?? Enumerable.Empty<CategoryListDto>();
        }

        public async Task<CategoryDetailsViewModel?> GetCategoryDetailsWithProductsAndSubCategoriesAsync(string categorySlug)
        {
            if (string.IsNullOrWhiteSpace(categorySlug))
                return null;

            var slug = categorySlug.Trim().ToLowerInvariant();

            var category = await _context.Categories
                .AsNoTracking()
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                    .ThenInclude(p => p.SubCategory)
                .FirstOrDefaultAsync(c => c.IsActive && c.Slug.ToLower() == slug);

            if (category == null)
                return null;

            return new CategoryDetailsViewModel
            {
                CategoryId = category.Id,
                CategoryName = category.Name ?? string.Empty,
                CategorySlug = category.Slug,
                CategoryDescription = category.Description,
                CategoryImageUrl = category.ImageUrl,
                Subcategories = category.SubCategories
                    .Where(sc => sc.IsActive)
                    .OrderBy(sc => sc.Order)
                    .ThenBy(sc => sc.Name)
                    .Select(sc => new CategorySubCategoryFilterDto
                    {
                        Id = sc.Id,
                        Name = sc.Name ?? string.Empty,
                        Slug = sc.Slug,
                        IconUrl = sc.ImageUrl,
                        Order = sc.Order
                    }).ToList(),
                Products = category.Products
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.AddedDate)
                    .ThenByDescending(p => p.Id)
                    .Select(p => new CategoryProductItemDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Slug = p.Slug,
                        ImageUrl = p.ImageUrl,
                        BasePrice = p.BasePrice,
                        Discount = p.Discount,
                        SubcategoryId = p.SubCategoryId,
                        SubCategoryName = p.SubCategory != null ? p.SubCategory.Name : null,
                        Order = p.Order
                    }).ToList()
            };
        }

        // Admin CRUD methods
        public async Task<IEnumerable<CategoryAdminListDto>> GetAllAdminCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Order)
                .ThenBy(c => c.Name)
                .Select(c => new CategoryAdminListDto
                {
                    Id = c.Id,
                    Name = c.Name ?? string.Empty,
                    Slug = c.Slug ?? string.Empty,
                    ImageUrl = c.ImageUrl,
                    IsActive = c.IsActive,
                    Order = c.Order,
                    SubCategoriesCount = c.SubCategories.Count(),
                    ProductsCount = c.Products.Count()
                })
                .ToListAsync();
        }

        public async Task<CategoryUpdateDto?> GetCategoryForEditAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return null;

            return new CategoryUpdateDto
            {
                Id = category.Id,
                Name = category.Name ?? string.Empty,
                Slug = category.Slug,
                Description = category.Description,
                ExistingImageUrl = category.ImageUrl,
                IsActive = category.IsActive,
                Order = category.Order,
                SeoKeywords = category.SeoKeywords,
                SeoDescription = category.SeoDescription
            };
        }

        public async Task<int> CreateCategoryAsync(CategoryCreateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            string slug = !string.IsNullOrWhiteSpace(dto.Slug)
                ? SlugHelper.GenerateSlug(dto.Slug)
                : SlugHelper.GenerateSlug(dto.Name);

            // Ensure unique slug
            if (await _context.Categories.AnyAsync(c => c.Slug == slug))
            {
                slug = $"{slug}-{DateTime.UtcNow.Ticks % 10000}";
            }

            string? imageUrl = null;
            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                imageUrl = await _imageService.UploadImageAsync(dto.ImageFile, "uploads/categories");
            }

            var category = new Category
            {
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

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            _cache.Remove(CategoriesCacheKey);
            return category.Id;
        }

        public async Task<bool> UpdateCategoryAsync(CategoryUpdateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var category = await _context.Categories.FindAsync(dto.Id);
            if (category == null) return false;

            string slug = !string.IsNullOrWhiteSpace(dto.Slug)
                ? SlugHelper.GenerateSlug(dto.Slug)
                : SlugHelper.GenerateSlug(dto.Name);

            // Check if slug changed and is taken by another record
            if (category.Slug != slug && await _context.Categories.AnyAsync(c => c.Id != dto.Id && c.Slug == slug))
            {
                slug = $"{slug}-{DateTime.UtcNow.Ticks % 10000}";
            }

            string? oldImageUrl = category.ImageUrl;
            string? newImageUrl = null;

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                newImageUrl = await _imageService.UploadImageAsync(dto.ImageFile, "uploads/categories");
                category.ImageUrl = newImageUrl;
            }

            category.Name = dto.Name.Trim();
            category.Slug = slug;
            category.Description = dto.Description;
            category.IsActive = dto.IsActive;
            category.Order = dto.Order;
            category.SeoKeywords = dto.SeoKeywords;
            category.SeoDescription = dto.SeoDescription;

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(newImageUrl) && !string.IsNullOrEmpty(oldImageUrl))
            {
                _imageService.DeleteImage(oldImageUrl);
            }

            _cache.Remove(CategoriesCacheKey);
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return false;

            // Prevent deletion if child subcategories or products exist
            if (category.SubCategories.Any() || category.Products.Any())
            {
                throw new InvalidOperationException("Cannot delete category with associated subcategories or products.");
            }

            string? imageUrl = category.ImageUrl;
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(imageUrl))
            {
                _imageService.DeleteImage(imageUrl);
            }

            _cache.Remove(CategoriesCacheKey);
            return true;
        }
    }
}