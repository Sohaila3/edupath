using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// Repository abstraction for Trainee entity. Provides async CRUD operations.
    /// </summary>
    public interface ITraineeRepository
    {
        Task<List<Trainee>> GetAllAsync();
        Task<Trainee?> GetByIdAsync(int id);
        Task<Trainee> AddAsync(Trainee trainee);
        Task UpdateAsync(Trainee trainee);
        Task DeleteAsync(Trainee trainee);
    }
}
