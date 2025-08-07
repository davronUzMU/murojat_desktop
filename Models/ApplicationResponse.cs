using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace murojat_application.Models
{
    public class ApplicationResponse
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ApplicationId { get; set; }

        [Required]
        public long AdminId { get; set; } 

        public string ResponseText { get; set; } = null!;

        public bool IsSent { get; set; } = false;

        public DateTime CreatedAt { get; set; }
    }
}
