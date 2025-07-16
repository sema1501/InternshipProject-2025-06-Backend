using Microsoft.AspNetCore.Mvc;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SignupController : ControllerBase
    {
        public class SignupRequest
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
        }

        [HttpPost]
        public IActionResult Post([FromBody] SignupRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) ||
                string.IsNullOrWhiteSpace(request.LastName) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest("Tüm alanlar zorunludur.");
            }

            // Gelecekte veritabanına kaydetme işlemi buraya eklenebilir.
            Console.WriteLine($"Yeni kayıt: {request.FirstName} {request.LastName}, E-posta: {request.Email}");

            return Ok(new { message = "Kayıt başarıyla alındı." });
        }
    }
}
