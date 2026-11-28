using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SPEEDYPHONEFIX.v2.Application.DTOs.Booking;
using SPEEDYPHONEFIX.v2.Application.Interfaces;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BookingService> _logger;

        public BookingService(ApplicationDbContext context, ILogger<BookingService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<bool> CreateBookingAsync(BookingViewModel model)
        {
            if (model == null)
            {
                return false;
            }

            try
            {
                // Format Subject (respecting max length 50 for con_subject in contacts_tbl)
                string subject = !string.IsNullOrWhiteSpace(model.Subject)
                    ? model.Subject.Trim()
                    : (!string.IsNullOrWhiteSpace(model.ProductName)
                        ? $"Booking: {model.ProductName}"
                        : "General Inquiry / Contact Us");

                if (subject.Length > 50)
                {
                    subject = subject[..50];
                }

                var contactMessage = new ContactMessage
                {
                    Name = model.Name.Trim(),
                    Email = model.Email.Trim(),
                    Phone = model.Phone.Trim(),
                    Subject = subject,
                    Message = model.Message?.Trim() ?? string.Empty,
                    CreationDate = DateTime.UtcNow,
                    CategoryName = string.IsNullOrWhiteSpace(model.CategoryName) ? null : model.CategoryName.Trim(),
                    SubCategoryName = string.IsNullOrWhiteSpace(model.SubCategoryName) ? null : model.SubCategoryName.Trim(),
                    ProductName = string.IsNullOrWhiteSpace(model.ProductName) ? null : model.ProductName.Trim(),
                    RepairServiceTitle = string.IsNullOrWhiteSpace(model.RepairServiceTitle) ? null : model.RepairServiceTitle.Trim(),
                    EstimatedPrice = model.ProductPrice > 0 ? model.ProductPrice : null
                };

                _context.ContactMessages.Add(contactMessage);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save booking message in contacts_tbl for {CustomerName}", model.Name);
                return false;
            }
        }
    }
}
