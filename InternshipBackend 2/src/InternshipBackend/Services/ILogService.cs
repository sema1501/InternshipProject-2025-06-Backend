using InternshipBackend.Models;
using LogModel = InternshipBackend.Models.Log;

namespace InternshipBackend.Services
{
    public interface ILogService
    {
        Task LogUserLoginAsync(int userId, string username, string ipAddress = "");
        Task LogUserLogoutAsync(int userId, string username, string ipAddress = "");
        Task LogGeneralInfoAsync(string message, int? userId = null);
        Task LogWarningAsync(string message, int? userId = null);
        Task LogErrorAsync(string message, Exception? exception = null, int? userId = null);
        Task<List<LogModel>> GetUserLogsAsync(int userId, int pageSize = 50, int pageNumber = 1);
        Task<List<LogModel>> GetAllLogsAsync(string logLevel = "", int pageSize = 50, int pageNumber = 1);
    }
}
