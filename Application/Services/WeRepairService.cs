using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.Common;
using SPEEDYPHONEFIX.v2.Application.DTOs.Home;
using SPEEDYPHONEFIX.v2.Application.DTOs.WeRepair;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class WeRepairService : IWeRepairService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string ActiveWeRepairsCacheKey = "ActiveWeRepairs_CacheKey";

        public WeRepairService(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<IEnumerable<WeRepairListDto>> GetActiveWeRepairsAsync()
        {
            var items = await _cache.GetOrCreateAsync(ActiveWeRepairsCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(15));
                entry.SetSlidingExpiration(TimeSpan.FromMinutes(5));

                var entities = await _context.WeRepairs
                    .AsNoTracking()
                    .Where(w => w.IsActive)
                    .OrderBy(w => w.Order)
                    .ThenByDescending(w => w.DateAdded)
                    .ToListAsync();

                return entities.Select(w => new WeRepairListDto
                {
                    Id = w.Id,
                    Title = w.Title ?? string.Empty,
                    TitleEn = w.TitleEn,
                    Slug = !string.IsNullOrWhiteSpace(w.Title)
                        ? SlugHelper.GenerateSlug(w.Title)
                        : w.Id.ToString(),
                    ImageUrl = w.ImageUrl,
                    Description = w.Description,
                    DescriptionEn = w.DescriptionEn,
                    Order = w.Order
                }).ToList();
            });

            return items ?? Enumerable.Empty<WeRepairListDto>();
        }

        public async Task<WeRepairDetailsViewModel?> GetDetailsBySlugAsync(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
                return null;

            var trimmedSlug = slug.Trim();
            var normalizedSlug = SlugHelper.GenerateSlug(trimmedSlug);

            var activeItems = await _context.WeRepairs
                .AsNoTracking()
                .Where(w => w.IsActive)
                .OrderBy(w => w.Order)
                .ToListAsync();

            WeRepair? matched = null;

            // 1. Numeric ID fallback (e.g. /we-repair/3)
            if (int.TryParse(trimmedSlug, out int id))
            {
                matched = activeItems.FirstOrDefault(w => w.Id == id);
            }

            // 2. Exact generated slug match against primary Swedish title
            matched ??= activeItems.FirstOrDefault(w =>
                !string.IsNullOrWhiteSpace(w.Title) &&
                SlugHelper.GenerateSlug(w.Title).Equals(normalizedSlug, StringComparison.OrdinalIgnoreCase));

            // 3. Fallback: slug match against English title if available
            matched ??= activeItems.FirstOrDefault(w =>
                !string.IsNullOrWhiteSpace(w.TitleEn) &&
                SlugHelper.GenerateSlug(w.TitleEn).Equals(normalizedSlug, StringComparison.OrdinalIgnoreCase));

            // 4. Direct title match (case-insensitive or hyphen-to-space)
            if (matched == null)
            {
                var spaced = trimmedSlug.Replace("-", " ");
                matched = activeItems.FirstOrDefault(w =>
                    (!string.IsNullOrWhiteSpace(w.Title) &&
                     (w.Title.Equals(trimmedSlug, StringComparison.OrdinalIgnoreCase) ||
                      w.Title.Equals(spaced, StringComparison.OrdinalIgnoreCase))) ||
                    (!string.IsNullOrWhiteSpace(w.TitleEn) &&
                     (w.TitleEn.Equals(trimmedSlug, StringComparison.OrdinalIgnoreCase) ||
                      w.TitleEn.Equals(spaced, StringComparison.OrdinalIgnoreCase))));
            }

            // 5. Partial fallback match (e.g. "iphone-repair" -> "iPhone")
            if (matched == null && !string.IsNullOrWhiteSpace(normalizedSlug))
            {
                matched = activeItems.FirstOrDefault(w =>
                {
                    if (!string.IsNullOrWhiteSpace(w.Title))
                    {
                        var itemSlug = SlugHelper.GenerateSlug(w.Title);
                        if (!string.IsNullOrEmpty(itemSlug) &&
                            (normalizedSlug.Contains(itemSlug, StringComparison.OrdinalIgnoreCase) ||
                             itemSlug.Contains(normalizedSlug, StringComparison.OrdinalIgnoreCase)))
                        {
                            return true;
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(w.TitleEn))
                    {
                        var itemEnSlug = SlugHelper.GenerateSlug(w.TitleEn);
                        if (!string.IsNullOrEmpty(itemEnSlug) &&
                            (normalizedSlug.Contains(itemEnSlug, StringComparison.OrdinalIgnoreCase) ||
                             itemEnSlug.Contains(normalizedSlug, StringComparison.OrdinalIgnoreCase)))
                        {
                            return true;
                        }
                    }

                    return false;
                });
            }

            if (matched == null)
                return null;

            var title = matched.Title ?? string.Empty;
            var itemGeneratedSlug = !string.IsNullOrWhiteSpace(title)
                ? SlugHelper.GenerateSlug(title)
                : matched.Id.ToString();

            // Resolve matching Category for the CTA repair/booking link
            var categories = await _context.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Order)
                .ToListAsync();

            var matchedCategory = categories.FirstOrDefault(c =>
                    !string.IsNullOrWhiteSpace(c.Slug) &&
                    (c.Slug.Equals(itemGeneratedSlug, StringComparison.OrdinalIgnoreCase) ||
                     c.Slug.Equals(trimmedSlug, StringComparison.OrdinalIgnoreCase)))
                ?? categories.FirstOrDefault(c =>
                    !string.IsNullOrWhiteSpace(c.Name) &&
                    (c.Name.Equals(title, StringComparison.OrdinalIgnoreCase) ||
                     SlugHelper.GenerateSlug(c.Name).Equals(itemGeneratedSlug, StringComparison.OrdinalIgnoreCase)))
                ?? categories.FirstOrDefault(c =>
                    !string.IsNullOrWhiteSpace(c.Name) &&
                    (c.Name.Contains(title, StringComparison.OrdinalIgnoreCase) ||
                     title.Contains(c.Name, StringComparison.OrdinalIgnoreCase)));

            var targetSlug = matchedCategory != null && !string.IsNullOrWhiteSpace(matchedCategory.Slug)
                ? matchedCategory.Slug
                : itemGeneratedSlug;

            var subCategoryUrl = !string.IsNullOrWhiteSpace(targetSlug)
                ? $"/categories/{targetSlug}/subcategories"
                : "/categories";

            var categoryUrl = matchedCategory != null && !string.IsNullOrWhiteSpace(matchedCategory.Slug)
                ? $"/category/{matchedCategory.Slug}"
                : "/categories";

            return new WeRepairDetailsViewModel
            {
                Id = matched.Id,
                Title = title,
                TitleEn = matched.TitleEn,
                Slug = itemGeneratedSlug,
                ImageUrl = matched.ImageUrl,
                Description = matched.Description,
                DescriptionEn = matched.DescriptionEn,
                SeoKeywords = matched.SeoKeywords,
                SeoDescription = matched.SeoDescription,
                SubCategoryUrl = subCategoryUrl,
                CategoryUrl = categoryUrl,
                MatchedCategoryName = matchedCategory?.Name
            };
        }
    }
}
