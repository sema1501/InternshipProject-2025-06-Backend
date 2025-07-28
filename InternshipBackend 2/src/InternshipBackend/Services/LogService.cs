using InternshipBackend.Data;
using InternshipBackend.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;
using LogModel = InternshipBackend.Models.Log;

namespace InternshipBackend.Services
{
    public class LogService : ILogService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LogService> _logger;

        public LogService(AppDbContext context, ILogger<LogService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task LogUserLoginAsync(int userId, string username, string ipAddress = "")
        {
            var message = $"Kullanıcı giriş yaptı: {username} (ID: {userId})";
            if (!string.IsNullOrEmpty(ipAddress))
            {
                message += $" - IP: {ipAddress}";
            }

            // Hem Serilog hem de veritabanına yaz
            Serilog.Log.Information(message);
            _logger.LogInformation(message);

            var log = new LogModel
            {
                Message = message,
                LogLevel = "Information",
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task LogUserLogoutAsync(int userId, string username, string ipAddress = "")
        {
            var message = $"Kullanıcı çıkış yaptı: {username} (ID: {userId})";
            if (!string.IsNullOrEmpty(ipAddress))
            {
                message += $" - IP: {ipAddress}";
            }

            // Hem Serilog hem de veritabanına yaz
            Serilog.Log.Information(message);
            _logger.LogInformation(message);

            var log = new LogModel
            {
                Message = message,
                LogLevel = "Information",
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task LogGeneralInfoAsync(string message, int? userId = null)
        {
            Serilog.Log.Information(message);
            _logger.LogInformation(message);

            var log = new LogModel
            {
                Message = message,
                LogLevel = "Information",
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task LogWarningAsync(string message, int? userId = null)
        {
            Serilog.Log.Warning(message);
            _logger.LogWarning(message);

            var log = new LogModel
            {
                Message = message,
                LogLevel = "Warning",
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task LogErrorAsync(string message, Exception? exception = null, int? userId = null)
        {
            if (exception != null)
            {
                Serilog.Log.Error(exception, message);
                _logger.LogError(exception, message);
                message += $" - Exception: {exception.Message}";
            }
            else
            {
                Serilog.Log.Error(message);
                _logger.LogError(message);
            }

            var log = new LogModel
            {
                Message = message,
                LogLevel = "Error",
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.Logs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<LogModel>> GetUserLogsAsync(int userId, int pageSize = 50, int pageNumber = 1)
        {
            return await _context.Logs
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Include(l => l.User)
                .ToListAsync();
        }

        public async Task<List<LogModel>> GetAllLogsAsync(string logLevel = "", int pageSize = 50, int pageNumber = 1)
        {
            var query = _context.Logs.AsQueryable();

            if (!string.IsNullOrEmpty(logLevel))
            {
                query = query.Where(l => l.LogLevel == logLevel);
            }

            return await query
                .OrderByDescending(l => l.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Include(l => l.User)
                .ToListAsync();
        }
    }
}
