using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("sub_category_tbl")]
    public class SubCategory
    {
        // 1. [sub_cat] [int] IDENTITY(1,1)
        [Key]
        [Column("sub_cat")]
        public int Id { get; set; }

        // 2. [cat_id] [int] (Foreign Key to Category)
        [Column("cat_id")]
        public int? CategoryId { get; set; }

        // 3. [sub_name] [nvarchar](50)
        [Column("sub_name")]
        [StringLength(50)]
        public string? Name { get; set; }

        // 4. [sub_desc] [nvarchar](max)
        [Column("sub_desc")]
        public string? Description { get; set; }

        // 5. [sub_image] [nvarchar](max)
        [Column("sub_image")]
        public string? ImageUrl { get; set; }

        // 6. [sub_is_active] [bit]
        [Column("sub_is_active")]
        public bool IsActive { get; set; } = true;

        // 7. [sub_order] [int]
        [Column("sub_order")]
        public int Order { get; set; } = 0;

        // 8. [sub_date_add] [datetime]
        [Column("sub_date_add")]
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        // 9. [sub_link] [nvarchar](200) -> الـ Slug الخاص بالفئة الفرعية
        [Column("sub_link")]
        [StringLength(200)]
        public string Slug { get; set; } = string.Empty;

        // 10. [sub_keywords] [nvarchar](max)
        [Column("sub_keywords")]
        public string? SeoKeywords { get; set; }

        // 11. [sub_seo_desc] [nvarchar](max)
        [Column("sub_seo_desc")]
        public string? SeoDescription { get; set; }

        // ==========================================
        // Navigation properties (علاقات الربط)
        // ==========================================

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        // المنتجات التابعة لهذه الفئة الفرعية
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}