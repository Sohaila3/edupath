using System;
using System.Collections.Generic;

namespace EduPath.Models
{
    /// <summary>
    /// Represents a trainee (student) enrolled in courses.
    /// </summary>
    public class Trainee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Department relationship
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        // Results (enrollments/grades)
        public ICollection<Result> Results { get; set; } = new List<Result>();
    }
}
