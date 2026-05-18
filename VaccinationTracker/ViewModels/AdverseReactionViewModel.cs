using VaccinationTracker.DAL.Models;

namespace VaccinationTracker.ViewModels
{
    public class AdverseReactionViewModel
    {
        public int ReactionID { get; set; }

        public int ChildID { get; set; }

        public int VaccineID { get; set; }


        public Vaccine? Vaccine { get; set; }
        public Child? Child { get; set; }
        public string? Description { get; set; }

        public DateOnly Date { get; set; }

        public string Status { get; set; } = "Reported";
    }
}
