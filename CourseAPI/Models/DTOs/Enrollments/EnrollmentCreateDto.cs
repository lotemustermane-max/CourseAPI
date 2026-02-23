using System.ComponentModel.DataAnnotations;

namespace CourseAPI.Models.DTOs.Enrollments
{
    public class EnrollmentCreateDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }
    }
}
