using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VaccinationTracker.DAL.Models
{
     
    public class ApplicationUser : IdentityUser
    {
      
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
   
        [MaxLength(20)]
        public string? NationalID { get; set; }

      
        [MaxLength(100)]
        public string? City { get; set; }
 
        [MaxLength(250)]
        public string? Address { get; set; }

         
        public int? Age { get; set; }

       
        public ICollection<Child> Children { get; set; } = new List<Child>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }
}