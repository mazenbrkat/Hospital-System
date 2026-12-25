using HospitalSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace Hospital_System.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string PatientName { get; set; } = string.Empty;

        //foreign key to Doctor
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public TimeSpan AppointmentTime { get; set; }
    }
}
