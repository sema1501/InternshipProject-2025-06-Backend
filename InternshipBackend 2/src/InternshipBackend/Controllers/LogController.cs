using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using InternshipBackend.Services;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Tüm log işlemleri yetkilendirme gerektirir
    public class LogController : ControllerBase
    {
        private readonly ILogService _logService;
        private readonly IRoleService _roleService;

        public LogController(ILogService logService, IRoleService roleService)
        {
            _logService = logService;
            _roleService = roleService;
        }

        [HttpGet("my-logs")]
        public async Task<IActionResult> GetMyLogs([FromQuery] int pageSize = 50, [FromQuery] int pageNumber = 1)
        {
            try
            {
                // JWT token'dan kullanıcı ID'sini al
                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return BadRequest(new { message = "Geçersiz token." });
                }

                var logs = await _logService.GetUserLogsAsync(userId, pageSize, pageNumber);

                return Ok(new
                {
                    message = "Kullanıcı logları başarıyla getirildi",
                    pageSize,
                    pageNumber,
                    count = logs.Count,
                    logs = logs.Select(l => new
                    {
                        id = l.Id,
                        message = l.Message,
                        logLevel = l.LogLevel,
                        createdAt = l.CreatedAt,
                        userId = l.UserId
                    })
                });
            }
            catch (Exception ex)
            {
                await _logService.LogErrorAsync($"Kullanıcı logları getirilirken hata oluştu: {ex.Message}", ex);
                return StatusCode(500, new { message = "Loglar getirilirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")] // Sadece Admin rolü
        public async Task<IActionResult> GetAllLogs([FromQuery] string logLevel = "", [FromQuery] int pageSize = 50, [FromQuery] int pageNumber = 1)
        {
            try
            {
                var logs = await _logService.GetAllLogsAsync(logLevel, pageSize, pageNumber);

                return Ok(new
                {
                    message = "Tüm loglar başarıyla getirildi",
                    pageSize,
                    pageNumber,
                    logLevel = string.IsNullOrEmpty(logLevel) ? "All" : logLevel,
                    count = logs.Count,
                    logs = logs.Select(l => new
                    {
                        id = l.Id,
                        message = l.Message,
                        logLevel = l.LogLevel,
                        createdAt = l.CreatedAt,
                        userId = l.UserId,
                        username = l.User?.Username ?? "Unknown"
                    })
                });
            }
            catch (Exception ex)
            {
                await _logService.LogErrorAsync($"Tüm loglar getirilirken hata oluştu: {ex.Message}", ex);
                return StatusCode(500, new { message = "Loglar getirilirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpGet("levels")]
        public IActionResult GetLogLevels()
        {
            try
            {
                var logLevels = new[] { "Information", "Warning", "Error" };
                
                return Ok(new
                {
                    message = "Log seviyeleri başarıyla getirildi",
                    logLevels
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Log seviyeleri getirilirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpPost("test")]
        [Authorize(Roles = "Admin")] // Sadece Admin rolü - test amaçlı
        public async Task<IActionResult> TestLog([FromBody] TestLogRequest request)
        {
            try
            {
                // JWT token'dan kullanıcı ID'sini al
                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return BadRequest(new { message = "Geçersiz token." });
                }

                switch (request.LogLevel.ToLower())
                {
                    case "information":
                        await _logService.LogGeneralInfoAsync(request.Message, userId);
                        break;
                    case "warning":
                        await _logService.LogWarningAsync(request.Message, userId);
                        break;
                    case "error":
                        await _logService.LogErrorAsync(request.Message, null, userId);
                        break;
                    default:
                        return BadRequest(new { message = "Geçersiz log seviyesi. Geçerli değerler: Information, Warning, Error" });
                }

                return Ok(new
                {
                    message = "Test log başarıyla oluşturuldu",
                    logLevel = request.LogLevel,
                    logMessage = request.Message
                });
            }
            catch (Exception ex)
            {
                await _logService.LogErrorAsync($"Test log oluşturulurken hata oluştu: {ex.Message}", ex);
                return StatusCode(500, new { message = "Test log oluşturulurken hata oluştu.", error = ex.Message });
            }
        }
    }

    public class TestLogRequest
    {
        public string Message { get; set; } = string.Empty;
        public string LogLevel { get; set; } = "Information";
    }
}
