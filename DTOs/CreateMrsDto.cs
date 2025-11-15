namespace EduPath.DTOs
{
    public class CreateMrsDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int? CourseId { get; set; }
    }
}
