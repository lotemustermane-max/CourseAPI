namespace CourseAPI.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        // Foreign key
        public int TeacherId { get; set; }

        // Navigation property
        public Teacher Teacher { get; set; }
    }
}
