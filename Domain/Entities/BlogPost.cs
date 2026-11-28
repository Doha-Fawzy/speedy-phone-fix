using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    /// <summary>
    /// Represents a bilingual blog post supporting Swedish (Primary) and English (Secondary).
    /// </summary>
    [Table("blog_post_tbl")]
    public class BlogPost
    {
        // Core Properties
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Column("featured_image_url")]
        public string? FeaturedImageUrl { get; set; }

        [NotMapped]
        public string? GeneratedImageUrl { get; set; }

        [Column("is_published")]
        public bool IsPublished { get; set; } = false;

        [Column("creation_date")]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        // Foreign Key
        [Column("category_id")]
        public int CategoryId { get; set; }

        // Navigation Property
        [ValidateNever]
        [ForeignKey(nameof(CategoryId))]
        public virtual BlogCategory? Category { get; set; }

        // ==========================================
        // Swedish Content (Primary Language)
        // ==========================================
        [Required]
        [MaxLength(200)]
        [Column("title_sv")]
        public string TitleSv { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        [Column("slug_sv")]
        public string SlugSv { get; set; } = string.Empty;

        [Required]
        [Column("content_sv", TypeName = "nvarchar(max)")]
        public string ContentSv { get; set; } = string.Empty;

        [MaxLength(500)]
        [Column("excerpt_sv")]
        public string? ExcerptSv { get; set; }

        [MaxLength(160)]
        [Column("meta_title_sv")]
        public string? MetaTitleSv { get; set; }

        [MaxLength(250)]
        [Column("meta_description_sv")]
        public string? MetaDescriptionSv { get; set; }

        // ==========================================
        // English Content (Translated Language)
        // ==========================================
        [Required]
        [MaxLength(200)]
        [Column("title_en")]
        public string TitleEn { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        [Column("slug_en")]
        public string SlugEn { get; set; } = string.Empty;

        [Required]
        [Column("content_en", TypeName = "nvarchar(max)")]
        public string ContentEn { get; set; } = string.Empty;

        [MaxLength(500)]
        [Column("excerpt_en")]
        public string? ExcerptEn { get; set; }

        [MaxLength(160)]
        [Column("meta_title_en")]
        public string? MetaTitleEn { get; set; }

        [MaxLength(250)]
        [Column("meta_description_en")]
        public string? MetaDescriptionEn { get; set; }
    }
}
