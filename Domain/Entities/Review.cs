using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    /// <summary>
    /// Represents a customer review or testimonial for display on the storefront.
    /// </summary>
    [Table("reviews_tbl")]
    public class Review
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("customer_name")]
        public string CustomerName { get; set; } = string.Empty;

        [MaxLength(100)]
        [Column("city")]
        public string? City { get; set; }

        [Range(1, 5)]
        [Column("rating")]
        public int Rating { get; set; } = 5;

        [Required]
        [MaxLength(1000)]
        [Column("comment")]
        public string Comment { get; set; } = string.Empty;

        [MaxLength(255)]
        [Column("avatar_url")]
        public string? AvatarUrl { get; set; }

        [Column("is_approved")]
        public bool IsApproved { get; set; } = true;

        [Column("is_verified")]
        public bool IsVerified { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

