using EduPath.DTOs;
using EduPath.Models;
using EduPath.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduPath.Services
{
    /// <summary>
    /// Department business logic and DTO mapping.
    /// </summary>
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;

        public DepartmentService(IDepartmentRepository repo)
        {
            _repo = repo;
        }

        public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
        {
            var dep = new Department { Name = dto.Name, Description = dto.Description };
            var created = await _repo.AddAsync(dep);
            return new DepartmentDto { Id = created.Id, Name = created.Name, Description = created.Description };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            return true;
        }

        public async Task<List<DepartmentDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(d => new DepartmentDto { Id = d.Id, Name = d.Name, Description = d.Description }).ToList();
        }

        public async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            if (d == null) return null;
            return new DepartmentDto { Id = d.Id, Name = d.Name, Description = d.Description };
        }

        public async Task<bool> UpdateAsync(int id, CreateDepartmentDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            existing.Name = dto.Name;
            existing.Description = dto.Description;
            await _repo.UpdateAsync(existing);
            return true;
        }
    }
}
