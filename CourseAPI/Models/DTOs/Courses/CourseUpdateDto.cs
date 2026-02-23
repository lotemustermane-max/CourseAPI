using System.ComponentModel.DataAnnotations;

namespace CourseAPI.Models.DTOs.Courses
{
    public class CourseUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int TeacherId { get; set; }
    }
}
