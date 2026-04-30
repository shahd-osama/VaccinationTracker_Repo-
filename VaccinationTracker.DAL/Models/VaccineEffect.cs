using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace VaccinationTracker.DAL.Models
{
    public class VaccineEffect
    {
        // ERD: VaccineID int FK
        public int VaccineID { get; set; }
        [ForeignKey(nameof(VaccineID))]
        public Vaccine? Vaccine { get; set; }

        // ERD: EffectID int FK
        public int EffectID { get; set; }
        [ForeignKey(nameof(EffectID))]
        public VaccineSideEffect? SideEffect { get; set; }
    }
}
 
