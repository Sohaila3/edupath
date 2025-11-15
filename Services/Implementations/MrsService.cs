using EduPath.DTOs;
using EduPath.Models;
using EduPath.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public class MrsService : IMrsService
    {
        private readonly IMrsRepository _repo;

        public MrsService(IMrsRepository repo)
        {
            _repo = repo;
        }

        public async Task<MrsDto> CreateAsync(CreateMrsDto dto)
        {
            var m = new Mrs { Title = dto.Title, Description = dto.Description, CourseId = dto.CourseId };
            var created = await _repo.AddAsync(m);
            return new MrsDto { Id = created.Id, Title = created.Title, Description = created.Description, CourseId = created.CourseId };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            return true;
        }

        public async Task<List<MrsDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(m => new MrsDto { Id = m.Id, Title = m.Title, Description = m.Description, CourseId = m.CourseId }).ToList();
        }

        public async Task<MrsDto?> GetByIdAsync(int id)
        {
            var m = await _repo.GetByIdAsync(id);
            if (m == null) return null;
            return new MrsDto { Id = m.Id, Title = m.Title, Description = m.Description, CourseId = m.CourseId };
        }

        public async Task<bool> UpdateAsync(int id, CreateMrsDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.CourseId = dto.CourseId;
            await _repo.UpdateAsync(existing);
            return true;
        }
    }
}
