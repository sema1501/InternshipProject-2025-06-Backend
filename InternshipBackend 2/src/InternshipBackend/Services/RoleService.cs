using InternshipBackend.Data;
using InternshipBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace InternshipBackend.Services
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _context;

        public RoleService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _context.Roles
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<Role?> GetRoleByIdAsync(int id)
        {
            return await _context.Roles
                .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Role?> GetRoleByNameAsync(string name)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name.ToLower() == name.ToLower());
        }

        public async Task<Role> CreateRoleAsync(string name, string? description = null)
        {
            // Check if role already exists
            var existingRole = await GetRoleByNameAsync(name);
            if (existingRole != null)
            {
                throw new InvalidOperationException($"Role '{name}' already exists.");
            }

            var role = new Role
            {
                Name = name,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return role;
        }

        public async Task<Role> UpdateRoleAsync(int id, string name, string? description = null)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                throw new InvalidOperationException($"Role with ID {id} not found.");
            }

            // Check if name is being changed and if it conflicts with existing role
            if (role.Name != name)
            {
                var existingRole = await GetRoleByNameAsync(name);
                if (existingRole != null && existingRole.Id != id)
                {
                    throw new InvalidOperationException($"Role '{name}' already exists.");
                }
            }

            role.Name = name;
            role.Description = description;

            await _context.SaveChangesAsync();
            return role;
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var role = await _context.Roles
                .Include(r => r.UserRoles)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
            {
                return false;
            }

            // Check if role is assigned to any users
            if (role.UserRoles.Any(ur => ur.IsActive))
            {
                throw new InvalidOperationException($"Cannot delete role '{role.Name}' because it is assigned to active users.");
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssignRoleToUserAsync(int userId, int roleId, int? assignedBy = null)
        {
            // Check if user exists
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                throw new InvalidOperationException($"User with ID {userId} not found.");
            }

            // Check if role exists
            var roleExists = await _context.Roles.AnyAsync(r => r.Id == roleId);
            if (!roleExists)
            {
                throw new InvalidOperationException($"Role with ID {roleId} not found.");
            }

            // Check if user already has this role
            var existingUserRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (existingUserRole != null)
            {
                if (existingUserRole.IsActive)
                {
                    return false; // User already has this role
                }
                else
                {
                    // Reactivate the role
                    existingUserRole.IsActive = true;
                    existingUserRole.AssignedAt = DateTime.UtcNow;
                    existingUserRole.AssignedBy = assignedBy;
                }
            }
            else
            {
                // Create new user role assignment
                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = roleId,
                    AssignedBy = assignedBy,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.UserRoles.Add(userRole);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveRoleFromUserAsync(int userId, int roleId)
        {
            var userRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId && ur.IsActive);

            if (userRole == null)
            {
                return false;
            }

            userRole.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Role>> GetUserRolesAsync(int userId)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId && ur.IsActive)
                .Include(ur => ur.Role)
                .Select(ur => ur.Role)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetUsersInRoleAsync(int roleId)
        {
            return await _context.UserRoles
                .Where(ur => ur.RoleId == roleId && ur.IsActive)
                .Include(ur => ur.User)
                .Select(ur => ur.User)
                .ToListAsync();
        }

        public async Task<bool> UserHasRoleAsync(int userId, string roleName)
        {
            return await _context.UserRoles
                .Include(ur => ur.Role)
                .AnyAsync(ur => ur.UserId == userId && 
                              ur.IsActive && 
                              ur.Role.Name.ToLower() == roleName.ToLower());
        }

        public async Task<bool> UserHasAnyRoleAsync(int userId, params string[] roleNames)
        {
            var lowerRoleNames = roleNames.Select(r => r.ToLower()).ToList();
            
            return await _context.UserRoles
                .Include(ur => ur.Role)
                .AnyAsync(ur => ur.UserId == userId && 
                              ur.IsActive && 
                              lowerRoleNames.Contains(ur.Role.Name.ToLower()));
        }
    }
}
