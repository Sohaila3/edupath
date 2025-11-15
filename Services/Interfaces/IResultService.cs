using EduPath.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public interface IResultService
    {
        Task<List<ResultDto>> GetAllAsync();
        Task<ResultDto?> GetByIdAsync(int id);
        Task<ResultDto> CreateAsync(CreateResultDto dto);
        Task<bool> UpdateAsync(int id, CreateResultDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
