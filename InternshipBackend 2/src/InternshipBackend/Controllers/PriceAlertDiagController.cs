using InternshipBackend.Data;
using InternshipBackend.Models;
using Microsoft.AspNetCore.Mvc;

namespace InternshipBackend.Controllers;

[ApiController]
[Route("api/diag/price-alert")]
public sealed class PriceAlertDiagController : ControllerBase
{
    private readonly AppDbContext _db;
    public PriceAlertDiagController(AppDbContext db) => _db = db;

    // GET /api/diag/price-alert/seed?coinId=bitcoin&type=BELOW&target=5&userId=1
    [HttpGet("seed")]
    public async Task<IActionResult> Seed([FromQuery] string coinId = "bitcoin",
                                          [FromQuery] string type = "BELOW",
                                          [FromQuery] decimal target = 5m,
                                          [FromQuery] int userId = 1)
    {
        var alert = new PriceAlert
        {
            UserId = userId,
            CoinId = coinId,
            TargetPrice = target,
            AlertType = type.ToUpper(), // ABOVE | BELOW
            Notes = "diag-seed",
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsTriggered = false
        };
        _db.PriceAlerts.Add(alert);
        await _db.SaveChangesAsync();
        return Ok(new { ok = true, id = alert.Id, coinId, type, target });
    }
}
