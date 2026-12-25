using Hospital_System.Data;
using Hospital_System.Models;
using Hospital_System.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all appointments with doctor details
        public async Task<IActionResult> Index()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToListAsync();

            return View(appointments);
        }

        // Display the booking form for a specific doctor
        public async Task<IActionResult> Book(int doctorId)
        {
            var doctor = await _context.Doctors.FindAsync(doctorId);
            if (doctor == null) return NotFound();

            var viewModel = new BookAppointmentVM
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.Name,
                Specialization = doctor.Specialization,
                DoctorImage = doctor.Image,
                AppointmentDate = DateTime.Today.AddDays(1)
            };

            return View(viewModel);
        }

        // Display the booking form for a specific doctor with pre-filled data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(BookAppointmentVM model)
        {
            var doctor = await _context.Doctors.FindAsync(model.DoctorId);
            if (doctor == null) return NotFound();

            model.DoctorName = doctor.Name;
            model.Specialization = doctor.Specialization;
            model.DoctorImage = doctor.Image;

            // Date validation: only allow booking from Sunday to Thursday
            var day = model.AppointmentDate.DayOfWeek;
            if (day == DayOfWeek.Friday || day == DayOfWeek.Saturday)
            {
                ModelState.AddModelError("AppointmentDate", "الحجز متاح فقط من يوم الأحد إلى الخميس.");
            }

            // Date validation: only allow booking for future dates
            var time = model.AppointmentTime;
            var startTime = new TimeSpan(9, 0, 0);
            var endTime = new TimeSpan(16, 30, 0);

            if (time < startTime || time > endTime || (time.Minutes != 0 && time.Minutes != 30))
            {
                ModelState.AddModelError("AppointmentTime", "الأوقات المتاحة للحجز بين 09:00 ص و 04:30 م بفترات 30 دقيقة.");
            }

            // Date validation: check if the doctor already has an appointment at the same date and time
            bool isAlreadyBooked = await _context.Appointments.AnyAsync(a =>
                a.DoctorId == model.DoctorId &&
                a.AppointmentDate.Date == model.AppointmentDate.Date &&
                a.AppointmentTime == model.AppointmentTime);

            if (isAlreadyBooked)
            {
                ModelState.AddModelError("", "هذا الطبيب لديه موعد محجوز بالفعل في نفس التاريخ والوقت المختار.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // save the appointment to the database
            var appointment = new Appointment
            {
                PatientName = model.PatientName,
                DoctorId = model.DoctorId,
                AppointmentDate = model.AppointmentDate.Date,
                AppointmentTime = model.AppointmentTime
            };

            _context.Appointments.Add(appointment);

            await _context.SaveChangesAsync();

            var savedAppointment = await _context.Appointments
                .OrderByDescending(a => a.Id)
                .FirstOrDefaultAsync();

            TempData["SuccessMessage"] =
                $"Saved Appointment ID: {savedAppointment?.Id}";



            return RedirectToAction(nameof(Index));
        }
    }
}
