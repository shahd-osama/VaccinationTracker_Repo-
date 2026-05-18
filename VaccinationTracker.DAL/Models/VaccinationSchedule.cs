using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VaccinationTracker.DAL.Models
{
    public class VaccinationSchedule
    {
        [Key]
        public int ScheduleID { get; set; }
 [Required]
        public int VaccineID { get; set; }
        [ForeignKey(nameof(VaccineID))]
        public Vaccine? Vaccine { get; set; }
        [Required, MaxLength(100)]
        public string AgeStage { get; set; } = string.Empty;
        public int DoseNumber { get; set; }
    }
}