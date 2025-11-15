namespace EduPath.DTOs
{
    public class MrsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int? CourseId { get; set; }
    }
}
