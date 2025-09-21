using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternshipBackend.Data;
using InternshipBackend.Models;
using System.Linq;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class FavoritesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FavoritesController(AppDbContext context)
        {
            _context = context;
        }

        // -------------------- Favorites Endpoints --------------------

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFavorites([FromQuery] int userId)
        {
            var favorites = await _context.FavoriteCoins
                .Where(fc => fc.UserId == userId)
                .Include(fc => fc.Coin)
                .Select(fc => new
                {
                    fc.Coin.Id,
                    Name       = fc.Coin.Name   ?? string.Empty, // CS8618 guard
                    Symbol     = fc.Coin.Symbol ?? string.Empty, // CS8618 guard
                    fc.Coin.CurrentPrice,
                    fc.Coin.MarketCap
                })
                .ToListAsync();

            return Ok(favorites);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddFavorite([FromBody] FavoriteRequest request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            // kullanıcı var mı?
            var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId);
            if (!userExists)
                return BadRequest("User does not exist");

            // coin var mı?
            var coinExists = await _context.Coins.AnyAsync(c => c.Id == request.CoinId);
            if (!coinExists)
                return BadRequest("Coin does not exist");

            // favoride zaten var mı?
            var alreadyExists = await _context.FavoriteCoins
                .AnyAsync(fc => fc.UserId == request.UserId && fc.CoinId == request.CoinId);
            if (alreadyExists)
                return BadRequest("Bu coin zaten favorilerde.");

            var favorite = new FavoriteCoin
            {
                UserId  = request.UserId,
                CoinId  = request.CoinId,
                AddedAt = DateTime.UtcNow
            };

            _context.FavoriteCoins.Add(favorite);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Coin favorilere eklendi." });
        }

        [HttpDelete("{coinId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteFavorite(int coinId, [FromQuery] int userId)
        {
            var favorite = await _context.FavoriteCoins
                .FirstOrDefaultAsync(fc => fc.UserId == userId && fc.CoinId == coinId);

            if (favorite == null)
                return NotFound(new { message = "Coin favorilerde bulunamadı." });

            _context.FavoriteCoins.Remove(favorite);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Coin favorilerden silindi." });
        }

        // -------------------- Coin CRUD Endpoints --------------------

        [HttpGet("coin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCoins()
        {
            var coins = await _context.Coins
                .Select(c => new
                {
                    c.Id,
                    Name   = c.Name   ?? string.Empty, // CS8618 guard
                    Symbol = c.Symbol ?? string.Empty, // CS8618 guard
                    c.CurrentPrice,
                    c.MarketCap,
                    c.CreatedAt,
                    c.UpdatedAt
                })
                .ToListAsync();

            return Ok(coins);
        }

        [HttpPost("coin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddCoin([FromBody] CoinRequest request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var coin = new Coin
            {
                Name         = request.Name,
                Symbol       = request.Symbol,
                CurrentPrice = request.CurrentPrice,
                MarketCap    = request.MarketCap,
                CreatedAt    = DateTime.UtcNow
            };

            _context.Coins.Add(coin);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Coin başarıyla eklendi.", coinId = coin.Id });
        }

        [HttpPut("coin/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateCoin(int id, [FromBody] CoinRequest request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var coin = await _context.Coins.FindAsync(id);
            if (coin == null)
                return NotFound("Coin bulunamadı");

            coin.Name         = request.Name;
            coin.Symbol       = request.Symbol;
            coin.CurrentPrice = request.CurrentPrice;
            coin.MarketCap    = request.MarketCap;
            coin.UpdatedAt    = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Coin başarıyla güncellendi." });
        }

        [HttpDelete("coin/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCoin(int id)
        {
            var coin = await _context.Coins.FindAsync(id);
            if (coin == null)
                return NotFound("Coin bulunamadı");

            // Bu coin'e bağlı favoriler varsa önce onları sil
            var favorites = await _context.FavoriteCoins
                .Where(fc => fc.CoinId == id)
                .ToListAsync();

            if (favorites.Any())
                _context.FavoriteCoins.RemoveRange(favorites);

            _context.Coins.Remove(coin);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Coin başarıyla silindi." });
        }

        // Sağlık kontrolü
        [HttpGet("test")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Test() => Ok("Backend is working!");
    }

    // -------------------- DTOs --------------------

    public sealed class FavoriteRequest
    {
        [Range(1, int.MaxValue)] public int UserId { get; init; }
        [Range(1, int.MaxValue)] public int CoinId { get; init; }
    }

    public sealed class CoinRequest
    {
        [Required] public string Name   { get; init; } = string.Empty;   // CS8618 fix
        [Required] public string Symbol { get; init; } = string.Empty;   // CS8618 fix
        [Range(0, double.MaxValue)] public decimal CurrentPrice { get; init; }
        [Range(0, double.MaxValue)] public decimal MarketCap    { get; init; }
    }
}
