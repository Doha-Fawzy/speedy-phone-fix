using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    /// <summary>
    /// Represents an SEO metadata record per page section supporting Swedish (Primary) and English (Secondary).
    /// </summary>
    [Table("seo_records_tbl")]
    public class SeoRecord
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("section_name")]
        public string SectionName { get; set; } = string.Empty; // e.g., 'home', 'kontakt-oss', 'tjanster'

        // Swedish Language Content (Primary)
        [MaxLength(200)]
        [Column("title_sv")]
        public string? TitleSv { get; set; }

        [MaxLength(500)]
        [Column("desc_sv")]
        public string? DescriptionSv { get; set; }

        [MaxLength(500)]
        [Column("keywords_sv")]
        public string? KeywordsSv { get; set; }

        // English Language Content (Secondary)
        [MaxLength(200)]
        [Column("title_en")]
        public string? TitleEn { get; set; }

        [MaxLength(500)]
        [Column("desc_en")]
        public string? DescriptionEn { get; set; }

        [MaxLength(500)]
        [Column("keywords_en")]
        public string? KeywordsEn { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
