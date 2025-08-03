using InternshipBackend.Models;
using InternshipBackend.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace InternshipBackend.Services
{
    public class CoinGeckoInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
    }

    public class PriceAlertService : IPriceAlertService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PriceAlertService> _logger;
        private readonly HttpClient _httpClient;

        public PriceAlertService(AppDbContext context, ILogger<PriceAlertService> logger, HttpClient httpClient)
        {
            _context = context;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<PriceAlertResponseDto> CreatePriceAlertAsync(int userId, CreatePriceAlertDto createAlertDto)
        {
            var priceAlert = new PriceAlert
            {
                UserId = userId,
                CoinId = createAlertDto.CoinId,
                TargetPrice = createAlertDto.TargetPrice,
                AlertType = createAlertDto.AlertType.ToUpper(),
                Notes = createAlertDto.Notes,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.PriceAlerts.Add(priceAlert);
            await _context.SaveChangesAsync();

            return new PriceAlertResponseDto
            {
                Id = priceAlert.Id,
                CoinId = priceAlert.CoinId,
                CoinName = priceAlert.CoinId,
                CoinSymbol = "",
                CurrentPrice = 0,
                TargetPrice = priceAlert.TargetPrice,
                AlertType = priceAlert.AlertType,
                IsActive = priceAlert.IsActive,
                IsTriggered = priceAlert.IsTriggered,
                TriggeredAt = priceAlert.TriggeredAt,
                CreatedAt = priceAlert.CreatedAt,
                Notes = priceAlert.Notes
            };
        }

        private async Task<CoinGeckoInfo?> GetCoinInfoFromCoinGeckoAsync(string coinId)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"https://api.coingecko.com/api/v3/simple/price?ids={coinId}&vs_currencies=usd&include_market_cap=true");
                var json = JsonDocument.Parse(response);

                if (json.RootElement.TryGetProperty(coinId, out var coinData))
                {
                    var price = coinData.GetProperty("usd").GetDecimal();

                    // Coin ismini ve sembolünü almak için ayrı bir API çağrısı
                    var coinDetailsResponse = await _httpClient.GetStringAsync($"https://api.coingecko.com/api/v3/coins/{coinId}");
                    var coinDetailsJson = JsonDocument.Parse(coinDetailsResponse);

                    var name = coinDetailsJson.RootElement.GetProperty("name").GetString() ?? coinId;
                    var symbol = coinDetailsJson.RootElement.GetProperty("symbol").GetString()?.ToUpper() ?? "";

                    return new CoinGeckoInfo
                    {
                        Name = name,
                        Symbol = symbol,
                        CurrentPrice = price
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching coin info for {coinId}");
                return null;
            }
        }

        public async Task<IEnumerable<PriceAlertResponseDto>> GetUserPriceAlertsAsync(int userId)
        {
            return await _context.PriceAlerts
                .Where(pa => pa.UserId == userId)
                .OrderByDescending(pa => pa.CreatedAt)
                .Select(pa => new PriceAlertResponseDto
                {
                    Id = pa.Id,
                    CoinId = pa.CoinId,
                    CoinName = pa.CoinId,
                    CoinSymbol = "",
                    CurrentPrice = 0,
                    TargetPrice = pa.TargetPrice,
                    AlertType = pa.AlertType,
                    IsActive = pa.IsActive,
                    IsTriggered = pa.IsTriggered,
                    TriggeredAt = pa.TriggeredAt,
                    CreatedAt = pa.CreatedAt,
                    Notes = pa.Notes
                })
                .ToListAsync();
        }

        public async Task<bool> DeletePriceAlertAsync(int userId, int alertId)
        {
            var alert = await _context.PriceAlerts
                .FirstOrDefaultAsync(pa => pa.Id == alertId && pa.UserId == userId);

            if (alert == null)
                return false;

            _context.PriceAlerts.Remove(alert);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> DeleteAllUserPriceAlertsAsync(int userId)
        {
            var userAlerts = await _context.PriceAlerts
                .Where(pa => pa.UserId == userId)
                .ToListAsync();

            if (!userAlerts.Any())
                return 0;

            _context.PriceAlerts.RemoveRange(userAlerts);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Deleted {userAlerts.Count} price alerts for user {userId}");
            return userAlerts.Count;
        }

        public async Task<bool> UpdatePriceAlertStatusAsync(int alertId, bool isActive)
        {
            var alert = await _context.PriceAlerts.FindAsync(alertId);
            if (alert == null)
                return false;

            alert.IsActive = isActive;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task CheckAndTriggerAlertsAsync()
        {
            var activeAlerts = await _context.PriceAlerts
                .Where(pa => pa.IsActive && !pa.IsTriggered)
                .ToListAsync();

            foreach (var alert in activeAlerts)
            {
                // Her alarm için güncel fiyatı CoinGecko'dan al
                var coinInfo = await GetCoinInfoFromCoinGeckoAsync(alert.CoinId);
                if (coinInfo == null) continue;

                // Skip updating current price for now

                bool shouldTrigger = false;

                if (alert.AlertType == "ABOVE" && coinInfo.CurrentPrice >= alert.TargetPrice)
                {
                    shouldTrigger = true;
                }
                else if (alert.AlertType == "BELOW" && coinInfo.CurrentPrice <= alert.TargetPrice)
                {
                    shouldTrigger = true;
                }

                if (shouldTrigger)
                {
                    alert.IsTriggered = true;
                    alert.TriggeredAt = DateTime.UtcNow;
                    alert.IsActive = false; // Deactivate after triggering

                    _logger.LogInformation($"Price alert triggered for user {alert.UserId}: {alert.CoinId} reached {coinInfo.CurrentPrice} (target: {alert.TargetPrice})");
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CoinWithPriceDto>> GetCoinsWithUserAlertsAsync(int userId)
        {
            var userAlerts = await _context.PriceAlerts
                .Where(pa => pa.UserId == userId && pa.IsActive)
                .Select(pa => pa.CoinId)
                .ToListAsync();

            return await _context.Coins
                .OrderBy(c => c.Name)
                .Select(c => new CoinWithPriceDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Symbol = c.Symbol,
                    CurrentPrice = c.CurrentPrice,
                    MarketCap = c.MarketCap,
                    UpdatedAt = c.UpdatedAt ?? c.CreatedAt,
                    HasActiveAlert = userAlerts.Contains(c.Id.ToString())
                })
                .ToListAsync();
        }
    }
}
