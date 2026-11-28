using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    /// <summary>
    /// Represents a bilingual student discount record mapped to the [student_rabatt_tbl] database table.
    /// Supports Swedish (Primary) and English (Secondary) rich text content.
    /// </summary>
    [Table("student_rabatt_tbl")]
    public class StudentRabatt
    {
        // 1. [s_id] [int] IDENTITY(1,1) - Primary Key
        [Key]
        [Column("s_id")]
        public int Id { get; set; }

        // ==========================================
        // Swedish Content (Primary Language)
        // ==========================================
        [Required(ErrorMessage = "Svenskt innehåll är obligatoriskt")]
        [Column("content_sv", TypeName = "nvarchar(max)")]
        public string ContentSv { get; set; } = string.Empty;

        // ==========================================
        // English Content (Translated Language)
        // ==========================================
        [Column("content_en", TypeName = "nvarchar(max)")]
        public string? ContentEn { get; set; }

        // 3. [image] [nvarchar](max) - Optional image URL for the discount
        [Column("image")]
        public string? Image { get; set; }

        // 4. [is_active] [bit] - Whether this discount record is active/visible
        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        // 5. [creation_date] [datetime] - When the record was created
        [Column("creation_date")]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        // 6. [rabatt_order] [int] - Display order of this discount entry
        [Column("rabatt_order")]
        public int RabattOrder { get; set; } = 0;
    }
}
