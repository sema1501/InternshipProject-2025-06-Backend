using InternshipBackend.Data;
using InternshipBackend.Options;
using InternshipBackend.Models; // 👈 PriceAlert için gerekli
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace InternshipBackend.Services;

public class PriceAlertBackgroundService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<PriceAlertBackgroundService> _logger;
    private readonly PriceAlertsOptions _pollOptions;

    public PriceAlertBackgroundService(
        IServiceProvider services,
        ILogger<PriceAlertBackgroundService> logger,
        Microsoft.Extensions.Options.IOptions<PriceAlertsOptions> pollOpt)
    {
        _services = services;
        _logger = logger;
        _pollOptions = pollOpt.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("📡 Price Alert background service started (poll {Seconds}s)", _pollOptions.PollSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _services.CreateScope();
            var db            = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var priceProvider = scope.ServiceProvider.GetRequiredService<IPriceProvider>(); // fake/real
            var tgClient      = scope.ServiceProvider.GetRequiredService<IPriceAlertTelegramClient>();

            List<PriceAlert> alerts;
            try
            {
                alerts = await db.PriceAlerts
                                 .Where(a => a.IsActive && !a.IsTriggered)
                                 .ToListAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to load active price alerts from database.");
                await SafeDelay(stoppingToken);
                continue;
            }

            foreach (var alert in alerts)
            {
                decimal currentPrice;
                try
                {
                    currentPrice = await priceProvider.GetCurrentPriceAsync(alert.CoinId, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Failed to fetch price for {CoinId}", alert.CoinId);
                    continue;
                }

                _logger.LogInformation("🔎 Checking alert {Id} {CoinId} type={Type} thr={Thr}",
                    alert.Id, alert.CoinId, alert.AlertType, alert.TargetPrice);
                _logger.LogInformation("   Current price = {Price}", currentPrice);

                var shouldTrigger =
                    (alert.AlertType == "ABOVE" && currentPrice >= alert.TargetPrice) ||
                    (alert.AlertType == "BELOW" && currentPrice <= alert.TargetPrice);

                _logger.LogInformation("   shouldTrigger = {Should}", shouldTrigger);

                if (!shouldTrigger) continue;

                alert.IsTriggered  = true;
                alert.TriggeredAt  = DateTime.UtcNow;
                alert.IsActive     = false;

                // ✉️ Telegram mesajı (okunabilirlik için 2 ondalık)
                var message = $"""
                💰 Fiyat Alarmı Tetiklendi
                - Ürün: {alert.CoinId}
                - Mevcut Fiyat: {currentPrice:N2}
                - Alarm Eşiği: {alert.TargetPrice:N2}
                """;

                try
                {
                    await tgClient.SendAsync(message, stoppingToken);
                    _logger.LogInformation("📲 Telegram notification sent for alert {Id} ({CoinId})", alert.Id, alert.CoinId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Failed to send Telegram alert for {CoinId}", alert.CoinId);
                    // akış bozulmasın
                }
            }

            try
            {
                await db.SaveChangesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to persist alert state changes.");
            }

            await SafeDelay(stoppingToken);
        }
    }

    private Task SafeDelay(CancellationToken ct) =>
        Task.Delay(TimeSpan.FromSeconds(_pollOptions.PollSeconds), ct);
}
