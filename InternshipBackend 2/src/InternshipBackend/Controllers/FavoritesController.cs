using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternshipBackend.Data; // <-- AppDbContext burada tanımlıysa bu satır şart
using InternshipBackend.Models;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoritesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/favorites?userId=1
        [HttpGet]
        public async Task<IActionResult> GetFavorites([FromQuery] int userId)
        {
            var favorites = await _context.FavoriteCoins
                .Where(fc => fc.UserId == userId)
                .Include(fc => fc.Coin)
                .Select(fc => new
                {
                    fc.Coin.Id,
                    fc.Coin.Name,
                    fc.Coin.Symbol,
                    fc.Coin.CurrentPrice,
                    fc.Coin.MarketCap
                })
                .ToListAsync();

            return Ok(favorites);
        }

        // POST: api/favorites
        [HttpPost]
        public async Task<IActionResult> AddFavorite([FromBody] FavoriteRequest request)
        {
            var exists = await _context.FavoriteCoins
                .AnyAsync(fc => fc.UserId == request.UserId && fc.CoinId == request.CoinId);

            if (exists)
            {
                return BadRequest(new { message = "Bu coin zaten favorilerde." });
            }

            var favorite = new FavoriteCoin
            {
                UserId = request.UserId,
                CoinId = request.CoinId,
                AddedAt = DateTime.UtcNow
            };

            _context.FavoriteCoins.Add(favorite);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Coin favorilere eklendi." });
        }

        // DELETE: api/favorites/5?userId=1
        [HttpDelete("{coinId}")]
        public async Task<IActionResult> DeleteFavorite(int coinId, [FromQuery] int userId)
        {
            var favorite = await _context.FavoriteCoins
                .FirstOrDefaultAsync(fc => fc.UserId == userId && fc.CoinId == coinId);

            if (favorite == null)
            {
                return NotFound(new { message = "Coin favorilerde bulunamadı." });
            }

            _context.FavoriteCoins.Remove(favorite);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Coin favorilerden silindi." });
        }
    }

    // Model for POST body
    public class FavoriteRequest
    {
        public int UserId { get; set; }
        public int CoinId { get; set; }
    }
}
