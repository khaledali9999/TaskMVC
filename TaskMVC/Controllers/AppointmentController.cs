using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskMVC.Data;
using TaskMVC.Models;

namespace TaskMVC.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult ReservationsManagement()
        {
            var appointment = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .ToList();

            return View("~/Views/Appointment/ReservationsManagement.cshtml", appointment);
        }

        [HttpGet]
        public IActionResult BookAppointment(int page = 1, int pageSize = 4)
        {
            
            var doctors = _context.Doctors.ToList() ?? new List<Doctor>();
            var patients = _context.Patients.ToList() ?? new List<Patient>();

           
            int totalDoctors = doctors.Count;
            int totalPages = (int)Math.Ceiling((double)totalDoctors / pageSize);


            var doctorsPage = doctors
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

           
            ViewBag.Doctors = doctorsPage;   
            ViewBag.Patients = patients;     
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View();
        }

        [HttpGet]
        public IActionResult Book(int doctorId)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == doctorId);
            if (doctor == null) return NotFound();

            ViewBag.Doctor = doctor;
            return View();
        }

        [HttpPost]
        public IActionResult Book(int doctorId, string patientName, DateTime appointmentDate)
        {
            if (string.IsNullOrWhiteSpace(patientName))
            {
                TempData["Error"] = "Please enter patient name.";
                return RedirectToAction("Book", new { doctorId });
            }

           
            var patient = _context.Patients.FirstOrDefault(p => p.Name == patientName);
            if (patient == null)
            {
                patient = new Patient { Name = patientName };
                _context.Patients.Add(patient);
                _context.SaveChanges();
            }

           
            var appointment = new Appointment
            {
                DoctorId = doctorId,
                PatientId = patient.Id,
                AppointmentDate = appointmentDate,
                Status = "Booked"
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            TempData["Success"] = "Appointment booked successfully!";
            return RedirectToAction("BookAppointment");
        }


      
        [HttpGet]
        public IActionResult CompleteAppointment(int id)
        {
            var appointment = _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefault(a => a.Id == id);

            if (appointment == null) return NotFound();

            return View(appointment);
        }

        [HttpPost]
        public IActionResult CompleteAppointmentConfirmed(int id)
        {
            var appointment = _context.Appointments.Find(id);
            if (appointment != null)
            {
                appointment.Status = "Booked"; 
                _context.SaveChanges();
            }

            return RedirectToAction("ReservationsManagement");
        }
    }
}
