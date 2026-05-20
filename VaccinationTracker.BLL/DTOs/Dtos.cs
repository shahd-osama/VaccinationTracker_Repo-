using System.ComponentModel.DataAnnotations;

namespace VaccinationTracker.BLL.DTOs
{
    // ── User (ApplicationUser) ─────────────────────────────────
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? NationalID { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public int? Age { get; set; }
    }

    // ── Child ──────────────────────────────────────────────────
    public class ChildDto
    {
        public int ChildID { get; set; }
        public string UserID { get; set; } = string.Empty;
        public string? ParentName { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? NationalID { get; set; }
        public bool HasDiseases { get; set; }
        public string? DiseasesDescription { get; set; }
    }

    // ── Vaccine ────────────────────────────────────────────────
    public class VaccineDto
    {
        public int VaccineID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? RecommendedAge { get; set; }
        public string? DosageInfo { get; set; }
    }

    // ── VaccineSideEffect ──────────────────────────────────────
    public class VaccineSideEffectDto
    {
        public int EffectID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCommon { get; set; }
    }

    // ── VaccinationSchedule ────────────────────────────────────
    public class VaccinationScheduleDto
    {
        public int ScheduleID { get; set; }
        public int VaccineID { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public string AgeStage { get; set; } = string.Empty;
        public int DoseNumber { get; set; }
    }

    // ── HealthcareProvider ─────────────────────────────────────
    public class HealthcareProviderDto
    {
        public int ProviderID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Type { get; set; }
        public string? Location { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Specialties { get; set; }
        public string? Description { get; set; }
        public string? WorkingHours { get; set; }
    }

    // ── Appointment ────────────────────────────────────────────
    public class AppointmentDto
    {
        public int AppointmentID { get; set; }
        public int ChildID { get; set; }
        public string ChildName { get; set; } = string.Empty;
        public int VaccineID { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public int ProviderID { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public TimeOnly? Time { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Note { get; set; } 
        public string? ParentName { get; set; } 
    }



    // ── VaccinationRecord ──────────────────────────────────────
    public class VaccinationRecordDto
    {
        public int RecordID { get; set; }
        public int ChildID { get; set; }
        public string ChildName { get; set; } = string.Empty;
        public int VaccineID { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public int ProviderID { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public DateOnly DateGiven { get; set; }
        public string? GivenBy { get; set; }
        public string? BatchNumber { get; set; }

        public string Status { get; set; } = "Pending";
        public string? ParentName { get; set; } 
    }

    // ── Notification ───────────────────────────────────────────
    public class NotificationDto
    {
        public int NotificationID { get; set; }
        public string UserID { get; set; } = string.Empty;
        public string? Message { get; set; }
        public DateOnly Date { get; set; }
        public string? Type { get; set; }
    }

    // ── AdverseReaction ────────────────────────────────────────
    public class AdverseReactionDto
    {
        public int ReactionID { get; set; }
        public int ChildID { get; set; }
        public string ChildName { get; set; } = string.Empty;
        public int VaccineID { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly Date { get; set; }
        public string? ParentName { get; set; }
        public string Status { get; set; } = "Reported";
    }

    // ── VaccineInventory ───────────────────────────────────────
    public class VaccineInventoryDto
    {
        public int InventoryID { get; set; }
        public int VaccineID { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public int ProviderID { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    // ── Complaint ──────────────────────────────────────────────
    public class ComplaintDto
    {
        public int ComplaintID { get; set; }
        public string UserID { get; set; } = string.Empty;
        public string UserName { get; set; }
        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }
        public string Status { get; set; } = "Open";
        public DateTime Date { get; set; }
    }

    // ── Awareness ──────────────────────────────────────────────
    public class AwarenessDto
    {
        public int ID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Body { get; set; }
        public string? Category { get; set; }
        public string? Tags { get; set; }
        public string? MediaUrl { get; set; }
        public string Status { get; set; } = "Draft";
    }
}