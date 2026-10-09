using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("repair_price_tbl")]
    public class RepairPrice
    {
        // 1. [rep_id] [bigint] IDENTITY(1,1)
        [Key]
        [Column("rep_id")]
        public long Id { get; set; }

        // 2. [pro_id] [bigint] (Foreign Key to Product)
        [Column("pro_id")]
        public long? ProductId { get; set; }

        // 3. [title] [nvarchar](200)
        [Column("title")]
        [StringLength(200)]
        public string? Title { get; set; }

        // 4. [breif] [nvarchar](max)
        [Column("breif")]
        public string? Brief { get; set; }

        // 5. [out_of_stock] [bit]
        [Column("out_of_stock")]
        public bool OutOfStock { get; set; } = false;

        // 6. [rep_image] [nvarchar](200)
        [Column("rep_image")]
        [StringLength(200)]
        public string? ImageUrl { get; set; }

        // 7. [price] [float] -> تم التعديل إلى decimal لمنع أخطاء الحسابات
        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // 8. [discount] [float] -> تم التعديل إلى decimal
        [Column("discount", TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        // 9. [is_active] [bit]
        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        // 10. [rep_order] [int]
        [Column("rep_order")]
        public int Order { get; set; } = 0;

        // 11. [creation_date] [datetime]
        [Column("creation_date")]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        // 12. [seo_keywords] [nvarchar](max)
        [Column("seo_keywords")]
        public string? SeoKeywords { get; set; }

        // 13. [seo_description] [nvarchar](max)
        [Column("seo_description")]
        public string? SeoDescription { get; set; }

        // ==========================================
        // Navigation property (علاقة الربط بالمنتج)
        // ==========================================
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}