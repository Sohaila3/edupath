namespace EduPath.DTOs
{
    public class CreateTraineeDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public int DepartmentId { get; set; }
    }
}
