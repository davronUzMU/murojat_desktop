using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Models
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string? FullName { get; set; }

        [Required]
        [MaxLength(100)]
        public string District { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = null!;

        public bool IsActive { get; set; } = false;

        public DateTime CreatedAt { get; set; }
    }
}
