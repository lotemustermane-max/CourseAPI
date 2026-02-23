using System.ComponentModel.DataAnnotations;

namespace CourseAPI.Models.DTOs.Enrollments
{
    public class EnrollmentUpdateDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }
    }
}
