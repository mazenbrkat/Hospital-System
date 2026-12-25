using System.ComponentModel.DataAnnotations;

namespace Hospital_System.ViewModels
{
    public class BookAppointmentVM
    {
        public int DoctorId { get; set; }
        public string? DoctorName { get; set; } 
        public string? Specialization { get; set; } 
        public string? DoctorImage { get; set; } 

        [Required]
        public string PatientName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; } = DateTime.Today;

        [Required]
        public TimeSpan AppointmentTime { get; set; }
    }
}
