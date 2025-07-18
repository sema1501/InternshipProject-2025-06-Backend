using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using InternshipBackend.Data;     // AppDbContext burada tanımlı
using InternshipBackend.Models;   // Modellerin burada tanımlıysa

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Günlük yeni kullanıcı sayısı
        [HttpGet("daily-new-users")]
        public async Task<IActionResult> GetDailyNewUsers()
        {
            var today = DateTime.UtcNow.Date;
            var count = await _context.Users
                .Where(u => u.CreatedAt >= today)
                .CountAsync();

            return Ok(new { date = today, newUsers = count });
        }

        // 2. En çok favorilenen coinler
        [HttpGet("top-favorite-coins")]
        public async Task<IActionResult> GetTopFavoriteCoins(int top = 5)
        {
            var result = await _context.FavoriteCoins
                .GroupBy(fc => fc.CoinId)
                .Select(g => new
                {
                    CoinId = g.Key,
                    FavoriteCount = g.Count()
                })
                .OrderByDescending(x => x.FavoriteCount)
                .Take(top)
                .Join(_context.Coins, f => f.CoinId, c => c.Id, (f, c) => new
                {
                    c.Id,
                    c.Name,
                    f.FavoriteCount
                })
                .ToListAsync();

            return Ok(result);
        }

        // 3. Toplam giriş sayısı (Logs tablosundan)
        [HttpGet("total-logins")]
        public async Task<IActionResult> GetTotalLogins()
        {
            var totalLogins = await _context.Logs.CountAsync();
            return Ok(new { totalLogins });
        }
    }
}
