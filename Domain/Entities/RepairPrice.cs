using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("repair_price_tbl")]
    public class RepairPrice
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        // Navigation property
        public virtual Product Product { get; set; } = null!;
    }
}
