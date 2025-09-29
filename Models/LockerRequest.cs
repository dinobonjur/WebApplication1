using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Add this for [NotMapped]
using Microsoft.AspNetCore.Http;

namespace WebApplication1.Models
{
    public class LockerRequest
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [Display(Name = "ID Number")]
        public string IdNumber { get; set; }

        [Required]
        [Display(Name = "Locker Number")]
        public string LockerNumber { get; set; }

        [Required]
        public string Semester { get; set; }

        [Required]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; }

        [NotMapped]  // Tells EF Core to ignore this property
        [Display(Name = "Attached Study Load and Registration")]
        public IFormFile? Attachment { get; set; }

        // Optional: store the file name or path in the database
        public string? AttachmentPath { get; set; }
    }
}
