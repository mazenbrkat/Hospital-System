using HospitalSystem.Models;

namespace Hospital_System.ViewModels
{
    public class DoctorListVM
    {
        public IEnumerable<Doctor> Doctors { get; set; } 

        // معايير الفلترة
        public string? SearchName { get; set; }
        public string? Specialization { get; set; }
        public IEnumerable<string> AvailableSpecializations { get; set; } 

        // التصفح (Pagination)
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
