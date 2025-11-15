using Microsoft.EntityFrameworkCore;
using EduPath.Data;
using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// EF Core implementation of <see cref="IInstructorRepository"/>.
    /// </summary>
    public class InstructorRepository : IInstructorRepository
    {
        private readonly EduPathDbContext _db;

        public InstructorRepository(EduPathDbContext db)
        {
            _db = db;
        }

        public async Task<Instructor> AddAsync(Instructor instructor)
        {
            _db.Instructors.Add(instructor);
            await _db.SaveChangesAsync();
            return instructor;
        }

        public async Task DeleteAsync(Instructor instructor)
        {
            _db.Instructors.Remove(instructor);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Instructor>> GetAllAsync()
        {
            return await _db.Instructors.AsNoTracking().ToListAsync();
        }

        public async Task<Instructor?> GetByIdAsync(int id)
        {
            return await _db.Instructors.FindAsync(id);
        }

        public async Task UpdateAsync(Instructor instructor)
        {
            _db.Instructors.Update(instructor);
            await _db.SaveChangesAsync();
        }
    }
}
