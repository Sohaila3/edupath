namespace EduPath.Models
{
    /// <summary>
    /// Represents an MRS resource associated with a course (domain-specific placeholder).
    /// No business logic here — just a simple entity that can link to a Course.
    /// </summary>
    public class Mrs
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        // Optional link to a Course
        public int? CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
