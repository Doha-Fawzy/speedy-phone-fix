using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("product_tbl")]
    public class Product
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Column("slug")]
        [Required]
        [StringLength(255)]
        public string Slug { get; set; } = string.Empty;

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("order_num")]
        public int Order { get; set; }

        [Column("sub_category_id")]
        public int SubCategoryId { get; set; }

        // Navigation properties
        public virtual SubCategory SubCategory { get; set; } = null!;
        public virtual ICollection<RepairPrice> RepairPrices { get; set; } = new List<RepairPrice>();
    }
}
