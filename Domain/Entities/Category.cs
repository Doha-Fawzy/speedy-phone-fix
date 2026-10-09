using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("category_tbl")]
    public class Category
    {
        // 1. [cat_id] [int] IDENTITY(1,1)
        [Key]
        [Column("cat_id")]
        public int Id { get; set; }

        // 2. [cat_name] [nvarchar](50)
        [Column("cat_name")]
        [StringLength(50)]
        public string? Name { get; set; }

        // 3. [cat_desc] [nvarchar](max)
        [Column("cat_desc")]
        public string? Description { get; set; }

        // 4. [cat_image] [nvarchar](max)
        [Column("cat_image")]
        public string? ImageUrl { get; set; }

        // 5. [cat_is_active] [bit]
        [Column("cat_is_active")]
        public bool IsActive { get; set; } = true;

        // 6. [cat_order] [int]
        [Column("cat_order")]
        public int Order { get; set; } = 0;

        // 7. [cat_price] [float] -> تم التعديل إلى decimal لمنع أخطاء الحسابات
        [Column("cat_price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // 8. [cat_discount] [float] -> تم التعديل إلى decimal
        [Column("cat_discount", TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        // 9. [cat_date_add] [datetime]
        [Column("cat_date_add")]
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        // 10. [cat_link] [nvarchar](200) -> سنستخدمه كـ Slug للروابط النظيفة
        [Column("cat_link")]
        [StringLength(200)]
        public string Slug { get; set; } = string.Empty;

        // 11. [cat_keywords] [nvarchar](max)
        [Column("cat_keywords")]
        public string? SeoKeywords { get; set; }

        // 12. [cat_seo_desc] [nvarchar](max)
        [Column("cat_seo_desc")]
        public string? SeoDescription { get; set; }

       
        // Navigation properties (علاقات الربط)
       
        public virtual ICollection<SubCategory> SubCategories { get; set; } = new List<SubCategory>();

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}