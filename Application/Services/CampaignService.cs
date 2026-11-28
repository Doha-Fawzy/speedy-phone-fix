using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.DTOs.Campaign;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string ActiveCampaignsCacheKey = "ActiveCampaigns_CacheKey";

        public CampaignService(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<IEnumerable<CampaignItemDto>> GetActiveCampaignsAsync()
        {
            var campaigns = await _cache.GetOrCreateAsync(ActiveCampaignsCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(15));
                entry.SetSlidingExpiration(TimeSpan.FromMinutes(5));

                // Query active repair prices with discount and active related products
                var rawRepairs = await _context.RepairPrices
                    .AsNoTracking()
                    .Include(rp => rp.Product)
                    .Where(rp => rp.IsActive 
                              && !rp.OutOfStock 
                              && rp.Discount > 0 
                              && rp.Product != null 
                              && rp.Product.IsActive)
                    .OrderBy(rp => rp.Order)
                    .ThenByDescending(rp => rp.Discount)
                    .ToListAsync();

                var items = new List<CampaignItemDto>();

                foreach (var rp in rawRepairs)
                {
                    decimal originalPrice = rp.Price;
                    decimal discountAmount = rp.Discount;
                    decimal discountedPrice = originalPrice - discountAmount;

                    if (discountAmount <= 0 || discountedPrice <= 0 || discountedPrice >= originalPrice)
                        continue;

                    int percentage = (int)Math.Round((discountAmount / originalPrice) * 100m);

                    string serviceTitle = !string.IsNullOrWhiteSpace(rp.Title) 
                        ? rp.Title.Trim().ToUpperInvariant() 
                        : "REPARATION";

                    string? imageUrl = !string.IsNullOrWhiteSpace(rp.ImageUrl) 
                        ? rp.ImageUrl 
                        : rp.Product?.ImageUrl;

                    items.Add(new CampaignItemDto
                    {
                        ProductId = rp.ProductId ?? (rp.Product?.Id ?? 0),
                        ProductName = rp.Product?.Name ?? string.Empty,
                        ProductSlug = rp.Product?.Slug ?? string.Empty,
                        ImageUrl = imageUrl,
                        RepairServiceTitle = serviceTitle,
                        OriginalPrice = originalPrice,
                        DiscountedPrice = discountedPrice,
                        DiscountPercentage = percentage
                    });
                }

                return items;
            });

            return campaigns ?? Enumerable.Empty<CampaignItemDto>();
        }
    }
}
