using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.DTOs.StudentDiscount;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    /// <summary>
    /// Provides business logic for retrieving bilingual student discount data from the database.
    /// Discount content is stored as sanitized WYSIWYG HTML (cleaned via HtmlSanitizer),
    /// and cached in-memory for optimal performance.
    /// </summary>
    public class StudentDiscountService : IStudentDiscountService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string ActiveStudentDiscountsCacheKey = "ActiveStudentDiscounts_CacheKey";

        /// <summary>
        /// Initializes a new instance of the <see cref="StudentDiscountService"/> class.
        /// </summary>
        /// <param name="context">The database context for data access.</param>
        /// <param name="cache">The memory cache for performance optimization.</param>
        /// <exception cref="ArgumentNullException">Thrown when context or cache is null.</exception>
        public StudentDiscountService(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<StudentDiscountDto>> GetActiveStudentDiscountsAsync()
        {
            if (_cache.TryGetValue(ActiveStudentDiscountsCacheKey, out IEnumerable<StudentDiscountDto>? cached) && cached is not null)
                return cached;

            // 1. Fetch active discounts from database with bilingual content
            var list = await _context.StudentDiscounts
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.RabattOrder)
                .ThenBy(s => s.Id)
                .Select(s => new StudentDiscountDto
                {
                    Id        = s.Id,
                    ContentSv = s.ContentSv ?? string.Empty,
                    ContentEn = s.ContentEn,
                    ImageUrl  = s.Image,
                    Order     = s.RabattOrder
                })
                .ToListAsync();

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(15));

            _cache.Set(ActiveStudentDiscountsCacheKey, list, cacheOptions);

            return list;
        }
    }
}
