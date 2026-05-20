using System.ComponentModel.DataAnnotations;
using VaccinationTracker.DAL.Models;

namespace VaccinationTracker.ViewModels
{
    public class VaccinationRecordViewModel
    {
        public int RecordID { get; set; }
        public int ChildID { get; set; }
        public string? ChildName { get; set; }
        public string? ParentName { get; set; }
        public int VaccineID { get; set; }
        public string? VaccineName { get; set; }
        public int? ProviderID { get; set; }
        public string? ProviderName { get; set; }
        public DateOnly DateGiven { get; set; }
        public string? GivenBy { get; set; }
        public string? BatchNumber { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
    }
    //public class VaccinationRecordViewModel
    //{
    //    public int RecordID { get; set; }

    //    public int ChildID { get; set; }

    //    public int VaccineID { get; set; }
    //    public string VaccineName { get; set; } = string.Empty;

    //    // Populated by AutoMapper from VaccinationRecordDto.ProviderName
    //    public string ProviderName { get; set; } = string.Empty;
    //    public int ProviderID { get; set; }
    //    public HealthcareProvider? Provider { get; set; }
    //    public Vaccine? Vaccine { get; set; }
    //    [Required]
    //    public DateOnly DateGiven { get; set; }

    //    // "Pending" | "Completed" | "Missed" etc.
    //    public string Status { get; set; } = "Pending";

    //}
}
