using System.ComponentModel.DataAnnotations;

namespace VaccinationTracker.ViewModels
{
    public class HealthcareProviderViewModel
    {
        public int ProviderID { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Type { get; set; }

        public string? Location { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public string? Specialties { get; set; }

        public string? Description { get; set; }

        public string? WorkingHours { get; set; }
    }
}
