using EduPath.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto?> GetByUsernameAsync(string username);
        Task<UserDto?> CreateAsync(string username, string email, string password, string? role = null);
        Task<bool> UpdateAsync(int id, string? email = null);
        Task<bool> DeleteAsync(int id);
    }
}
