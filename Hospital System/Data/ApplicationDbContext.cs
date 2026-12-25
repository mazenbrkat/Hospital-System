
using Hospital_System.Models;
using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace Hospital_System.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Relationship
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);


            // Seed Doctors Data
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor
                {
                    Id = 1,
                    Name = "Ahmed Mohamed",
                    Specialization = "Cardiology",
                    Image = "doctor1.jpg"
                },
                new Doctor
                {
                    Id = 2,
                    Name = "Mahmoud Ali",
                    Specialization = "Dermatology",
                    Image = "doctor2.jpg"
                },
                new Doctor
                {
                    Id = 3,
                    Name = "Omar Hassan",
                    Specialization = "Pediatrics",
                    Image = "doctor3.jpg"
                },
                new Doctor
                {
                    Id = 4,
                    Name = "Mina Ibrahim",
                    Specialization = "Neurology",
                    Image = "doctor4.jpg"
                },
                new Doctor
                {
                    Id = 5,
                    Name = "Khaled Mostafa",
                    Specialization = "Orthopedics",
                    Image = "doctor5.jpg"
                }
            );


            // Seed Appointments Data
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment
                {
                    Id = 1,
                    PatientName = "Mohamed Ali",
                    DoctorId = 1,
                    AppointmentDate = new DateTime(2026, 12, 26),
                    AppointmentTime = new TimeSpan(10, 0, 0)
                },
                new Appointment
                {
                    Id = 2,
                    PatientName = "Ahmed Samir",
                    DoctorId = 2,
                    AppointmentDate = new DateTime(2026, 12, 27),
                    AppointmentTime = new TimeSpan(11, 30, 0)
                },
                new Appointment
                {
                    Id = 3,
                    PatientName = "Mariam Hassan",
                    DoctorId = 3,
                    AppointmentDate = new DateTime(2026, 12, 28),
                    AppointmentTime = new TimeSpan(12, 0, 0)
                },
                new Appointment
                {
                    Id = 4,
                    PatientName = "Nour Mohamed",
                    DoctorId = 4,
                    AppointmentDate = new DateTime(2026, 12, 29),
                    AppointmentTime = new TimeSpan(14, 0, 0)
                },
                new Appointment
                {
                    Id = 5,
                    PatientName = "Ali Ibrahim",
                    DoctorId = 5,
                    AppointmentDate = new DateTime(2026, 12, 30),
                    AppointmentTime = new TimeSpan(16, 0, 0)
                }
            );
        }
    }
}

