using EduPath.DTOs;
using EduPath.Models;
using EduPath.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public class TraineeService : ITraineeService
    {
        private readonly ITraineeRepository _repo;

        public TraineeService(ITraineeRepository repo)
        {
            _repo = repo;
        }

        public async Task<TraineeDto> CreateAsync(CreateTraineeDto dto)
        {
            var t = new Trainee { FirstName = dto.FirstName, LastName = dto.LastName, DepartmentId = dto.DepartmentId };
            var created = await _repo.AddAsync(t);
            return new TraineeDto { Id = created.Id, FirstName = created.FirstName, LastName = created.LastName, CreatedAt = created.CreatedAt, DepartmentId = created.DepartmentId };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            return true;
        }

        public async Task<List<TraineeDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(t => new TraineeDto { Id = t.Id, FirstName = t.FirstName, LastName = t.LastName, CreatedAt = t.CreatedAt, DepartmentId = t.DepartmentId }).ToList();
        }

        public async Task<TraineeDto?> GetByIdAsync(int id)
        {
            var t = await _repo.GetByIdAsync(id);
            if (t == null) return null;
            return new TraineeDto { Id = t.Id, FirstName = t.FirstName, LastName = t.LastName, CreatedAt = t.CreatedAt, DepartmentId = t.DepartmentId };
        }

        public async Task<bool> UpdateAsync(int id, CreateTraineeDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.DepartmentId = dto.DepartmentId;
            await _repo.UpdateAsync(existing);
            return true;
        }
    }
}
