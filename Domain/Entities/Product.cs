using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("product_tbl")]
    public class Product
    {
        // 1. [pro_id] [bigint]
        [Key]
        [Column("pro_id")]
        public long Id { get; set; } // استخدمنا long لتطابق الـ bigint

        // 2. [cat_id] [int]
        [Column("cat_id")]
        public int? CategoryId { get; set; }

        // 3. [pro_name] [nvarchar](500)
        [Column("pro_name")]
        [Required]
        [StringLength(500)]
        public string Name { get; set; } = string.Empty;

        // 4. [pro_desc] [nvarchar](max)
        [Column("pro_desc")]
        public string? Description { get; set; }

        // 5. [pro_image] [nvarchar](max)
        [Column("pro_image")]
        public string? ImageUrl { get; set; }

        // 6. [pro_price] [float] -> تم التعديل إلى decimal لمنع أخطاء الحسابات
        [Column("pro_price", TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }

        // 7. [pro_discount] [float] -> تم التعديل إلى decimal
        [Column("pro_discount", TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        // 8. [pro_is_active] [bit]
        [Column("pro_is_active")]
        public bool IsActive { get; set; } = true;

        // 9. [pro_order] [int]
        [Column("pro_order")]
        public int Order { get; set; } = 0;

        // 10. [pro_add_date] [datetime]
        [Column("pro_add_date")]
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        // 11. [pro_link] [nvarchar](200) -> سنستخدمه كـ Slug للروابط
        [Column("pro_link")]
        [StringLength(200)]
        public string Slug { get; set; } = string.Empty;

        // 12. [pro_keywords] [nvarchar](max)
        [Column("pro_keywords")]
        public string? SeoKeywords { get; set; }

        // 13. [pro_seo_desc] [nvarchar](max)
        [Column("pro_seo_desc")]
        public string? SeoDescription { get; set; }

        // 14. [sub_cat] [int]
        [Column("sub_cat")]
        public int? SubCategoryId { get; set; }

        // ==========================================
        // Navigation properties (علاقات الربط النظيفة)
        // ==========================================

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        [ForeignKey("SubCategoryId")]
        public virtual SubCategory? SubCategory { get; set; }

        // علاقة أسعار الصيانة (إذا كان المنتج له أسعار صيانة منفصلة)
        public virtual ICollection<RepairPrice> RepairPrices { get; set; } = new List<RepairPrice>();
    }
}