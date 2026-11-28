using System;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Contact
{
    public class ContactMessageDetailsDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public string Status { get; set; } = ContactMessageStatus.New;

        // Booking Context Fields
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }
        public string? ProductName { get; set; }
        public string? RepairServiceTitle { get; set; }
        public decimal? EstimatedPrice { get; set; }
    }
}
