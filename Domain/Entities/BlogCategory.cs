using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    /// <summary>
    /// Represents a bilingual blog category supporting Swedish (Primary) and English (Secondary).
    /// </summary>
    [Table("blog_category_tbl")]
    public class BlogCategory
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        // Swedish Language Content (Primary)
        [Required]
        [MaxLength(100)]
        [Column("name_sv")]
        public string NameSv { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [Column("slug_sv")]
        public string SlugSv { get; set; } = string.Empty;

        // English Language Content (Translated)
        [Required]
        [MaxLength(100)]
        [Column("name_en")]
        public string NameEn { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        [Column("slug_en")]
        public string SlugEn { get; set; } = string.Empty;

        // Navigation Property: One Category has many BlogPosts
        public virtual ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();
    }
}
