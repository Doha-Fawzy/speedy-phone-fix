using System;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Contact
{
    public class ContactMessageListDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string MessageSnippet { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public string Status { get; set; } = ContactMessageStatus.New;
    }
}
