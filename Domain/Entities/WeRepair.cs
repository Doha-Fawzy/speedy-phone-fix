using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("we_repair_tbl")]
    public class WeRepair
    {
        // 1. [rep_id] [int] IDENTITY(1,1)
        [Key]
        [Column("rep_id")]
        public int Id { get; set; }

        // ==========================================
        // Swedish Content (Primary Language)
        // ==========================================
        [Column("rep_title")]
        [StringLength(50)]
        public string? Title { get; set; }

        [Column("rep_desc")]
        public string? Description { get; set; }

        // ==========================================
        // English Content (Translated Language)
        // ==========================================
        [Column("rep_title_en")]
        [StringLength(50)]
        public string? TitleEn { get; set; }

        [Column("rep_desc_en")]
        public string? DescriptionEn { get; set; }

        // 3. [rep_image] [nvarchar](max)
        [Column("rep_image")]
        public string? ImageUrl { get; set; }

        // 5. [rep_seo_keywords] [nvarchar](max)
        [Column("rep_seo_keywords")]
        public string? SeoKeywords { get; set; }

        // 6. [rep_seo_desc] [nvarchar](max)
        [Column("rep_seo_desc")]
        public string? SeoDescription { get; set; }

        // 7. [rep_is_active] [bit]
        [Column("rep_is_active")]
        public bool IsActive { get; set; } = true;

        // 8. [rep_order] [int]
        [Column("rep_order")]
        public int Order { get; set; } = 0;

        // 9. [rep_date] [datetime]
        [Column("rep_date")]
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
    }
}
