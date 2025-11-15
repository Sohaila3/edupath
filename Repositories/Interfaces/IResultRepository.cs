using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// Repository abstraction for Result entity. Provides async CRUD operations.
    /// </summary>
    public interface IResultRepository
    {
        Task<List<Result>> GetAllAsync();
        Task<Result?> GetByIdAsync(int id);
        Task<Result> AddAsync(Result result);
        Task UpdateAsync(Result result);
        Task DeleteAsync(Result result);
    }
}
