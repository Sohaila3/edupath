using EduPath.DTOs;
using EduPath.Models;
using EduPath.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repo;

        public RoleService(IRoleRepository repo)
        {
            _repo = repo;
        }

        public async Task<RoleDto?> CreateAsync(RoleDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name)) return null;
            var existing = await _repo.GetByNameAsync(dto.Name);
            if (existing != null) return new RoleDto { Id = existing.Id, Name = existing.Name };
            var role = new Role { Name = dto.Name };
            var res = await _repo.CreateAsync(role);
            if (!res.Succeeded) return null;
            return new RoleDto { Id = role.Id, Name = role.Name };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            var res = await _repo.DeleteAsync(existing);
            return res.Succeeded;
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(r => new RoleDto { Id = r.Id, Name = r.Name }).ToList();
        }

        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return null;
            return new RoleDto { Id = r.Id, Name = r.Name };
        }

        public async Task<RoleDto?> GetByNameAsync(string name)
        {
            var r = await _repo.GetByNameAsync(name);
            if (r == null) return null;
            return new RoleDto { Id = r.Id, Name = r.Name };
        }

        public async Task<bool> UpdateAsync(int id, RoleDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name)) return false;
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            existing.Name = dto.Name;
            var res = await _repo.UpdateAsync(existing);
            return res.Succeeded;
        }
    }
}
