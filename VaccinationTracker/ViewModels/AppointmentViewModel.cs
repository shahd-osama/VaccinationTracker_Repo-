using VaccinationTracker.DAL.Models;

namespace VaccinationTracker.ViewModels
{
    public class AppointmentViewModel
    {
        public int AppointmentID { get; set; }

        public int ChildID { get; set; }

        public string? ChildName { get; set; }
        public int VaccineID { get; set; }
        public Vaccine? Vaccine { get; set; }
        public int ProviderID { get; set; }
        public HealthcareProvider? Provider { get; set; }
        public DateOnly Date { get; set; }

        public TimeOnly? Time { get; set; }

        public string Status { get; set; } = "Pending";
         
        public string? ParentName { get; set; }
        public string? VaccineName { get; set; }
        public string? ProviderName { get; set; }
        public string? Note { get; set; }
    }
}
