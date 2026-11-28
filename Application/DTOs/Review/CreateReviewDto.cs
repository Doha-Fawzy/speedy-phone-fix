using System.ComponentModel.DataAnnotations;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Review
{
    /// <summary>
    /// DTO for customer review submission form.
    /// </summary>
    public class CreateReviewDto
    {
        [Required(ErrorMessage = "Please enter your full name.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Your Name")]
        public string CustomerName { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        [Display(Name = "City / Location")]
        public string? City { get; set; }

        [Required(ErrorMessage = "Please select a rating between 1 and 5 stars.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars.")]
        [Display(Name = "Rating")]
        public int Rating { get; set; } = 5;

        [Required(ErrorMessage = "Please write a brief comment describing your experience.")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Comment must be between 10 and 1000 characters.")]
        [Display(Name = "Your Experience")]
        public string Comment { get; set; } = string.Empty;
    }
}

