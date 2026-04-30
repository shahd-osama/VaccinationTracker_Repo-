using System.ComponentModel.DataAnnotations;

namespace VaccinationTracker.DAL.Models
{
    public class Vaccine
    {
        // ERD: VaccineID int PK
        [Key]
        public int VaccineID { get; set; }

        // ERD: Name varchar
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        // ERD: Description text
        public string? Description { get; set; }

        // ERD: RecommendedAge varchar  (e.g. "2 months", "6 years")
        [MaxLength(100)]
        public string? RecommendedAge { get; set; }

        // ERD: DosageInfo text
        public string? DosageInfo { get; set; }

        // ── Navigation ─────────────────────────────────────
        public ICollection<VaccineEffect> VaccineEffects { get; set; } = new List<VaccineEffect>();
        public ICollection<VaccinationSchedule> VaccinationSchedules { get; set; } = new List<VaccinationSchedule>();
        public ICollection<VaccinationRecord> VaccinationRecords { get; set; } = new List<VaccinationRecord>();
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<AdverseReaction> AdverseReactions { get; set; } = new List<AdverseReaction>();
        public ICollection<VaccineInventory> VaccineInventories { get; set; } = new List<VaccineInventory>();
    }
}