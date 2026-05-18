using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VaccinationTracker.DAL.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentID { get; set; }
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
        public DateOnly Date { get; set; }
        public TimeOnly? Time { get; set; }
        [MaxLength(50)]
        public string Status { get; set; } = "Pending";
        public string? Note { get; set; }
    }
}