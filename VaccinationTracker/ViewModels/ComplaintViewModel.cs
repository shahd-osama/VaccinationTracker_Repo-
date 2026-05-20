using System.ComponentModel.DataAnnotations;
using VaccinationTracker.DAL.Models;

namespace VaccinationTracker.ViewModels
{
    public class ComplaintViewModel
    {
        public int ComplaintID { get; set; }
        public ApplicationUser? User { get; set; }

        public string? UserName { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }
        [MaxLength(50)]
        public string Status { get; set; } = "Open";
        public DateTime Date { get; set; }
    }
}
