using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VaccinationTracker.DAL.Models
{
    public enum VaccinationStatus
    {
        Scheduled,
        Completed,
        Missed,
        Overdue ,
        Pending
    }

    public class VaccinationRecord
    {
        [Key]
        public int RecordID { get; set; }
         [Required]
        public int ChildID { get; set; }
        [ForeignKey(nameof(ChildID))]
        public Child? Child { get; set; }
        [Required]
        public int VaccineID { get; set; }
        [ForeignKey(nameof(VaccineID))]
        public Vaccine? Vaccine { get; set; }
        [Required]
        public int ProviderID { get; set; }
        [ForeignKey(nameof(ProviderID))]
        public HealthcareProvider? Provider { get; set; }
        [Required]
        public DateOnly DateGiven { get; set; }
        public string? GivenBy { get; set; }
        public string? BatchNumber { get; set; }
        public string Status { get; set; } = "Pending";
    }
}