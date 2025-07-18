using Microsoft.AspNetCore.Mvc;
using InternshipBackend.Models;
using InternshipBackend.Services;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public AuthController(IAuthService authService, IUserService userService, IJwtService jwtService)
        {
            _authService = authService;
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                // Input validation
                if (string.IsNullOrWhiteSpace(request.Name) ||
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

                // Check if user already exists
                var existingUser = await _userService.GetUserByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "Bu email adresi zaten kayıtlı." });
                }

                // Hash password
                var hashedPassword = _authService.HashPassword(request.Password);

                // Create user
                var user = new User
                {
                    Name = request.Name,
                    Email = request.Email,
                    PasswordHash = hashedPassword,
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                };

                var createdUser = await _userService.CreateUserAsync(user);

                return Ok(new
                {
                    message = "Kayıt başarılı",
                    user = new
                    {
                        id = createdUser.Id,
                        name = createdUser.Name,
                        email = createdUser.Email,
                        role = createdUser.Role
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
                // Input validation
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest(new { message = "Email ve şifre gereklidir." });
                }

                // Get user by email
                var user = await _userService.GetUserByEmailAsync(request.Email);
                if (user == null)
                {
                    return Unauthorized(new { message = "Geçersiz email veya şifre." });
                }

                // Verify password
                bool isValidPassword = _authService.VerifyPassword(request.Password, user.PasswordHash);
                if (!isValidPassword)
                {
                    return Unauthorized(new { message = "Geçersiz email veya şifre." });
                }

                // Generate JWT token
                var token = _jwtService.GenerateToken(user);

                // Create response
                return Ok(new
                {
                    message = "Giriş başarılı",
                    user = new
                    {
                        id = user.Id,
                        name = user.Name,
                        email = user.Email,
                        role = user.Role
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

        [HttpGet("users")]
        [Authorize] // JWT token gerektirir
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                
                var userList = users.Select(u => new
                {
                    id = u.Id,
                    name = u.Name,
                    email = u.Email,
                    role = u.Role,
                    createdAt = u.CreatedAt
                }).ToList();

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
    }
}
