using System.ComponentModel.DataAnnotations;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Booking
{
    public class BookingViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Subject cannot exceed 50 characters")]
        [Display(Name = "Subject")]
        public string? Subject { get; set; }

        [Required(ErrorMessage = "Message is required")]
        [Display(Name = "Message")]
        public string Message { get; set; } = string.Empty;

        // Hidden context fields for full repair journey
        public int? ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductSlug { get; set; }
        public decimal ProductPrice { get; set; }
        public string? SubCategoryName { get; set; }
        public string? CategorySlug { get; set; }
        public string? CategoryName { get; set; }
        public long? RepairPriceId { get; set; }
        public string? RepairServiceTitle { get; set; }
    }
}
