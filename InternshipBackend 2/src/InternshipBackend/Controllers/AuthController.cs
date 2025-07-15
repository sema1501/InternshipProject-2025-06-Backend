using Microsoft.AspNetCore.Mvc;
using InternshipBackend.Models;
using InternshipBackend.Services;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            var hashedPassword = _authService.HashPassword(request.Password);

            // Şimdilik veritabanı yoksa test amaçlı dönüyoruz
            return Ok(new
            {
                message = "Kayıt başarılı",
                hashedPassword = hashedPassword
            });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Test için hash (şifre: deneme123)
            string storedHash = "$2a$12$Dy13yEf7KWMrMdOXG7lP7u4jCElAhkmhv0cVmxKl.zf6ONh8skAvu";

            bool isValid = _authService.VerifyPassword(request.Password, storedHash);

            if (isValid)
            {
                return Ok(new { message = "Giriş başarılı" });
            }

            return Unauthorized(new { error = "Şifre yanlış" });
        }
    }
}
