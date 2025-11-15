using EduPath.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public interface IMrsService
    {
        Task<List<MrsDto>> GetAllAsync();
        Task<MrsDto?> GetByIdAsync(int id);
        Task<MrsDto> CreateAsync(CreateMrsDto dto);
        Task<bool> UpdateAsync(int id, CreateMrsDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
