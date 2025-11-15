using EduPath.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public interface IInstructorService
    {
        Task<List<InstructorDto>> GetAllAsync();
        Task<InstructorDto?> GetByIdAsync(int id);
        Task<InstructorDto> CreateAsync(CreateInstructorDto dto);
        Task<bool> UpdateAsync(int id, CreateInstructorDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
