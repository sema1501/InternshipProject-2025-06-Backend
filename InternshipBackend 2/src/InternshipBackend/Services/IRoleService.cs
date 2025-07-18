using InternshipBackend.Models;

namespace InternshipBackend.Services
{
    public interface IRoleService
    {
        Task<IEnumerable<Role>> GetAllRolesAsync();
        Task<Role?> GetRoleByIdAsync(int id);
        Task<Role?> GetRoleByNameAsync(string name);
        Task<Role> CreateRoleAsync(string name, string? description = null);
        Task<Role> UpdateRoleAsync(int id, string name, string? description = null);
        Task<bool> DeleteRoleAsync(int id);
        
        // User role assignment methods
        Task<bool> AssignRoleToUserAsync(int userId, int roleId, int? assignedBy = null);
        Task<bool> RemoveRoleFromUserAsync(int userId, int roleId);
        Task<IEnumerable<Role>> GetUserRolesAsync(int userId);
        Task<IEnumerable<User>> GetUsersInRoleAsync(int roleId);
        Task<bool> UserHasRoleAsync(int userId, string roleName);
        Task<bool> UserHasAnyRoleAsync(int userId, params string[] roleNames);
    }
}
