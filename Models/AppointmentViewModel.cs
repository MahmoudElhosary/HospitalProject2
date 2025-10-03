using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalProject.Models
{
    public class AppointmentViewModel
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }

        [Required]
        public string PatientName { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public TimeSpan AppointmentTime { get; set; }
    }
}
