using InternshipBackend.Models;
using InternshipBackend.Data;
using Microsoft.EntityFrameworkCore;

namespace InternshipBackend.Services
{
    public class PriceAlertService : IPriceAlertService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PriceAlertService> _logger;

        public PriceAlertService(AppDbContext context, ILogger<PriceAlertService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PriceAlertResponseDto> CreatePriceAlertAsync(int userId, CreatePriceAlertDto createAlertDto)
        {
            var coin = await _context.Coins.FindAsync(createAlertDto.CoinId);
            if (coin == null)
            {
                throw new ArgumentException("Coin not found");
            }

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
                CoinId = coin.Id,
                CoinName = coin.Name,
                CoinSymbol = coin.Symbol,
                CurrentPrice = coin.CurrentPrice,
                TargetPrice = priceAlert.TargetPrice,
                AlertType = priceAlert.AlertType,
                IsActive = priceAlert.IsActive,
                IsTriggered = priceAlert.IsTriggered,
                TriggeredAt = priceAlert.TriggeredAt,
                CreatedAt = priceAlert.CreatedAt,
                Notes = priceAlert.Notes
            };
        }

        public async Task<IEnumerable<PriceAlertResponseDto>> GetUserPriceAlertsAsync(int userId)
        {
            return await _context.PriceAlerts
                .Include(pa => pa.Coin)
                .Where(pa => pa.UserId == userId)
                .OrderByDescending(pa => pa.CreatedAt)
                .Select(pa => new PriceAlertResponseDto
                {
                    Id = pa.Id,
                    CoinId = pa.CoinId,
                    CoinName = pa.Coin.Name,
                    CoinSymbol = pa.Coin.Symbol,
                    CurrentPrice = pa.Coin.CurrentPrice,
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
                .Include(pa => pa.Coin)
                .Where(pa => pa.IsActive && !pa.IsTriggered)
                .ToListAsync();

            foreach (var alert in activeAlerts)
            {
                bool shouldTrigger = false;

                if (alert.AlertType == "ABOVE" && alert.Coin.CurrentPrice >= alert.TargetPrice)
                {
                    shouldTrigger = true;
                }
                else if (alert.AlertType == "BELOW" && alert.Coin.CurrentPrice <= alert.TargetPrice)
                {
                    shouldTrigger = true;
                }

                if (shouldTrigger)
                {
                    alert.IsTriggered = true;
                    alert.TriggeredAt = DateTime.UtcNow;
                    alert.IsActive = false; // Deactivate after triggering

                    _logger.LogInformation($"Price alert triggered for user {alert.UserId}: {alert.Coin.Symbol} reached {alert.Coin.CurrentPrice} (target: {alert.TargetPrice})");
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
                    HasActiveAlert = userAlerts.Contains(c.Id)
                })
                .ToListAsync();
        }
    }
}
