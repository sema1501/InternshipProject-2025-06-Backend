using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternshipBackend.Data;
using InternshipBackend.Models;
using System;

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

        // Favorites Endpoints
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

        [HttpPost]
public async Task<IActionResult> AddFavorite([FromBody] FavoriteRequest request)
{       Console.WriteLine($"Received: UserId={request?.UserId}, CoinId={request?.CoinId}"); // Debug log
    try
    {
        if (request == null || request.UserId <= 0 || request.CoinId <= 0)
        {
            return BadRequest("Invalid request data");
        }

        // Check if user exists
        var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId);
        if (!userExists)
        {
            return BadRequest("User does not exist");
        }

        // Check if coin exists (NEW: Explicitly verify CoinId is valid)
        var coinExists = await _context.Coins.AnyAsync(c => c.Id == request.CoinId);
        if (!coinExists)
        {
            return BadRequest("Coin does not exist");
        }

        // Check for duplicate favorites
        var alreadyExists = await _context.FavoriteCoins
            .AnyAsync(fc => fc.UserId == request.UserId && fc.CoinId == request.CoinId);
        if (alreadyExists)
        {
            return BadRequest("Bu coin zaten favorilerde.");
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
    catch (Exception ex)
    {
        Console.WriteLine($"Error adding favorite: {ex}");
        return StatusCode(500, new { message = "Internal server error", error = ex.Message });
    }
}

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

        // Coin CRUD Endpoints
        [HttpGet("coin")]
        public async Task<IActionResult> GetAllCoins()
        {
            var coins = await _context.Coins
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Symbol,
                    c.CurrentPrice,
                    c.MarketCap,
                    c.CreatedAt,
                    c.UpdatedAt
                })
                .ToListAsync();

            return Ok(coins);
        }

        [HttpPost("coin")]
public async Task<IActionResult> AddCoin([FromBody] CoinRequest request)
{
    try
    {
        if (request == null || string.IsNullOrEmpty(request.Name) || string.IsNullOrEmpty(request.Symbol))
        {
            return BadRequest("Invalid coin data");
        }

        var coin = new Coin
        {
            Name = request.Name,
            Symbol = request.Symbol,
            CurrentPrice = request.CurrentPrice,
            MarketCap = request.MarketCap,
            CreatedAt = DateTime.UtcNow // Set creation timestamp
        };

        _context.Coins.Add(coin);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Coin başarıyla eklendi.", coinId = coin.Id });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { message = "Internal server error", error = ex.Message });
    }
}

[HttpPut("coin/{id}")]
public async Task<IActionResult> UpdateCoin(int id, [FromBody] CoinRequest request)
{
    try
    {
        var coin = await _context.Coins.FindAsync(id);
        if (coin == null)
        {
            return NotFound("Coin bulunamadı");
        }

        coin.Name = request.Name;
        coin.Symbol = request.Symbol;
        coin.CurrentPrice = request.CurrentPrice;
        coin.MarketCap = request.MarketCap;
        coin.UpdatedAt = DateTime.UtcNow; // Set update timestamp

        await _context.SaveChangesAsync();

        return Ok(new { message = "Coin başarıyla güncellendi." });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { message = "Internal server error", error = ex.Message });
    }
}

        [HttpDelete("coin/{id}")]
        public async Task<IActionResult> DeleteCoin(int id)
        {
            try
            {
                var coin = await _context.Coins.FindAsync(id);
                if (coin == null)
                {
                    return NotFound("Coin bulunamadı");
                }

                // First remove any favorites associated with this coin
                var favorites = await _context.FavoriteCoins
                    .Where(fc => fc.CoinId == id)
                    .ToListAsync();

                if (favorites.Any())
                {
                    _context.FavoriteCoins.RemoveRange(favorites);
                }

                _context.Coins.Remove(coin);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Coin başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("Backend is working!");
        }
    }

    public class FavoriteRequest
    {
        public int UserId { get; set; }
        public int CoinId { get; set; }
    }

    public class CoinRequest
    {
        public string Name { get; set; }
        public string Symbol { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal MarketCap { get; set; }
    }
}