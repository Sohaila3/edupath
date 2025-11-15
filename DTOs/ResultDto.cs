using System;

namespace EduPath.DTOs
{
    public class ResultDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int TraineeId { get; set; }
        public double? Score { get; set; }
        public string? Grade { get; set; }
        public DateTime DateRecorded { get; set; }
    }
}
