using System.ComponentModel.DataAnnotations;

namespace VaccinationTracker.DAL.Models
{
    public class HealthcareProvider
    {
        [Key]
        public int ProviderID { get; set; }
[Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? Type { get; set; }
        [MaxLength(300)]
        public string? Location { get; set; }
        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(300)]
        public string? Specialties { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(150)]
        public string? WorkingHours { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<VaccinationRecord> VaccinationRecords { get; set; } = new List<VaccinationRecord>();
        public ICollection<VaccineInventory> VaccineInventories { get; set; } = new List<VaccineInventory>();
    }
}