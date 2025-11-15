using Microsoft.EntityFrameworkCore;
using EduPath.Data;
using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// EF Core implementation of <see cref="IDepartmentRepository"/> using <see cref="EduPathDbContext"/>.
    /// </summary>
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly EduPathDbContext _db;

        public DepartmentRepository(EduPathDbContext db)
        {
            _db = db;
        }

        public async Task<Department> AddAsync(Department department)
        {
            _db.Departments.Add(department);
            await _db.SaveChangesAsync();
            return department;
        }

        public async Task DeleteAsync(Department department)
        {
            _db.Departments.Remove(department);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Department>> GetAllAsync()
        {
            return await _db.Departments.AsNoTracking().ToListAsync();
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _db.Departments.FindAsync(id);
        }

        public async Task UpdateAsync(Department department)
        {
            _db.Departments.Update(department);
            await _db.SaveChangesAsync();
        }
    }
}
