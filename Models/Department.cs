using System.Collections.Generic;

namespace EduPath.Models
{
    /// <summary>
    /// Represents an academic department (for example: Computer Science, Mathematics).
    /// </summary>
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        // Navigation properties
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public ICollection<Trainee> Trainees { get; set; } = new List<Trainee>();
    }
}
