using System.Collections.Generic;

namespace EduPath.Models
{
    /// <summary>
    /// Represents an instructor (teacher) who can teach one or more courses.
    /// </summary>
    public class Instructor
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        // Department relationship
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        // Many-to-many with Course (EF Core will create the join table automatically)
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
