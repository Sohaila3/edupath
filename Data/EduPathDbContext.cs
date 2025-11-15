using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using EduPath.Models;

namespace EduPath.Data
{
    public class EduPathDbContext : IdentityDbContext<User, Role, int>
    {
        public EduPathDbContext(DbContextOptions<EduPathDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Trainee> Trainees { get; set; } = null!;
        public DbSet<Instructor> Instructors { get; set; } = null!;
        public DbSet<Result> Results { get; set; } = null!;
        public DbSet<Mrs> MrsItems { get; set; } = null!;
    }
}
