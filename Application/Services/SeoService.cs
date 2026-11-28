using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SPEEDYPHONEFIX.v2.Application.DTOs.Seo;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    /// <summary>
    /// Service for managing SEO metadata with high-performance In-Memory Caching (IMemoryCache).
    /// Prevents repeated database hits on every page load and guarantees instant cache invalidation upon CRUD mutations.
    /// </summary>
    public class SeoService : ISeoService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        public const string SeoDictionaryCacheKey = "SeoRecords_Dictionary_CacheKey";
        private static readonly TimeSpan AbsoluteExpiration = TimeSpan.FromMinutes(60);
        private static readonly TimeSpan SlidingExpiration = TimeSpan.FromMinutes(20);

        public SeoService(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task<IEnumerable<SeoRecord>> GetAllRecordsAsync()
        {
            return await _context.SeoRecords
                .AsNoTracking()
                .OrderBy(s => s.SectionName)
                .ToListAsync();
        }

        public async Task<SeoRecord?> GetByIdAsync(int id)
        {
            return await _context.SeoRecords.FindAsync(id);
        }

        public async Task<SeoRecord?> GetBySectionAsync(string sectionName)
        {
            if (string.IsNullOrWhiteSpace(sectionName))
                return null;

            var normalizedKey = sectionName.Trim().ToLowerInvariant();

            // Retrieve or populate dictionary cache for sub-millisecond retrieval on every layout render
            var dictionary = await _cache.GetOrCreateAsync(SeoDictionaryCacheKey, async entry =>
            {
                entry.SetAbsoluteExpiration(AbsoluteExpiration);
                entry.SetSlidingExpiration(SlidingExpiration);

                var records = await _context.SeoRecords
                    .AsNoTracking()
                    .ToListAsync();

                return records.ToDictionary(r => r.SectionName.ToLowerInvariant(), r => r);
            });

            if (dictionary != null && dictionary.TryGetValue(normalizedKey, out var record))
            {
                return record;
            }

            return null;
        }

        public async Task<bool> CreateAsync(SeoRecordUpsertDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var record = new SeoRecord
            {
                SectionName = dto.SectionName.Trim().ToLowerInvariant(),
                TitleSv = dto.TitleSv?.Trim(),
                DescriptionSv = dto.DescriptionSv?.Trim(),
                KeywordsSv = dto.KeywordsSv?.Trim(),
                TitleEn = dto.TitleEn?.Trim(),
                DescriptionEn = dto.DescriptionEn?.Trim(),
                KeywordsEn = dto.KeywordsEn?.Trim(),
                UpdatedAt = DateTime.UtcNow
            };

            _context.SeoRecords.Add(record);
            await _context.SaveChangesAsync();

            // Immediate cache invalidation
            InvalidateCache();

            return true;
        }

        public async Task<bool> UpdateAsync(int id, SeoRecordUpsertDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var existing = await _context.SeoRecords.FindAsync(id);
            if (existing == null)
                return false;

            existing.SectionName = dto.SectionName.Trim().ToLowerInvariant();
            existing.TitleSv = dto.TitleSv?.Trim();
            existing.DescriptionSv = dto.DescriptionSv?.Trim();
            existing.KeywordsSv = dto.KeywordsSv?.Trim();
            existing.TitleEn = dto.TitleEn?.Trim();
            existing.DescriptionEn = dto.DescriptionEn?.Trim();
            existing.KeywordsEn = dto.KeywordsEn?.Trim();
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Immediate cache invalidation
            InvalidateCache();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.SeoRecords.FindAsync(id);
            if (existing == null)
                return false;

            _context.SeoRecords.Remove(existing);
            await _context.SaveChangesAsync();

            // Immediate cache invalidation
            InvalidateCache();

            return true;
        }

        public async Task<bool> SectionExistsAsync(string sectionName, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(sectionName))
                return false;

            var normalized = sectionName.Trim().ToLowerInvariant();
            return await _context.SeoRecords
                .AnyAsync(s => s.SectionName == normalized && (!excludeId.HasValue || s.Id != excludeId.Value));
        }

        private void InvalidateCache()
        {
            _cache.Remove(SeoDictionaryCacheKey);
        }
    }
}
