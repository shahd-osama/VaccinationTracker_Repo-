using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace VaccinationTracker.DAL.Models
{
    public class AdverseReaction
    {
        [Key]
        public int ReactionID { get; set; }
        [Required]
        public int ChildID { get; set; }
        [ForeignKey(nameof(ChildID))]
        public Child? Child { get; set; }
        [Required]
        public int VaccineID { get; set; }
        [ForeignKey(nameof(VaccineID))]
        public Vaccine? Vaccine { get; set; }
        public string? Description { get; set; }
        public DateOnly Date { get; set; }
        [MaxLength(50)]
        public string Status { get; set; } = "Reported";
    }

}
