using System.ComponentModel.DataAnnotations;

namespace CourseAPI.Models.DTOs.Teachers
{
    public class TeacherUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
    }
}
