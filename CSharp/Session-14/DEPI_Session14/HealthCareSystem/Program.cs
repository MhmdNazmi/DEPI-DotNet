using HealthCareSystem.Data;
using HealthCareSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthCareSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Sample Entities Setup
            var patient = new Patient
            {
                Name = "Omar Hassan",
                DateOfBirth = new DateTime(1998, 4, 15)
            };

            var doctor = new Doctor
            {
                Name = "Dr. Mona Youssef",
                Specialization = "Cardiology"
            };

            var appointment = new Appointment
            {
                Patient = patient,
                Doctor = doctor,
                AppointmentDate = DateTime.UtcNow.AddDays(3)
            };
            #endregion

            #region DbContext Operations
            using var dbContext = new ApplicationDbContext();

            //dbContext.Patients.Add(patient);
            //dbContext.Doctors.Add(doctor);
            //dbContext.Appointments.Add(appointment);
            //dbContext.SaveChanges();

            //var appointments = dbContext.Appointments
            //    .Include(a => a.Patient)
            //    .Include(a => a.Doctor)
            //    .ToList();

            Console.WriteLine("Health Care System EF Core Model Configured.");
            Console.WriteLine($"Sample Appointment: {appointment.Patient.Name} with {appointment.Doctor.Name} ({appointment.Doctor.Specialization})");
            #endregion
        }
    }
}
