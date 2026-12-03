using System.ComponentModel.DataAnnotations;

namespace GolfCast_JacksonWilliams_MIST450sec1.Models
{
    public class GolfCourse
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [Display(Name = "Course Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Course Type")]
        public string CourseType { get; set; } = string.Empty;

        public int Holes { get; set; }

        public int Par { get; set; }

        [Display(Name = "Green Fee")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal? GreenFee { get; set; }
    }
}