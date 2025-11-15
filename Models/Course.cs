using System;
using System.Collections.Generic;

namespace EduPath.Models
{
    /// <summary>
    /// Represents a course offered by the academy.
    /// </summary>
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Department relationship
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        // Many-to-many: Courses <-> Instructors
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

        // Results (enrollments / grades) for trainees in this course
        public ICollection<Result> Results { get; set; } = new List<Result>();

        // Optional related resources (Mrs)
        public ICollection<Mrs> MrsItems { get; set; } = new List<Mrs>();
    }
}
