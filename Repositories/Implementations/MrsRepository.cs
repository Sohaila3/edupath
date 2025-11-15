using Microsoft.EntityFrameworkCore;
using EduPath.Data;
using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// EF Core implementation of <see cref="IMrsRepository"/>.
    /// </summary>
    public class MrsRepository : IMrsRepository
    {
        private readonly EduPathDbContext _db;

        public MrsRepository(EduPathDbContext db)
        {
            _db = db;
        }

        public async Task<Mrs> AddAsync(Mrs item)
        {
            _db.MrsItems.Add(item);
            await _db.SaveChangesAsync();
            return item;
        }

        public async Task DeleteAsync(Mrs item)
        {
            _db.MrsItems.Remove(item);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Mrs>> GetAllAsync()
        {
            return await _db.MrsItems.AsNoTracking().ToListAsync();
        }

        public async Task<Mrs?> GetByIdAsync(int id)
        {
            return await _db.MrsItems.FindAsync(id);
        }

        public async Task UpdateAsync(Mrs item)
        {
            _db.MrsItems.Update(item);
            await _db.SaveChangesAsync();
        }
    }
}
