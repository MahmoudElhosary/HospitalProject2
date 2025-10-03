using HospitalProject.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace HospitalProject.Controllers
{
    public class AppointmentController : Controller
    {
        private static List<AppointmentViewModel> reservations = new List<AppointmentViewModel>();

        public IActionResult BookAppointment()
        {
            var doctors = new List<DoctorViewModel>
            {
                new DoctorViewModel { Id = 1, Name = "Dr. Ahmed Ali", Specialization = "Cardiology", ImageUrl = "doctor3.jpg" },
                new DoctorViewModel { Id = 2, Name = "Dr. Sara Hassan", Specialization = "Pediatrics", ImageUrl = "doctor6.jpg" },
                new DoctorViewModel { Id = 3, Name = "Dr. Omar Youssef", Specialization = "Surgery", ImageUrl = "doctor1.jpg" }
            };
            return View(doctors);
        }

        [HttpPost]
        public IActionResult CompleteAppointment(AppointmentViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.DoctorName = GetDoctorName(model.DoctorId);
                reservations.Add(model);
                return RedirectToAction("ReservationsManagement");
            }
            return View(model);
        }

        public IActionResult CompleteAppointment(int doctorId)
        {
            var doctorName = GetDoctorName(doctorId);
            var model = new AppointmentViewModel { DoctorId = doctorId, DoctorName = doctorName };
            return View(model);
        }

        public IActionResult ReservationsManagement() => View(reservations);

        private string GetDoctorName(int id)
        {
            return id switch
            {
                1 => "Dr. Ahmed Ali",
                2 => "Dr. Sara Hassan",
                3 => "Dr. Omar Youssef",
                _ => "Unknown"
            };
        }
    }
}
