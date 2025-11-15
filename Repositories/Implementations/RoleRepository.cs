using EduPath.Data;
using EduPath.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduPath.Repositories
{
    /// <summary>
    /// Implementation of <see cref="IRoleRepository"/> using <see cref="RoleManager{Role}"/> and EF Core.
    /// </summary>
    public class RoleRepository : IRoleRepository
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly EduPathDbContext _db;

        public RoleRepository(RoleManager<Role> roleManager, EduPathDbContext db)
        {
            _roleManager = roleManager;
            _db = db;
        }

        public async Task<IdentityResult> CreateAsync(Role role)
        {
            return await _roleManager.CreateAsync(role);
        }

        public async Task<IdentityResult> DeleteAsync(Role role)
        {
            return await _roleManager.DeleteAsync(role);
        }

        public async Task<List<Role>> GetAllAsync()
        {
            return await _db.Roles.AsNoTracking().ToListAsync();
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            return await _roleManager.FindByIdAsync(id.ToString());
        }

        public async Task<Role?> GetByNameAsync(string roleName)
        {
            return await _roleManager.FindByNameAsync(roleName);
        }

        public async Task<IdentityResult> UpdateAsync(Role role)
        {
            return await _roleManager.UpdateAsync(role);
        }
    }
}
