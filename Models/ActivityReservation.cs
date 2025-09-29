using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ActivityReservation
    {
        public int Id { get; set; } // Primary Key

        [Required]
        [Display(Name = "Name of Organization")]
        public string Organization { get; set; }

        [Required]
        [Display(Name = "Activity Title")]
        public string ActivityTitle { get; set; }

        [Required]
        public string Venue { get; set; }

        [Required]
        [Display(Name = "Date Needed")]
        [DataType(DataType.Date)]
        public DateTime DateNeeded { get; set; }

        [Required]
        [Display(Name = "Time From")]
        [DataType(DataType.Time)]
        public DateTime TimeFrom { get; set; }

        [Required]
        [Display(Name = "Time To")]
        [DataType(DataType.Time)]
        public DateTime TimeTo { get; set; }

        [Required]
        public string Participants { get; set; }

        public string Speaker { get; set; }

        [Display(Name = "Purpose / Objective")]
        public string Purpose { get; set; }

        [Display(Name = "Equipment & Other Facilities Needed")]
        public string Equipment { get; set; }

        [Display(Name = "Nature of Activity")]
        public string Nature { get; set; }

        [Display(Name = "Source of Funds")]
        public string Funds { get; set; }
    }
}
