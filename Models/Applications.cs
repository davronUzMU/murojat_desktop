using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Models
{
    [Table("applications")]
    public class Applications
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("org_id")]
        public int OrgId { get; set; } // Foreign key to organizations (if needed)

        [Required]
        [Column("user_id")]
        public long UserId { get; set; } // Foreign key to users (if needed)

        [MaxLength(20)]
        [Column("phone")]
        public string Phone { get; set; } = null!;


        [MaxLength(10)]
        [Column("language")]
        public string Language { get; set; } = null!;

        [MaxLength(50)]
        [Column("region")]
        public string Region { get; set; } = null!;


        [MaxLength(50)]
        [Column("district")]
        public string District { get; set; } = null!;


        [MaxLength(255)]
        [Column("address")]
        public string Address { get; set; } = null!;

        [MaxLength(100)]
        [Column("full_name")]
        public string FullName { get; set; } = null!;

        [Column("message_text")]
        public string MessageText { get; set; } = null!;


        [MaxLength(255)]
        [Column("attachment_file_id")]
        public string? AttachmentFileId { get; set; }


        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
