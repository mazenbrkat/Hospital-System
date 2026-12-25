using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hospital_System.Data;
using Hospital_System.ViewModels;

namespace HospitalSystem.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 3; // عدد الأطباء في كل صفحة

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchName, string? specialization, int page = 1)
        {
            var query = _context.Doctors.AsQueryable();

            // الفلترة حسب الاسم
            if (searchName != null)
            {
                query = query.Where(d => d.Name.Contains(searchName));
            }

            // الفلترة حسب التخصص
            if (specialization != null)
            {
                query = query.Where(d => d.Specialization == specialization);
            }

            // إجمالي الأطباء والتصفح
            int totalDoctors = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalDoctors / (double)PageSize);
            page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

            var doctors = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var specializations = await _context.Doctors
                .Select(d => d.Specialization)
                .Distinct()
                .ToListAsync();

            var viewModel = new DoctorListVM
            {
                Doctors = doctors,
                SearchName = searchName,
                Specialization = specialization,
                AvailableSpecializations = specializations,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(viewModel);
        }
    }
}
