using Microsoft.EntityFrameworkCore;
using EduPath.Data;
using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// EF Core implementation of <see cref="ICourseRepository"/> using <see cref="EduPathDbContext"/>.
    /// </summary>
    public class CourseRepository : ICourseRepository
    {
        private readonly EduPathDbContext _db;

        public CourseRepository(EduPathDbContext db)
        {
            _db = db;
        }

        public async Task<Course> AddAsync(Course course)
        {
            _db.Courses.Add(course);
            await _db.SaveChangesAsync();
            return course;
        }

        public async Task DeleteAsync(Course course)
        {
            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _db.Courses.AsNoTracking().OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _db.Courses.FindAsync(id);
        }

        public async Task UpdateAsync(Course course)
        {
            _db.Courses.Update(course);
            await _db.SaveChangesAsync();
        }
    }
}
