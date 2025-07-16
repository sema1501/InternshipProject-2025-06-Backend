using Microsoft.AspNetCore.Mvc;
using InternshipBackend.Models;
using InternshipBackend.Services;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/hello")]
    public class HelloController : ControllerBase
    {
        private readonly IAuthService _authService;

        public HelloController(IAuthService authService)
        {
            _authService = authService;
        }

        // Test endpointi (GET)
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "Internship 2025 | Backend" });
        }

        // Şifre hashleme (POST /api/hello/register)
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            var hashedPassword = _authService.HashPassword(request.Password);
            return Ok(new { PasswordHash = hashedPassword });
        }

        // Şifre doğrulama (POST /api/hello/login)
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Gerçek projede DB'den gelecektir. Şimdilik sabit hash (şifre: deneme123)
            string storedHash = "$2a$12$Dy13yEf7KWMrMdOXG7lP7u4jCElAhkmhv0cVmxKl.zf6ONh8skAvu";

            bool isValid = _authService.VerifyPassword(request.Password, storedHash);
            if (isValid)
                return Ok(new { message = "Giriş başarılı" });
            else
                return Unauthorized(new { message = "Şifre yanlış" });
        }
    }
}
