using Hospital_System.Models;
using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } 

        [Required]
        [StringLength(100)]
        public string Specialization { get; set; }

        public string Image { get; set; } 

        // العلاقة مع جدول المواعيد
        public ICollection<Appointment> Appointments { get; set; } 
    }
}
