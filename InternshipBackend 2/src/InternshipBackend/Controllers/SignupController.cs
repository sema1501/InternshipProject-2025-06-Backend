using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class SignupController : ControllerBase
    {
        public sealed class SignupRequest
        {
            [Required] public string FirstName { get; init; } = string.Empty; // CS8618 fix
            [Required] public string LastName  { get; init; } = string.Empty; // CS8618 fix
            [Required, EmailAddress] public string Email { get; init; } = string.Empty; // CS8618 fix
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Post([FromBody] SignupRequest request)
        {
            // Not: [ApiController] -> ModelState geçersizse otomatik 400 döner.
            Console.WriteLine($"Yeni kayıt: {request.FirstName} {request.LastName}, E-posta: {request.Email}");
            return Ok(new { message = "Kayıt başarıyla alındı." });
        }
    }
}
