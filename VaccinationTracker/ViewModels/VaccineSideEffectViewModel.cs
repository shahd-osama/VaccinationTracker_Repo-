namespace VaccinationTracker.ViewModels
{
    public class VaccineSideEffectViewModel
    {
        public int EffectID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCommon { get; set; }
    }
}