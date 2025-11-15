using EduPath.DTOs;
using EduPath.Models;
using EduPath.Repositories;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EduPath.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IRoleRepository _roleRepo;

        public UserService(IUserRepository repo, IRoleRepository roleRepo)
        {
            _repo = repo;
            _roleRepo = roleRepo;
        }

        public async Task<UserDto?> CreateAsync(string username, string email, string password, string? role = null)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            var existing = await _repo.GetByUsernameAsync(username);
            if (existing != null) return null; // user exists

            var user = new User { UserName = username, Email = email };
            var result = await _repo.CreateAsync(user, password);
            if (!result.Succeeded) return null;

            if (!string.IsNullOrEmpty(role))
            {
                var r = await _roleRepo.GetByNameAsync(role);
                if (r == null)
                {
                    await _roleRepo.CreateAsync(new Role { Name = role });
                }
                await _repo.AddToRoleAsync(user, role!);
            }

            return new UserDto { Id = user.Id, Username = user.UserName ?? string.Empty, Email = user.Email ?? string.Empty, CreatedAt = user.CreatedAt };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            var res = await _repo.DeleteAsync(existing);
            return res.Succeeded;
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(u => new UserDto { Id = u.Id, Username = u.UserName ?? string.Empty, Email = u.Email ?? string.Empty, CreatedAt = u.CreatedAt }).ToList();
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var u = await _repo.GetByIdAsync(id);
            if (u == null) return null;
            return new UserDto { Id = u.Id, Username = u.UserName ?? string.Empty, Email = u.Email ?? string.Empty, CreatedAt = u.CreatedAt };
        }

        public async Task<UserDto?> GetByUsernameAsync(string username)
        {
            var u = await _repo.GetByUsernameAsync(username);
            if (u == null) return null;
            return new UserDto { Id = u.Id, Username = u.UserName ?? string.Empty, Email = u.Email ?? string.Empty, CreatedAt = u.CreatedAt };
        }

        public async Task<bool> UpdateAsync(int id, string? email = null)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            if (!string.IsNullOrEmpty(email)) existing.Email = email;
            var res = await _repo.UpdateAsync(existing);
            return res.Succeeded;
        }
    }
}
