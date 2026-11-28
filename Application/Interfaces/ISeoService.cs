using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Seo;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface ISeoService
    {
        Task<IEnumerable<SeoRecord>> GetAllRecordsAsync();
        Task<SeoRecord?> GetByIdAsync(int id);
        Task<SeoRecord?> GetBySectionAsync(string sectionName);
        Task<bool> CreateAsync(SeoRecordUpsertDto dto);
        Task<bool> UpdateAsync(int id, SeoRecordUpsertDto dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> SectionExistsAsync(string sectionName, int? excludeId = null);
    }
}
