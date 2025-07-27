using InternshipBackend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;

namespace InternshipBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoinController : ControllerBase
    {
        private readonly ICoinService _coinService;

        public CoinController(ICoinService coinService)
        {
            _coinService = coinService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCoins([FromQuery] int page = 1, [FromQuery] int pageSize = 50, [FromQuery] string? search = null)
        {
            try
            {
                var coins = await _coinService.GetAllCoinsAsync();
                
                // Search filter
                if (!string.IsNullOrEmpty(search))
                {
                    coins = coins.Where(c => 
                        c.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        c.Symbol.Contains(search, StringComparison.OrdinalIgnoreCase));
                }

                // Pagination
                var totalCount = coins.Count();
                var paginatedCoins = coins
                    .OrderBy(c => c.Name)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var response = new
                {
                    Data = paginatedCoins,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to get coins", Error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCoinById(int id)
        {
            try
            {
                var coin = await _coinService.GetCoinByIdAsync(id);
                if (coin == null)
                {
                    return NotFound(new { Message = "Coin not found" });
                }
                return Ok(coin);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to get coin", Error = ex.Message });
            }
        }

        [HttpPost("sync-binance")]
        public async Task<IActionResult> SyncBinance()
        {
            try
            {
                await _coinService.SyncCoinsFromBinanceAsync();
                return Ok(new { Message = "Coins synced successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error.", Error = ex.Message });
            }
        }

        [HttpPost("update-prices")]
        public async Task<IActionResult> UpdatePrices()
        {
            try
            {
                await _coinService.UpdateCoinPricesAsync();
                return Ok(new { Message = "Coin prices updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to update prices.", Error = ex.Message });
            }
        }
    }
}
