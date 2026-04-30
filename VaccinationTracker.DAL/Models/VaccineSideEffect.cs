using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VaccinationTracker.DAL.Models
{
    /// <summary>
    /// ERD: VaccineSideEffect — lookup table of possible side effects.
    /// </summary>
    public class VaccineSideEffect
    {
        // ERD: EffectID int PK
        [Key]
        public int EffectID { get; set; }

        // ERD: Name varchar
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        // ERD: Description text
        public string? Description { get; set; }

        // ERD: IsCommon boolean
        public bool IsCommon { get; set; } = false;

        // ── Navigation ─────────────────────────────────────
        public ICollection<VaccineEffect> VaccineEffects { get; set; } = new List<VaccineEffect>();
    }
}