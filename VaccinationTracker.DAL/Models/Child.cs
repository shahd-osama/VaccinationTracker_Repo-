using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VaccinationTracker.DAL.Models
{
    public class Child
    {
        [Key]
        public int ChildID { get; set; }
        [Required]
        public string UserID { get; set; } = string.Empty;

        [ForeignKey(nameof(UserID))]
        public ApplicationUser? User { get; set; }
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        [MaxLength(20)]
        public string? NationalID { get; set; }
        public bool HasDiseases { get; set; } = false;
        public string? DiseasesDescription { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<VaccinationRecord> VaccinationRecords { get; set; } = new List<VaccinationRecord>();
        public ICollection<AdverseReaction> AdverseReactions { get; set; } = new List<AdverseReaction>();
    }
}