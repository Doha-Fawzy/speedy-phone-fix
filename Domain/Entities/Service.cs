using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("service_tbl")]
    public class Service
    {
        [Key]
        [Column("ser_id")]
        public int Id { get; set; }

        // ==========================================
        // Swedish Content (Primary Language)
        // ==========================================
        [Column("ser_title")]
        [StringLength(50)]
        public string? Title { get; set; }

        [Column("ser_desc")]
        public string? Description { get; set; }

        // ==========================================
        // English Content (Translated Language)
        // ==========================================
        [Column("ser_title_en")]
        [StringLength(50)]
        public string? TitleEn { get; set; }

        [Column("ser_desc_en")]
        public string? DescriptionEn { get; set; }

        [Column("ser_image")]
        public string? ImageUrl { get; set; }

        [Column("ser_seo_keywords")]
        public string? SeoKeywords { get; set; }

        [Column("ser_seo_desc")]
        public string? SeoDescription { get; set; }

        [Column("ser_is_active")]
        public bool IsActive { get; set; } = true;

        [Column("ser_order")]
        public int Order { get; set; } = 0;

        [Column("ser_date")]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    }
}
