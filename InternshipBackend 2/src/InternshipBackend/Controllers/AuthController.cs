using Microsoft.AspNetCore.Mvc;
using InternshipBackend.Models;
using InternshipBackend.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;
        private readonly IRoleService _roleService;
        private readonly ILogService _logService;

        public AuthController(IAuthService authService, IUserService userService, IJwtService jwtService, IRoleService roleService, ILogService logService)
        {
            _authService = authService;
            _userService = userService;
            _jwtService = jwtService;
            _roleService = roleService;
            _logService = logService;
        }

        private string GetClientIpAddress()
        {
            string ipAddress = "";
            
            // X-Forwarded-For header'ını kontrol et (proxy arkasındaysak)
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                ipAddress = Request.Headers["X-Forwarded-For"].FirstOrDefault() ?? "";
            }
            
            // X-Real-IP header'ını kontrol et
            if (string.IsNullOrEmpty(ipAddress) && Request.Headers.ContainsKey("X-Real-IP"))
            {
                ipAddress = Request.Headers["X-Real-IP"].FirstOrDefault() ?? "";
            }
            
            // Son olarak RemoteIpAddress'i kullan
            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            }
            
            return ipAddress;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                // Input validation
                if (string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.Username) ||
                    string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { message = "Tüm alanlar zorunludur." });
                }

                // Email format validation
                if (!new EmailAddressAttribute().IsValid(request.Email))
                {
                    return BadRequest(new { message = "Geçersiz email formatı." });
                }

                // Check if user already exists by email
                var existingUser = await _userService.GetUserByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "Bu email adresi zaten kayıtlı." });
                }

                // Check if username already exists
                var existingUsername = await _userService.GetUserByUsernameAsync(request.Username);
                if (existingUsername != null)
                {
                    return BadRequest(new { message = "Bu kullanıcı adı zaten kayıtlı." });
                }

                // Hash password
                var hashedPassword = _authService.HashPassword(request.Password);

                // Create user
                var user = new User
                {
                    Name = request.Name,
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = hashedPassword,
                    CreatedAt = DateTime.UtcNow
                };

                var createdUser = await _userService.CreateUserAsync(user);
                
                // Assign default "User" role
                var userRole = await _roleService.GetRoleByNameAsync("User");
                if (userRole != null)
                {
                    await _roleService.AssignRoleToUserAsync(createdUser.Id, userRole.Id);
                }

                // Get user roles for response
                var userRoles = await _roleService.GetUserRolesAsync(createdUser.Id);
                var roleNames = userRoles.Select(r => r.Name).ToList();

                return Ok(new
                {
                    message = "Kayıt başarılı",
                    user = new
                    {
                        id = createdUser.Id,
                        name = createdUser.Name,
                        username = createdUser.Username,
                        email = createdUser.Email,
                        roles = roleNames
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kayıt sırasında hata oluştu.", error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var clientIp = GetClientIpAddress();
                
                // Input validation
                if (string.IsNullOrWhiteSpace(request.EmailOrUsername) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { message = "Email/Kullanıcı adı ve şifre gereklidir." });
                }

                // Get user by email or username
                User? user = null;
                if (request.EmailOrUsername.Contains("@"))
                {
                    user = await _userService.GetUserByEmailAsync(request.EmailOrUsername);
                }
                else
                {
                    user = await _userService.GetUserByUsernameAsync(request.EmailOrUsername);
                }

                if (user == null)
                {
                    // Log failed login attempt
                    await _logService.LogWarningAsync($"Başarısız giriş denemesi - Kullanıcı bulunamadı: {request.EmailOrUsername} - IP: {clientIp}");
                    
                    return Unauthorized(new { message = "Geçersiz kimlik bilgileri." });
                }

                // Verify password
                bool isValidPassword = _authService.VerifyPassword(request.Password, user.PasswordHash);
                if (!isValidPassword)
                {
                    // Log failed login attempt
                    await _logService.LogWarningAsync($"Başarısız giriş denemesi - Yanlış şifre: {user.Username} (ID: {user.Id}) - IP: {clientIp}", user.Id);
                    
                    return Unauthorized(new { message = "Geçersiz kimlik bilgileri." });
                }

                // Generate JWT token
                var token = await _jwtService.GenerateTokenAsync(user);

                // Get user roles for response
                var userRoles = await _roleService.GetUserRolesAsync(user.Id);
                var roleNames = userRoles.Select(r => r.Name).ToList();

                // Log successful login
                await _logService.LogUserLoginAsync(user.Id, user.Username, clientIp);

                // Create response
                return Ok(new
                {
                    message = "Giriş başarılı",
                    user = new
                    {
                        id = user.Id,
                        name = user.Name,
                        username = user.Username,
                        email = user.Email,
                        roles = roleNames
                    },
                    token = token,
                    expiresIn = "24 hours"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Giriş sırasında hata oluştu.", error = ex.Message });
            }
        }

         [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                // JWT token'dan kullanıcı ID'sini al
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return BadRequest(new { message = "Geçersiz token." });
                }

                // Kullanıcı bilgilerini al
                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return BadRequest(new { message = "Kullanıcı bulunamadı." });
                }

                // Logout işlemini logla
                var clientIp = GetClientIpAddress();
                await _logService.LogUserLogoutAsync(user.Id, user.Username, clientIp);

                return Ok(new
                {
                    message = "Çıkış başarılı",
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                await _logService.LogErrorAsync($"Logout sırasında hata oluştu: {ex.Message}", ex);
                return StatusCode(500, new { message = "Çıkış sırasında hata oluştu.", error = ex.Message });
            }
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                
                var userList = new List<object>();
                
                foreach (var u in users)
                {
                    var userRoles = await _roleService.GetUserRolesAsync(u.Id);
                    var roleNames = userRoles.Select(r => r.Name).ToList();
                    
                    userList.Add(new
                    {
                        id = u.Id,
                        name = u.Name,
                        username = u.Username,
                        email = u.Email,
                        roles = roleNames,
                        createdAt = u.CreatedAt
                    });
                }

                return Ok(new
                {
                    message = "Kullanıcılar başarıyla getirildi",
                    count = userList.Count,
                    users = userList
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kullanıcılar getirilirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpGet("me")]
        [Authorize] // JWT token gerektirir
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                // JWT token'dan kullanıcı ID'sini al
                
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                
                if (userIdClaim == null)
                {
                    return Unauthorized(new { message = "Geçersiz token." });
                }

                if (!int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized(new { message = "Geçersiz kullanıcı ID'si." });
                }

                // Kullanıcı bilgilerini getir
                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "Kullanıcı bulunamadı." });
                }

                // Kullanıcının rollerini getir
                var userRoles = await _roleService.GetUserRolesAsync(userId);
                var roleNames = userRoles.Select(r => r.Name).ToList();

                return Ok(new
                {
                    message = "Profil bilgileri başarıyla getirildi",
                    user = new
                    {
                        id = user.Id,
                        name = user.Name,
                        username = user.Username,
                        email = user.Email,
                        roles = roleNames,
                        createdAt = user.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Profil bilgileri getirilirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpPut("me")]
        [Authorize] // JWT token gerektirir
        public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateProfileRequest request)
        {
            try
            {
                // JWT token'dan kullanıcı ID'sini al
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                {
                    return Unauthorized(new { message = "Geçersiz token." });
                }

                if (!int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized(new { message = "Geçersiz kullanıcı ID'si." });
                }

                // Input validation
                if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Username))
                {
                    return BadRequest(new { message = "Ad ve kullanıcı adı zorunludur." });
                }

                // Kullanıcı bilgilerini getir
                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "Kullanıcı bulunamadı." });
                }

                // Username değişti mi kontrol et
                if (user.Username != request.Username)
                {
                    var existingUsername = await _userService.GetUserByUsernameAsync(request.Username);
                    if (existingUsername != null)
                    {
                        return BadRequest(new { message = "Bu kullanıcı adı zaten kullanımda." });
                    }
                }

                // Kullanıcı bilgilerini güncelle
                user.Name = request.Name;
                user.Username = request.Username;

                await _userService.UpdateUserAsync(user);

                // Güncel kullanıcının rollerini getir
                var userRoles = await _roleService.GetUserRolesAsync(userId);
                var roleNames = userRoles.Select(r => r.Name).ToList();

                return Ok(new
                {
                    message = "Profil başarıyla güncellendi",
                    user = new
                    {
                        id = user.Id,
                        name = user.Name,
                        username = user.Username,
                        email = user.Email,
                        roles = roleNames,
                        createdAt = user.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Profil güncellenirken hata oluştu.", error = ex.Message });
            }
        }

        [HttpPut("me/password")]
        [Authorize] // JWT token gerektirir
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                // JWT token'dan kullanıcı ID'sini al
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                {
                    return Unauthorized(new { message = "Geçersiz token." });
                }

                if (!int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized(new { message = "Geçersiz kullanıcı ID'si." });
                }

                // Input validation
                if (string.IsNullOrWhiteSpace(request.CurrentPassword) || 
                    string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    return BadRequest(new { message = "Mevcut şifre ve yeni şifre zorunludur." });
                }

                // Kullanıcı bilgilerini getir
                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "Kullanıcı bulunamadı." });
                }

                // Mevcut şifreyi doğrula
                bool isCurrentPasswordValid = _authService.VerifyPassword(request.CurrentPassword, user.PasswordHash);
                if (!isCurrentPasswordValid)
                {
                    return BadRequest(new { message = "Mevcut şifre yanlış." });
                }

                // Yeni şifreyi hash'le
                var newHashedPassword = _authService.HashPassword(request.NewPassword);
                user.PasswordHash = newHashedPassword;

                await _userService.UpdateUserAsync(user);

                return Ok(new { message = "Şifre başarıyla değiştirildi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Şifre değiştirilirken hata oluştu.", error = ex.Message });
            }
        }
    }

    public class UpdateProfileRequest
    {
        public string Name { get; set; } = null!;
        public string Username { get; set; } = null!;
    }

    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
}
