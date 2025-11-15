using Microsoft.EntityFrameworkCore;
using EduPath.Data;
using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// EF Core implementation of <see cref="IResultRepository"/>.
    /// </summary>
    public class ResultRepository : IResultRepository
    {
        private readonly EduPathDbContext _db;

        public ResultRepository(EduPathDbContext db)
        {
            _db = db;
        }

        public async Task<Result> AddAsync(Result result)
        {
            _db.Results.Add(result);
            await _db.SaveChangesAsync();
            return result;
        }

        public async Task DeleteAsync(Result result)
        {
            _db.Results.Remove(result);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Result>> GetAllAsync()
        {
            return await _db.Results.AsNoTracking().ToListAsync();
        }

        public async Task<Result?> GetByIdAsync(int id)
        {
            return await _db.Results.FindAsync(id);
        }

        public async Task UpdateAsync(Result result)
        {
            _db.Results.Update(result);
            await _db.SaveChangesAsync();
        }
    }
}
