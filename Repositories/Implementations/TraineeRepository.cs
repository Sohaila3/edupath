using Microsoft.EntityFrameworkCore;
using EduPath.Data;
using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// EF Core implementation of <see cref="ITraineeRepository"/>.
    /// </summary>
    public class TraineeRepository : ITraineeRepository
    {
        private readonly EduPathDbContext _db;

        public TraineeRepository(EduPathDbContext db)
        {
            _db = db;
        }

        public async Task<Trainee> AddAsync(Trainee trainee)
        {
            _db.Trainees.Add(trainee);
            await _db.SaveChangesAsync();
            return trainee;
        }

        public async Task DeleteAsync(Trainee trainee)
        {
            _db.Trainees.Remove(trainee);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Trainee>> GetAllAsync()
        {
            return await _db.Trainees.AsNoTracking().ToListAsync();
        }

        public async Task<Trainee?> GetByIdAsync(int id)
        {
            return await _db.Trainees.FindAsync(id);
        }

        public async Task UpdateAsync(Trainee trainee)
        {
            _db.Trainees.Update(trainee);
            await _db.SaveChangesAsync();
        }
    }
}
