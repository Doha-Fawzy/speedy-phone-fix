using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.DTOs.Product;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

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
                    .OrderBy(p => p.Order)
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
    }
}