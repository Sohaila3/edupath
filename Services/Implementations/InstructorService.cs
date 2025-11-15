using EduPath.DTOs;
using EduPath.Models;
using EduPath.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IInstructorRepository _repo;

        public InstructorService(IInstructorRepository repo)
        {
            _repo = repo;
        }

        public async Task<InstructorDto> CreateAsync(CreateInstructorDto dto)
        {
            var i = new Instructor { FirstName = dto.FirstName, LastName = dto.LastName, DepartmentId = dto.DepartmentId };
            var created = await _repo.AddAsync(i);
            return new InstructorDto { Id = created.Id, FirstName = created.FirstName, LastName = created.LastName, DepartmentId = created.DepartmentId };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            return true;
        }

        public async Task<List<InstructorDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(i => new InstructorDto { Id = i.Id, FirstName = i.FirstName, LastName = i.LastName, DepartmentId = i.DepartmentId }).ToList();
        }

        public async Task<InstructorDto?> GetByIdAsync(int id)
        {
            var i = await _repo.GetByIdAsync(id);
            if (i == null) return null;
            return new InstructorDto { Id = i.Id, FirstName = i.FirstName, LastName = i.LastName, DepartmentId = i.DepartmentId };
        }

        public async Task<bool> UpdateAsync(int id, CreateInstructorDto dto)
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
