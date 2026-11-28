using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Product;
using SPEEDYPHONEFIX.v2.Application.DTOs.Public;
using SPEEDYPHONEFIX.v2.Application.DTOs.SubCategory;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
   
    public interface IProductService
    {
        
        /// Retrieves all active products with their associated repair prices.
        /// Results are cached for performance optimization.
      
        Task<IEnumerable<Product>> GetActiveProductsWithPricesAsync();

        /// <summary>
        /// Retrieves a specific product by its URL slug, including related categories and sub-categories.
        /// </summary>
        /// <param name="slug">The URL-friendly identifier of the product.</param>
        /// <returns>The product details or null if not found.</returns>
        Task<Product?> GetProductBySlugAsync(string slug);

        /// <summary>
        /// Creates a new product with optional image file upload.
        /// If an image file is provided, it will be uploaded to wwwroot/images/products
        /// and the relative URL will be stored in the Product entity.
        /// </summary>
        /// <param name="dto">The product data and optional image file.</param>
        /// <returns>The newly created product entity with auto-generated ID and image URL (if provided).</returns>
        /// <exception cref="ArgumentException">Thrown when required fields (name, slug) are null or empty.</exception>
        /// <exception cref="InvalidOperationException">Thrown when image upload fails.</exception>
        Task<Product> CreateProductAsync(ProductCreateDto dto);

        /// <summary>
        /// Updates an existing product with optional image replacement.
        /// If a new image file is provided, the old image (if any) will be deleted
        /// and replaced with the new one.
        /// </summary>
        /// <param name="dto">The product data and optional replacement image file.</param>
        /// <returns>The updated product entity with new image URL (if image was updated).</returns>
        /// <exception cref="InvalidOperationException">Thrown when product is not found or update fails.</exception>
        Task<Product> UpdateProductAsync(ProductUpdateDto dto);

        /// <summary>
        /// Retrieves all repair prices and category navigation info for a specific sub-category (device model) by its slug.
        /// </summary>
        /// <param name="subCategorySlug">The slug of the sub-category/model.</param>
        /// <returns>A SubCategoryRepairsViewModel containing model details, category breadcrumbs, and repair price list, or null if not found.</returns>
        Task<SubCategoryRepairsViewModel?> GetRepairsBySubCategorySlugAsync(string subCategorySlug);

        /// <summary>
        /// Retrieves product details and guarantee features by product URL slug and optional repair ID.
        /// </summary>
        /// <param name="productSlug">The URL slug of the product.</param>
        /// <param name="repairId">Optional specific repair price ID selected by customer.</param>
        /// <returns>The ProductDetailsViewModel or null if not found.</returns>
        Task<ProductDetailsViewModel?> GetProductDetailsBySlugAsync(string productSlug, long? repairId = null);

        // --- Admin Catalog Operations ---
        Task<(IEnumerable<SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Product.ProductAdminListDto> Items, int TotalCount)> GetAdminProductsPagedAsync(int pageIndex, int pageSize, string? search, int? categoryId, int? subCategoryId);
        Task<SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Product.ProductAdminUpdateDto?> GetProductForEditAsync(long id);
        Task<long> CreateProductAdminAsync(SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Product.ProductAdminCreateDto dto);
        Task<bool> UpdateProductAdminAsync(SPEEDYPHONEFIX.v2.Application.DTOs.Catalog.Product.ProductAdminUpdateDto dto);
        Task<bool> DeleteProductAdminAsync(long id);

        /// <summary>
        /// Performs real-time search for products and categories.
        /// </summary>
        Task<List<ProductSearchDto>> SearchLiveAsync(string query, string lang);
    }
}
