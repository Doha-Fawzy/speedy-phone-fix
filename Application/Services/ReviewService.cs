using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.DTOs.Review;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    /// <summary>
    /// Service implementation for managing customer reviews and ratings with caching.
    /// </summary>
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private const string ReviewsCacheKey = "ApprovedReviews_CacheKey";

        public ReviewService(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<IEnumerable<ReviewDto>> GetApprovedReviewsAsync()
        {
            return await _cache.GetOrCreateAsync(ReviewsCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(10));

                var reviews = await _context.Reviews
                    .AsNoTracking()
                    .Where(r => r.IsApproved)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToListAsync();

                return reviews.Select(r => new ReviewDto
                {
                    Id = r.Id,
                    CustomerName = r.CustomerName,
                    City = r.City,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    AvatarUrl = r.AvatarUrl,
                    IsVerified = r.IsVerified,
                    CreatedAt = r.CreatedAt
                }).ToList();
            }) ?? Enumerable.Empty<ReviewDto>();
        }

        public async Task<(double AverageRating, int TotalCount)> GetReviewSummaryAsync()
        {
            var reviews = (await GetApprovedReviewsAsync()).ToList();
            if (!reviews.Any())
            {
                return (5.0, 0);
            }

            double avg = Math.Round(reviews.Average(r => r.Rating), 1);
            return (avg, reviews.Count);
        }

        public async Task<bool> SubmitReviewAsync(CreateReviewDto dto)
        {
            if (dto == null) return false;

            var entity = new Review
            {
                CustomerName = dto.CustomerName.Trim(),
                City = string.IsNullOrWhiteSpace(dto.City) ? null : dto.City.Trim(),
                Rating = Math.Clamp(dto.Rating, 1, 5),
                Comment = dto.Comment.Trim(),
                IsApproved = true, // Approved by default for immediate preview
                IsVerified = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(entity);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                _cache.Remove(ReviewsCacheKey);
            }

            return result;
        }
    }
}

