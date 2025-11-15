using EduPath.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public interface ITraineeService
    {
        Task<List<TraineeDto>> GetAllAsync();
        Task<TraineeDto?> GetByIdAsync(int id);
        Task<TraineeDto> CreateAsync(CreateTraineeDto dto);
        Task<bool> UpdateAsync(int id, CreateTraineeDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
