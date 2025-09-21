using InternshipBackend.Data;
using InternshipBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace InternshipBackend.Services;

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

    // -------------------- Create --------------------
    public async Task<PriceAlertResponseDto> CreatePriceAlertAsync(int userId, CreatePriceAlertDto dto)
    {
        var alert = new PriceAlert
        {
            UserId = userId,
            CoinId = dto.CoinId,
            TargetPrice = dto.TargetPrice,
            AlertType = dto.AlertType.ToUpper(),
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsTriggered = false
        };

        _context.PriceAlerts.Add(alert);
        await _context.SaveChangesAsync();

        return new PriceAlertResponseDto
        {
            Id = alert.Id,
            CoinId = alert.CoinId,
            CoinName = alert.CoinId,
            CoinSymbol = "",
            CurrentPrice = 0,
            TargetPrice = alert.TargetPrice,
            AlertType = alert.AlertType,
            IsActive = alert.IsActive,
            IsTriggered = alert.IsTriggered,
            TriggeredAt = alert.TriggeredAt,
            CreatedAt = alert.CreatedAt,
            Notes = alert.Notes
        };
    }

    // -------------------- Get Coin Info --------------------
    private async Task<CoinGeckoInfo?> GetCoinInfoFromCoinGeckoAsync(string coinId)
    {
        try
        {
            var response = await _httpClient.GetStringAsync(
                $"https://api.coingecko.com/api/v3/simple/price?ids={coinId}&vs_currencies=usd");

            var json = JsonDocument.Parse(response);

            if (json.RootElement.TryGetProperty(coinId, out var coinData))
            {
                var price = coinData.GetProperty("usd").GetDecimal();

                // detay bilgisi
                var detailsResponse = await _httpClient.GetStringAsync(
                    $"https://api.coingecko.com/api/v3/coins/{coinId}");

                var detailsJson = JsonDocument.Parse(detailsResponse);
                var name = detailsJson.RootElement.GetProperty("name").GetString() ?? coinId;
                var symbol = detailsJson.RootElement.GetProperty("symbol").GetString()?.ToUpper() ?? "";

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
            _logger.LogError(ex, "Error fetching coin info for {CoinId}", coinId);
            return null;
        }
    }

    // -------------------- Get user alerts --------------------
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

    // -------------------- Delete --------------------
    public async Task<bool> DeletePriceAlertAsync(int userId, int alertId)
    {
        var alert = await _context.PriceAlerts
            .FirstOrDefaultAsync(pa => pa.Id == alertId && pa.UserId == userId);

        if (alert == null) return false;

        _context.PriceAlerts.Remove(alert);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> DeleteAllUserPriceAlertsAsync(int userId)
    {
        var alerts = await _context.PriceAlerts
            .Where(pa => pa.UserId == userId)
            .ToListAsync();

        if (!alerts.Any()) return 0;

        _context.PriceAlerts.RemoveRange(alerts);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted {Count} price alerts for user {UserId}", alerts.Count, userId);
        return alerts.Count;
    }

    // -------------------- Update Status --------------------
    public async Task<bool> UpdatePriceAlertStatusAsync(int alertId, bool isActive)
    {
        var alert = await _context.PriceAlerts.FindAsync(alertId);
        if (alert == null) return false;

        alert.IsActive = isActive;
        await _context.SaveChangesAsync();
        return true;
    }

    // -------------------- Check & Trigger --------------------
    public async Task CheckAndTriggerAlertsAsync()
    {
        var activeAlerts = await _context.PriceAlerts
            .Where(pa => pa.IsActive && !pa.IsTriggered)
            .ToListAsync();

        foreach (var alert in activeAlerts)
        {
            var info = await GetCoinInfoFromCoinGeckoAsync(alert.CoinId);
            if (info == null) continue;

            bool shouldTrigger =
                (alert.AlertType == "ABOVE" && info.CurrentPrice >= alert.TargetPrice) ||
                (alert.AlertType == "BELOW" && info.CurrentPrice <= alert.TargetPrice);

            if (shouldTrigger)
            {
                alert.IsTriggered = true;
                alert.TriggeredAt = DateTime.UtcNow;
                alert.IsActive = false;

                _logger.LogInformation(
                    "Price alert {Id} triggered for user {UserId}: {Coin} reached {Price} (target {Target})",
                    alert.Id, alert.UserId, alert.CoinId, info.CurrentPrice, alert.TargetPrice);
            }
        }

        await _context.SaveChangesAsync();
    }

    // -------------------- Coins with user alerts --------------------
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
                // 🔧 Fix: int -> string karşılaştırma
                HasActiveAlert = userAlerts.Contains(c.Id.ToString())
            })
            .ToListAsync();
    }
}
