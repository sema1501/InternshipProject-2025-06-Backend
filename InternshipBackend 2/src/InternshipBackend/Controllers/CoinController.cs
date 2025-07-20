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
        public async Task<IActionResult> GetAllCoins()
        {
            var coins = await _coinService.GetAllCoinsAsync();
            return Ok(coins);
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
