using InternshipBackend.Models;

namespace InternshipBackend.Services
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(User user);
        bool ValidateToken(string token);
        string? GetUserIdFromToken(string token);
        Task<List<string>> GetUserRolesFromTokenAsync(string token);
    }
}
