using System;

namespace EduPath.Models
{
    /// <summary>
    /// Represents a trainee's result/grade for a given course (enrollment record).
    /// </summary>
    public class Result
    {
        public int Id { get; set; }

        // Course relationship
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        // Trainee relationship
        public int TraineeId { get; set; }
        public Trainee? Trainee { get; set; }

        // Grade fields
        public double? Score { get; set; }
        public string? Grade { get; set; }
        public DateTime DateRecorded { get; set; } = DateTime.UtcNow;
    }
}
