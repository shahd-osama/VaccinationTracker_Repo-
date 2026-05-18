using System.ComponentModel.DataAnnotations;
using VaccinationTracker.DAL.Models;

namespace VaccinationTracker.ViewModels
{
    public class VaccinationRecordViewModel
    {
        public int RecordID { get; set; }

        public int ChildID { get; set; }

        public int VaccineID { get; set; }
        public string VaccineName { get; set; } = string.Empty;

        // Populated by AutoMapper from VaccinationRecordDto.ProviderName
        public string ProviderName { get; set; } = string.Empty;
        public int ProviderID { get; set; }
        public HealthcareProvider? Provider { get; set; }
        public Vaccine? Vaccine { get; set; }
        [Required]
        public DateOnly DateGiven { get; set; }

        // "Pending" | "Completed" | "Missed" etc.
        public string Status { get; set; } = "Pending";

    }
}
