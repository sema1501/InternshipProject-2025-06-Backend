using InternshipBackend.Models;
using InternshipBackend.Data;
using Microsoft.EntityFrameworkCore;
using InternshipBackend.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class PriceAlertBackgroundService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<PriceAlertBackgroundService> _logger;

    public PriceAlertBackgroundService(
        IServiceProvider services,
        ILogger<PriceAlertBackgroundService> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("📡 Price Alert background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            var priceService = scope.ServiceProvider.GetRequiredService<ICoinService>();

            var alerts = await db.PriceAlerts
                .Where(a => !a.IsTriggered)
                .ToListAsync(stoppingToken);

        foreach (var alert in alerts)
{
    var currentPrice = await priceService.GetCurrentPriceAsync(alert.CoinId);

    bool shouldTrigger =
        (alert.AlertType == "ABOVE" && currentPrice >= alert.TargetPrice) ||
        (alert.AlertType == "BELOW" && currentPrice <= alert.TargetPrice);

    if (shouldTrigger)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == alert.UserId, stoppingToken);

        if (user == null || string.IsNullOrWhiteSpace(user.Email))
        {
            _logger.LogWarning($"⚠️ No user or email found for alert with UserId: {alert.UserId}");
            continue;
        }

        alert.IsTriggered = true;
        alert.TriggeredAt = DateTime.UtcNow;

        try
        {
            await emailService.SendPriceAlertAsync(user, alert);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to send email to {Email}", user.Email);
        }
    }
}


            await db.SaveChangesAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken); // check every 15 seconds
        }
    }
}
