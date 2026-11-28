using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPEEDYPHONEFIX.v2.Domain.Entities
{
    [Table("contacts_tbl")]
    public class ContactMessage
    {
        // 1. [con_id] [bigint] IDENTITY(1,1)
        [Key]
        [Column("con_id")]
        public long Id { get; set; }

        // 2. [con_name] [nvarchar](512)
        [Column("con_name")]
        [StringLength(512)]
        public string? Name { get; set; }

        // 3. [con_email] [nvarchar](512)
        [Column("con_email")]
        [StringLength(512)]
        public string? Email { get; set; }

        // 4. [con_phone] [nvarchar](50)
        [Column("con_phone")]
        [StringLength(50)]
        public string? Phone { get; set; }

        // 5. [con_subject] [nvarchar](50)
        [Column("con_subject")]
        [StringLength(50)]
        public string? Subject { get; set; }

        // 6. [con_message] [nvarchar](max)
        [Column("con_message")]
        public string? Message { get; set; }

        // 7. [con_creation_date] [datetime]
        [Column("con_creation_date")]
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        // 8. [con_status] [nvarchar](50)
        [Column("con_status")]
        [StringLength(50)]
        public string Status { get; set; } = ContactMessageStatus.New;

        // 9. [con_category_name] [nvarchar](255) - Booking context: Brand name
        [Column("con_category_name")]
        [StringLength(255)]
        public string? CategoryName { get; set; }

        // 10. [con_subcategory_name] [nvarchar](255) - Booking context: Series/Model category name
        [Column("con_subcategory_name")]
        [StringLength(255)]
        public string? SubCategoryName { get; set; }

        // 11. [con_product_name] [nvarchar](255) - Booking context: Device/Product title
        [Column("con_product_name")]
        [StringLength(255)]
        public string? ProductName { get; set; }

        // 12. [con_repair_service_title] [nvarchar](255) - Booking context: Specific repair service/issue
        [Column("con_repair_service_title")]
        [StringLength(255)]
        public string? RepairServiceTitle { get; set; }

        // 13. [con_estimated_price] [decimal](18,2) - Booking context: Estimated service price
        [Column("con_estimated_price", TypeName = "decimal(18,2)")]
        public decimal? EstimatedPrice { get; set; }
    }

    public static class ContactMessageStatus
    {
        public const string New = "New";
        public const string InProgress = "In Progress";
        public const string Completed = "Completed";

        public static readonly string[] All = { New, InProgress, Completed };

        public static bool IsValid(string? status) =>
            !string.IsNullOrWhiteSpace(status) && System.Linq.Enumerable.Contains(All, status, StringComparer.OrdinalIgnoreCase);
    }
}