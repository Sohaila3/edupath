using System;

namespace EduPath.DTOs
{
    public class TraineeDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public int DepartmentId { get; set; }
    }
}
