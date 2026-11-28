using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.Common;
using SPEEDYPHONEFIX.v2.Application.DTOs.Contact;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface IContactMessageService
    {
        Task<PagedResult<ContactMessageListDto>> GetAllMessagesAsync(string? statusFilter = null, string? search = null, int pageNumber = 1, int pageSize = 50);
        Task<ContactMessageDetailsDto?> GetMessageByIdAsync(long id);
        Task<bool> UpdateMessageStatusAsync(long id, string newStatus);
        Task<bool> DeleteMessageAsync(long id);
        Task<(int Total, int NewCount, int InProgressCount, int CompletedCount)> GetStatusCountsAsync();
    }
}
