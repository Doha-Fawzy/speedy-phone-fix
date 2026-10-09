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
    }
}