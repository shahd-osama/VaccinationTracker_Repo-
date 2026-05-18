using System.ComponentModel.DataAnnotations;

namespace VaccinationTracker.ViewModels
{
    public class ProfileViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone")]
        public string? Phone { get; set; }

        [MaxLength(20)]
        [Display(Name = "National ID")]
        public string? NationalID { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly? DateOfBirth { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [Range(1, 120)]
        public int? Age { get; set; }

        [MaxLength(150)]
        [Display(Name = "Emergency Contact Name")]
        public string? EmergencyContactName { get; set; }

        [Phone]
        [Display(Name = "Emergency Contact Phone")]
        public string? EmergencyContactPhone { get; set; }

        [MaxLength(500)]
        [Display(Name = "Family Notes")]
        public string? FamilyNotes { get; set; }

        public string? ProfileImageUrl { get; set; }

        public bool NotifyByEmail { get; set; } = true;
        public bool NotifyBySms { get; set; }
        public bool NotifyAppointmentReminders { get; set; } = true;
        public bool NotifyVaccinationUpdates { get; set; } = true;
        public bool ShareDataWithProviders { get; set; } = true;

        public int ChildrenCount { get; set; }
    }
}
