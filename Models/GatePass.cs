using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class GatePass
    {
        public int Id { get; set; }

        // Personal Information
        [Required]
        public string FullName { get; set; }
        public string Address { get; set; }
        public string StaffType { get; set; }
        public string Department { get; set; }
        public string CourseYear { get; set; }
        public DateTime DateApplied { get; set; }

        // Vehicle Information
        public string VehiclePlateNo { get; set; }
        public string VehicleType { get; set; }
        public string Maker { get; set; }
        public string Color { get; set; }
        public DateTime RegistrationExpiryDate { get; set; }

        // File Upload (just saving file path)
        public string AttachedStudyLoadAndRegistration { get; set; }
    }
}
