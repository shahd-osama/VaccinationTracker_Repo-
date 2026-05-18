using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace VaccinationTracker.DAL.Models
{
    public class Notification
    {   [Key]
        public int NotificationID { get; set; }
 [Required]
        public string UserID { get; set; } = string.Empty;
        [ForeignKey(nameof(UserID))]
        public ApplicationUser? User { get; set; }
        public string? Message { get; set; }
        public DateOnly Date { get; set; }
        [MaxLength(50)]
        public string? Type { get; set; }
    }
}
