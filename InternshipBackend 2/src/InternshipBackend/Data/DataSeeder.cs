using Microsoft.EntityFrameworkCore;
using InternshipBackend.Models;

namespace InternshipBackend.Data
{
    public static class DataSeeder
    {
        public static async Task SeedDataAsync(AppDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Seed Roles if they don't exist
            if (!await context.Roles.AnyAsync())
            {
                var roles = new List<Role>
                {
                    new Role
                    {
                        Name = "SuperAdmin",
                        Description = "Full system access with all permissions",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        Name = "Admin",
                        Description = "Administrative access with most permissions",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        Name = "Moderator",
                        Description = "Moderation capabilities and user management",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        Name = "PremiumUser",
                        Description = "Premium user with enhanced features",
                        CreatedAt = DateTime.UtcNow
                    },
                    new Role
                    {
                        Name = "User",
                        Description = "Standard user with basic access",
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }
        }
    }
}
