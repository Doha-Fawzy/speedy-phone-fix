using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.Common;
using SPEEDYPHONEFIX.v2.Application.DTOs.Home;
using SPEEDYPHONEFIX.v2.Application.DTOs.Service;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class ServiceService : IServiceService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string ActiveServicesCacheKey = "ActiveServices_CacheKey";

        public ServiceService(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<IEnumerable<ServiceListDto>> GetActiveServicesAsync()
        {
            var services = await _cache.GetOrCreateAsync(ActiveServicesCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(15));
                entry.SetSlidingExpiration(TimeSpan.FromMinutes(5));

                var entities = await _context.Services
                    .AsNoTracking()
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.Order)
                    .ThenByDescending(s => s.CreationDate)
                    .ToListAsync();

                return entities.Select(s => new ServiceListDto
                {
                    Id = s.Id,
                    Title = s.Title ?? string.Empty,
                    TitleEn = s.TitleEn,
                    Slug = !string.IsNullOrWhiteSpace(s.Title)
                        ? SlugHelper.GenerateSlug(s.Title)
                        : s.Id.ToString(),
                    ImageUrl = s.ImageUrl,
                    Description = s.Description,
                    DescriptionEn = s.DescriptionEn,
                    Order = s.Order
                }).ToList();
            });

            return services ?? Enumerable.Empty<ServiceListDto>();
        }

        public async Task<ServiceDetailsViewModel?> GetServiceDetailsAsync(string slugOrId)
        {
            if (string.IsNullOrWhiteSpace(slugOrId))
                return null;

            var trimmed = slugOrId.Trim();
            var normalizedSlug = SlugHelper.GenerateSlug(trimmed);

            var activeServices = await _context.Services
                .AsNoTracking()
                .Where(s => s.IsActive)
                .ToListAsync();

            Service? matched = null;

            // 1. Numeric ID fallback (e.g. /services/3)
            if (int.TryParse(trimmed, out int id))
            {
                matched = activeServices.FirstOrDefault(s => s.Id == id);
            }

            // 2. Exact slug match against primary Swedish title
            matched ??= activeServices.FirstOrDefault(s =>
                !string.IsNullOrWhiteSpace(s.Title) &&
                SlugHelper.GenerateSlug(s.Title).Equals(normalizedSlug, StringComparison.OrdinalIgnoreCase));

            // 3. Fallback: slug match against English title if available
            matched ??= activeServices.FirstOrDefault(s =>
                !string.IsNullOrWhiteSpace(s.TitleEn) &&
                SlugHelper.GenerateSlug(s.TitleEn).Equals(normalizedSlug, StringComparison.OrdinalIgnoreCase));

            // 4. Direct title match (case-insensitive or hyphens to spaces)
            if (matched == null)
            {
                var spaced = trimmed.Replace("-", " ");
                matched = activeServices.FirstOrDefault(s =>
                    (!string.IsNullOrWhiteSpace(s.Title) &&
                     (s.Title.Equals(trimmed, StringComparison.OrdinalIgnoreCase) ||
                      s.Title.Equals(spaced, StringComparison.OrdinalIgnoreCase))) ||
                    (!string.IsNullOrWhiteSpace(s.TitleEn) &&
                     (s.TitleEn.Equals(trimmed, StringComparison.OrdinalIgnoreCase) ||
                      s.TitleEn.Equals(spaced, StringComparison.OrdinalIgnoreCase))));
            }

            if (matched == null)
                return null;

            return new ServiceDetailsViewModel
            {
                Id = matched.Id,
                Title = matched.Title ?? string.Empty,
                TitleEn = matched.TitleEn,
                Slug = !string.IsNullOrWhiteSpace(matched.Title)
                    ? SlugHelper.GenerateSlug(matched.Title)
                    : matched.Id.ToString(),
                ImageUrl = matched.ImageUrl,
                Description = matched.Description,
                DescriptionEn = matched.DescriptionEn,
                SeoKeywords = matched.SeoKeywords,
                SeoDescription = matched.SeoDescription
            };
        }
    }
}
