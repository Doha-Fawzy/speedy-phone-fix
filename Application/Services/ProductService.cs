using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.DTOs.Product;
using SPEEDYPHONEFIX.v2.Application.DTOs.Public;
using SPEEDYPHONEFIX.v2.Application.DTOs.RepairPrice;
using SPEEDYPHONEFIX.v2.Application.DTOs.SubCategory;
using SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Product;
using SPEEDYPHONEFIX.v2.Application.Common;

using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    /// <summary>
    /// Provides business logic for product management including retrieval and creation with image handling.
    /// Implements caching for frequently accessed active products.
    /// </summary>
   
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IImageService _imageService;
        private const string ActiveProductsCacheKey = "ActiveProducts_CacheKey";

        /// <summary>
        /// Initializes a new instance of the ProductService class.
        /// </summary>
        /// <param name="context">The database context for product data access.</param>
        /// <param name="cache">The memory cache for performance optimization.</param>
        /// <param name="imageService">The image service for handling file uploads and deletions.</param>
        /// <exception cref="ArgumentNullException">Thrown when context, cache, or imageService is null.</exception>
        public ProductService(
            ApplicationDbContext context,
            IMemoryCache cache,
            IImageService imageService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _imageService = imageService ?? throw new ArgumentNullException(nameof(imageService));
        }

        /// <summary>
        /// Retrieves all active products with their repair prices from cache or database.
        /// </summary>
        public async Task<IEnumerable<Product>> GetActiveProductsWithPricesAsync()
        {
            var products = await _cache.GetOrCreateAsync(ActiveProductsCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(10));
                entry.SetSlidingExpiration(TimeSpan.FromMinutes(5));

                return await _context.Products
                    .Include(p => p.RepairPrices)
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.AddedDate)
                    .ThenByDescending(p => p.Id)
                    .AsNoTracking()
                    .ToListAsync();
            });

            return products ?? Enumerable.Empty<Product>();
        }

        /// <summary>
        /// Retrieves a specific product by its slug with full navigation properties.
        /// </summary>
        public async Task<Product?> GetProductBySlugAsync(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return null;
            }

            return await _context.Products
                .Include(p => p.RepairPrices)
                .Include(p => p.SubCategory!)
                    .ThenInclude(sc => sc.Category!)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }

        /// <summary>
        /// Creates a new product with optional image file upload.
        /// </summary>
        public async Task<Product> CreateProductAsync(ProductCreateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Product name is required.", nameof(dto.Name));

            if (string.IsNullOrWhiteSpace(dto.Slug))
                throw new ArgumentException("Product slug is required.", nameof(dto.Slug));

            // Create new product entity
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Slug = dto.Slug,
                BasePrice = dto.BasePrice,
                CategoryId = dto.CategoryId,
                SubCategoryId = dto.SubCategoryId,
                IsActive = dto.IsActive,
                SeoKeywords = dto.SeoKeywords,
                SeoDescription = dto.SeoDescription,
                AddedDate = DateTime.UtcNow
            };

            // Handle image upload if provided
            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                try
                {
                    string? imageUrl = await _imageService.UploadImageAsync(dto.ImageFile, "images/products");
                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        product.ImageUrl = imageUrl;
                    }
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "Failed to upload product image. Transaction rolled back.", ex);
                }
            }

            // Add and save to database
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Invalidate active products cache
            _cache.Remove(ActiveProductsCacheKey);

            return product;
        }

        /// <summary>
        /// Updates an existing product with optional image replacement.
        /// </summary>
        public async Task<Product> UpdateProductAsync(ProductUpdateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Product name is required.", nameof(dto.Name));

            if (string.IsNullOrWhiteSpace(dto.Slug))
                throw new ArgumentException("Product slug is required.", nameof(dto.Slug));

            // Retrieve existing product
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == dto.Id);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {dto.Id} not found.");

            // Store old image URL for potential cleanup
            string? oldImageUrl = product.ImageUrl;

            // Update basic properties
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Slug = dto.Slug;
            product.BasePrice = dto.BasePrice;
            product.CategoryId = dto.CategoryId;
            product.SubCategoryId = dto.SubCategoryId;
            product.IsActive = dto.IsActive;
            product.SeoKeywords = dto.SeoKeywords;
            product.SeoDescription = dto.SeoDescription;

            // Handle image replacement if new file provided
            string? newImageUrl = null;
            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                try
                {
                    newImageUrl = await _imageService.UploadImageAsync(dto.ImageFile, "images/products");
                    if (!string.IsNullOrEmpty(newImageUrl))
                    {
                        product.ImageUrl = newImageUrl;
                    }
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "Failed to upload new product image. Update cancelled.", ex);
                }
            }

            // Save changes
            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            // Delete old image only after the database update succeeds.
            if (!string.IsNullOrEmpty(newImageUrl) &&
                !string.IsNullOrEmpty(oldImageUrl) &&
                !string.Equals(oldImageUrl, newImageUrl, StringComparison.OrdinalIgnoreCase))
            {
                _imageService.DeleteImage(oldImageUrl);
            }

            // Invalidate active products cache
            _cache.Remove(ActiveProductsCacheKey);

            return product;
        }

        /// <summary>
        /// Retrieves all repair prices and breadcrumb metadata for a specific sub-category (device model) by slug.
        /// </summary>
        public async Task<SubCategoryRepairsViewModel?> GetRepairsBySubCategorySlugAsync(string subCategorySlug)
        {
            if (string.IsNullOrWhiteSpace(subCategorySlug))
            {
                return null;
            }

            var trimmedSlug = subCategorySlug.Trim();

            // Find SubCategory by slug with related Category and Products + RepairPrices
            var subCategory = await _context.SubCategories
                .AsNoTracking()
                .Include(sc => sc.Category)
                .Include(sc => sc.Products)
                    .ThenInclude(p => p.RepairPrices)
                .FirstOrDefaultAsync(sc => sc.IsActive && sc.Slug == trimmedSlug);

            // Case-insensitive fallback
            if (subCategory == null)
            {
                subCategory = await _context.SubCategories
                    .AsNoTracking()
                    .Include(sc => sc.Category)
                    .Include(sc => sc.Products)
                        .ThenInclude(p => p.RepairPrices)
                    .FirstOrDefaultAsync(sc => sc.IsActive && sc.Slug.ToLower() == trimmedSlug.ToLower());
            }

            if (subCategory == null)
            {
                return null;
            }

            var activeProducts = subCategory.Products
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.AddedDate)
                .ThenByDescending(p => p.Id)
                .ToList();

            var repairPriceDtos = new List<RepairPriceListDto>();

            foreach (var product in activeProducts)
            {
                var activeRepairs = product.RepairPrices
                    .Where(rp => rp.IsActive)
                    .OrderBy(rp => rp.Order)
                    .ToList();

                if (activeRepairs.Any())
                {
                    foreach (var rp in activeRepairs)
                    {
                        repairPriceDtos.Add(new RepairPriceListDto
                        {
                            Id = rp.Id,
                            Title = !string.IsNullOrWhiteSpace(rp.Title) ? rp.Title : product.Name,
                            Price = rp.Price,
                            Discount = rp.Discount,
                            OutOfStock = rp.OutOfStock,
                            ImageUrl = !string.IsNullOrWhiteSpace(rp.ImageUrl) ? rp.ImageUrl : product.ImageUrl,
                            ProductName = product.Name,
                            ProductSlug = product.Slug
                        });
                    }
                }
                else if (product.BasePrice > 0)
                {
                    // Fallback when a product is defined as a repair part/service directly
                    repairPriceDtos.Add(new RepairPriceListDto
                    {
                        Id = product.Id,
                        Title = product.Name,
                        Price = product.BasePrice,
                        Discount = product.Discount,
                        OutOfStock = false,
                        ImageUrl = product.ImageUrl,
                        ProductName = product.Name,
                        ProductSlug = product.Slug
                    });
                }
            }

            return new SubCategoryRepairsViewModel
            {
                SubCategoryName = subCategory.Name ?? string.Empty,
                SubCategorySlug = subCategory.Slug,
                CategorySlug = subCategory.Category?.Slug ?? string.Empty,
                CategoryName = subCategory.Category?.Name ?? string.Empty,
                RepairPrices = repairPriceDtos
            };
        }

        /// <summary>
        /// Retrieves detailed information and guarantee features for a product by slug.
        /// </summary>
        public async Task<ProductDetailsViewModel?> GetProductDetailsBySlugAsync(string productSlug, long? repairId = null)
        {
            if (string.IsNullOrWhiteSpace(productSlug))
            {
                return null;
            }

            var trimmedSlug = productSlug.Trim();

            // Query product with Category, SubCategory, and RepairPrices
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.SubCategory!)
                    .ThenInclude(sc => sc.Category!)
                .Include(p => p.RepairPrices)
                .FirstOrDefaultAsync(p => p.IsActive && p.Slug == trimmedSlug);

            // Case-insensitive fallback
            if (product == null)
            {
                product = await _context.Products
                    .AsNoTracking()
                    .Include(p => p.Category)
                    .Include(p => p.SubCategory!)
                        .ThenInclude(sc => sc.Category!)
                    .Include(p => p.RepairPrices)
                    .FirstOrDefaultAsync(p => p.IsActive && p.Slug.ToLower() == trimmedSlug.ToLower());
            }

            // Numeric ID fallback if slug lookup failed or parameter is numeric
            if (product == null && long.TryParse(trimmedSlug, out long productId))
            {
                product = await _context.Products
                    .AsNoTracking()
                    .Include(p => p.Category)
                    .Include(p => p.SubCategory!)
                        .ThenInclude(sc => sc.Category!)
                    .Include(p => p.RepairPrices)
                    .FirstOrDefaultAsync(p => p.IsActive && p.Id == productId);
            }

            if (product == null)
            {
                return null;
            }

            // Check for explicit repair selection
            bool hasExplicitRepairSelection = false;
            RepairPrice? activeRepair = null;
            if (repairId.HasValue && repairId.Value > 0)
            {
                activeRepair = product.RepairPrices.FirstOrDefault(rp => rp.Id == repairId.Value && rp.IsActive);
                hasExplicitRepairSelection = activeRepair != null;
            }

            // Map all active repair prices into AvailableRepairs with smart ordering:
            // Generic inquiry items (containing "övriga frågor" case-insensitively) pushed to the end.
            var availableRepairs = product.RepairPrices
                .Where(rp => rp.IsActive)
                .Select(rp => new RepairOptionDto
                {
                    Id = rp.Id,
                    Title = !string.IsNullOrWhiteSpace(rp.Title) ? rp.Title : product.Name,
                    BriefDescription = rp.Brief,
                    Price = rp.Price,
                    Discount = rp.Discount,
                    OutOfStock = rp.OutOfStock,
                    ImageUrl = !string.IsNullOrWhiteSpace(rp.ImageUrl) ? rp.ImageUrl : product.ImageUrl,
                    Order = rp.Order
                })
                .OrderBy(r => IsGenericInquiry(r.Title) ? 1 : 0)
                .ThenBy(r => r.Order)
                .ThenBy(r => r.Id)
                .ToList();

            decimal price = activeRepair != null 
                ? activeRepair.Price 
                : (product.BasePrice > 0 ? product.BasePrice : 0);

            bool outOfStock = activeRepair != null ? activeRepair.OutOfStock : false;

            string? selectedBriefDescription = activeRepair?.Brief;
            string? description = !string.IsNullOrWhiteSpace(selectedBriefDescription)
                ? selectedBriefDescription
                : product.Description;

            return new ProductDetailsViewModel
            {
                Id = (int)product.Id,
                Name = product.Name,
                Slug = product.Slug,
                Description = description,
                BriefDescription = selectedBriefDescription,
                ImageUrl = !string.IsNullOrEmpty(product.ImageUrl) ? product.ImageUrl : activeRepair?.ImageUrl,
                Price = price,
                OutOfStock = outOfStock,
                SelectedRepairId = activeRepair?.Id,
                SelectedRepairTitle = activeRepair?.Title,
                HasExplicitRepairSelection = hasExplicitRepairSelection,
                AvailableRepairs = availableRepairs,
                SubCategoryName = product.SubCategory?.Name ?? string.Empty,
                SubCategorySlug = product.SubCategory?.Slug ?? string.Empty,
                CategorySlug = product.SubCategory?.Category?.Slug ?? product.Category?.Slug ?? string.Empty,
                CategoryName = product.SubCategory?.Category?.Name ?? product.Category?.Name ?? string.Empty,
                Features = new List<string>
                {
                    "Original Quality Parts",
                    "12 Months Warranty",
                    "Fast 30-Minute Service"
                }
            };
        }

        private static bool IsGenericInquiry(string? title)
        {
            if (string.IsNullOrWhiteSpace(title)) return false;
            var t = title.Trim().ToLowerInvariant();
            return t.Contains("övriga frågor") || t.Contains("ovriga fragor") || t.Contains("övriga fragor") || t.Contains("ovriga frågor") || t.Contains("övrigt") || t.Contains("ovrigt");
        }

        // --- Admin Catalog CRUD Methods ---
        public async Task<(IEnumerable<ProductAdminListDto> Items, int TotalCount)> GetAdminProductsPagedAsync(
            int pageIndex, int pageSize, string? search, int? categoryId, int? subCategoryId)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.SubCategory)
                .Include(p => p.RepairPrices)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(term) || p.Slug.ToLower().Contains(term));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (subCategoryId.HasValue && subCategoryId.Value > 0)
            {
                query = query.Where(p => p.SubCategoryId == subCategoryId.Value);
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.AddedDate)
                .ThenByDescending(p => p.Id)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductAdminListDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    BasePrice = p.BasePrice,
                    Discount = p.Discount,
                    ImageUrl = p.ImageUrl,
                    IsActive = p.IsActive,
                    Order = p.Order,
                    CategoryName = p.Category != null ? (p.Category.Name ?? string.Empty) : "None",
                    SubCategoryName = p.SubCategory != null ? (p.SubCategory.Name ?? string.Empty) : "None",
                    RepairPricesCount = p.RepairPrices.Count()
                })
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<ProductAdminUpdateDto?> GetProductForEditAsync(long id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            return new ProductAdminUpdateDto
            {
                Id = product.Id,
                Name = product.Name,
                Slug = product.Slug,
                BasePrice = product.BasePrice,
                Discount = product.Discount,
                Description = product.Description,
                CategoryId = product.CategoryId ?? 0,
                SubCategoryId = product.SubCategoryId,
                ExistingImageUrl = product.ImageUrl,
                IsActive = product.IsActive,
                Order = product.Order,
                SeoKeywords = product.SeoKeywords,
                SeoDescription = product.SeoDescription
            };
        }

        public async Task<long> CreateProductAdminAsync(ProductAdminCreateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            string slug = !string.IsNullOrWhiteSpace(dto.Slug)
                ? SlugHelper.GenerateSlug(dto.Slug)
                : SlugHelper.GenerateSlug(dto.Name);

            if (await _context.Products.AnyAsync(p => p.Slug == slug))
            {
                slug = $"{slug}-{DateTime.UtcNow.Ticks % 10000}";
            }

            string? imageUrl = null;
            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                imageUrl = await _imageService.UploadImageAsync(dto.ImageFile, "uploads/products");
            }

            var product = new Product
            {
                Name = dto.Name.Trim(),
                Slug = slug,
                BasePrice = dto.BasePrice,
                Discount = dto.Discount,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                SubCategoryId = dto.SubCategoryId > 0 ? dto.SubCategoryId : null,
                ImageUrl = imageUrl,
                IsActive = dto.IsActive,
                Order = dto.Order,
                SeoKeywords = dto.SeoKeywords,
                SeoDescription = dto.SeoDescription,
                AddedDate = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _cache.Remove(ActiveProductsCacheKey);
            return product.Id;
        }

        public async Task<bool> UpdateProductAdminAsync(ProductAdminUpdateDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var product = await _context.Products.FindAsync(dto.Id);
            if (product == null) return false;

            string slug = !string.IsNullOrWhiteSpace(dto.Slug)
                ? SlugHelper.GenerateSlug(dto.Slug)
                : SlugHelper.GenerateSlug(dto.Name);

            if (product.Slug != slug && await _context.Products.AnyAsync(p => p.Id != dto.Id && p.Slug == slug))
            {
                slug = $"{slug}-{DateTime.UtcNow.Ticks % 10000}";
            }

            string? oldImageUrl = product.ImageUrl;
            string? newImageUrl = null;

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                newImageUrl = await _imageService.UploadImageAsync(dto.ImageFile, "uploads/products");
                product.ImageUrl = newImageUrl;
            }

            product.Name = dto.Name.Trim();
            product.Slug = slug;
            product.BasePrice = dto.BasePrice;
            product.Discount = dto.Discount;
            product.Description = dto.Description;
            product.CategoryId = dto.CategoryId;
            product.SubCategoryId = dto.SubCategoryId > 0 ? dto.SubCategoryId : null;
            product.IsActive = dto.IsActive;
            product.Order = dto.Order;
            product.SeoKeywords = dto.SeoKeywords;
            product.SeoDescription = dto.SeoDescription;

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(newImageUrl) && !string.IsNullOrEmpty(oldImageUrl))
            {
                _imageService.DeleteImage(oldImageUrl);
            }

            _cache.Remove(ActiveProductsCacheKey);
            return true;
        }

        public async Task<bool> DeleteProductAdminAsync(long id)
        {
            var product = await _context.Products
                .Include(p => p.RepairPrices)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return false;

            if (product.RepairPrices.Any())
            {
                throw new InvalidOperationException("Cannot delete product that has associated repair price records.");
            }

            string? imageUrl = product.ImageUrl;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(imageUrl))
            {
                _imageService.DeleteImage(imageUrl);
            }

            _cache.Remove(ActiveProductsCacheKey);
            return true;
        }

        public async Task<List<ProductSearchDto>> SearchLiveAsync(string query, string lang)
        {
            if (string.IsNullOrWhiteSpace(query)) return new List<ProductSearchDto>();

            var q = query.ToLower().Trim();
            return await _context.Products.AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.IsActive && (p.Name.ToLower().Contains(q) || (p.Category != null && p.Category.Name != null && p.Category.Name.ToLower().Contains(q))))
                .OrderByDescending(p => p.AddedDate)
                .ThenByDescending(p => p.Id)
                .Take(5)
                .Select(p => new ProductSearchDto
                {
                    Id = p.Id,
                    NameSv = p.Name,
                    NameEn = p.Name,
                    CategoryName = p.Category != null ? (p.Category.Name ?? string.Empty) : string.Empty,
                    Url = !string.IsNullOrEmpty(p.Slug) ? $"/products/{p.Slug}" : $"/products/{p.Id}"
                })
                .ToListAsync();
        }
    }
}
