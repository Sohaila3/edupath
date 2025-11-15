using EduPath.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllAsync();
        Task<RoleDto?> GetByIdAsync(int id);
            Task<RoleDto?> GetByNameAsync(string name);
            Task<RoleDto?> CreateAsync(RoleDto dto);
            Task<bool> UpdateAsync(int id, RoleDto dto);
            Task<bool> DeleteAsync(int id);
    }
}
