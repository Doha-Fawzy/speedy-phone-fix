using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SPEEDYPHONEFIX.v2.Application.Common;
using SPEEDYPHONEFIX.v2.Application.DTOs.Contact;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class ContactMessageService : IContactMessageService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ContactMessageService> _logger;

        public ContactMessageService(ApplicationDbContext context, ILogger<ContactMessageService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<PagedResult<ContactMessageListDto>> GetAllMessagesAsync(
            string? statusFilter = null, 
            string? search = null, 
            int pageNumber = 1, 
            int pageSize = 50)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 50;
            if (pageSize > 100) pageSize = 100;

            var query = _context.ContactMessages.AsNoTracking().AsQueryable();

            // Filter by Status (strongly typed check, ignoring 'All')
            if (!string.IsNullOrWhiteSpace(statusFilter) && !statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                if (ContactMessageStatus.IsValid(statusFilter))
                {
                    query = query.Where(m => m.Status == statusFilter);
                }
            }

            // Search filter across sender name, email, phone, and subject
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(m => (m.Name != null && m.Name.Contains(search))
                                      || (m.Email != null && m.Email.Contains(search))
                                      || (m.Phone != null && m.Phone.Contains(search))
                                      || (m.Subject != null && m.Subject.Contains(search)));
            }

            int totalItems = await query.CountAsync();

            var items = await query
                .OrderByDescending(m => m.CreationDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new ContactMessageListDto
                {
                    Id = m.Id,
                    Name = m.Name ?? "Anonymous",
                    Email = m.Email ?? "N/A",
                    Phone = m.Phone ?? "N/A",
                    Subject = m.Subject ?? "No Subject",
                    MessageSnippet = string.IsNullOrWhiteSpace(m.Message)
                        ? ""
                        : (m.Message.Length > 85 ? m.Message.Substring(0, 85) + "..." : m.Message),
                    CreationDate = m.CreationDate,
                    Status = string.IsNullOrWhiteSpace(m.Status) ? ContactMessageStatus.New : m.Status
                })
                .ToListAsync();

            return new PagedResult<ContactMessageListDto>(items, totalItems, pageNumber, pageSize);
        }

        public async Task<ContactMessageDetailsDto?> GetMessageByIdAsync(long id)
        {
            var message = await _context.ContactMessages
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (message == null) return null;

            return new ContactMessageDetailsDto
            {
                Id = message.Id,
                Name = message.Name ?? "Anonymous",
                Email = message.Email ?? "N/A",
                Phone = message.Phone ?? "N/A",
                Subject = message.Subject ?? "No Subject",
                Message = message.Message ?? "",
                CreationDate = message.CreationDate,
                Status = string.IsNullOrWhiteSpace(message.Status) ? ContactMessageStatus.New : message.Status,
                CategoryName = message.CategoryName,
                SubCategoryName = message.SubCategoryName,
                ProductName = message.ProductName,
                RepairServiceTitle = message.RepairServiceTitle,
                EstimatedPrice = message.EstimatedPrice
            };
        }

        public async Task<bool> UpdateMessageStatusAsync(long id, string newStatus)
        {
            if (!ContactMessageStatus.IsValid(newStatus))
            {
                _logger.LogWarning("Attempted to update message #{MessageId} with invalid status '{Status}'", id, newStatus);
                return false;
            }

            var entity = await _context.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
            if (entity == null)
            {
                _logger.LogWarning("Message #{MessageId} not found for status update", id);
                return false;
            }

            entity.Status = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteMessageAsync(long id)
        {
            var entity = await _context.ContactMessages.FirstOrDefaultAsync(m => m.Id == id);
            if (entity == null) return false;

            _context.ContactMessages.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(int Total, int NewCount, int InProgressCount, int CompletedCount)> GetStatusCountsAsync()
        {
            var counts = await _context.ContactMessages
                .AsNoTracking()
                .GroupBy(m => m.Status)
                .Select(g => new { Status = g.Key ?? ContactMessageStatus.New, Count = g.Count() })
                .ToListAsync();

            int newCount = counts.FirstOrDefault(c => c.Status == ContactMessageStatus.New)?.Count ?? 0;
            int inProgressCount = counts.FirstOrDefault(c => c.Status == ContactMessageStatus.InProgress)?.Count ?? 0;
            int completedCount = counts.FirstOrDefault(c => c.Status == ContactMessageStatus.Completed)?.Count ?? 0;
            int total = counts.Sum(c => c.Count);

            return (total, newCount, inProgressCount, completedCount);
        }
    }
}
