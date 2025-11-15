namespace EduPath.DTOs
{
    public class CreateResultDto
    {
        public int CourseId { get; set; }
        public int TraineeId { get; set; }
        public double? Score { get; set; }
        public string? Grade { get; set; }
    }
}
