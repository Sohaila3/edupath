using EduPath.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// Repository abstraction for Mrs entity. Provides async CRUD operations.
    /// </summary>
    public interface IMrsRepository
    {
        Task<List<Mrs>> GetAllAsync();
        Task<Mrs?> GetByIdAsync(int id);
        Task<Mrs> AddAsync(Mrs item);
        Task UpdateAsync(Mrs item);
        Task DeleteAsync(Mrs item);
    }
}
