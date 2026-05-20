namespace VaccinationTracker.ViewModels
{
    public class AwarenessViewModel
    {
        public int ID { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Body { get; set; }

        public string? Category { get; set; }

        public string? MediaUrl { get; set; }
        
        public string Status { get; set; } = "Draft";
    }
}
