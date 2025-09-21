using System.Security.Cryptography;

namespace InternshipBackend.Services;

public sealed class FakePriceProvider : IPriceProvider
{
    public Task<decimal> GetCurrentPriceAsync(string productSymbol, CancellationToken ct = default)
    {
        // Rastgele fiyat üret (test için)
        var n = RandomNumberGenerator.GetInt32(50000, 70000);
        return Task.FromResult((decimal)n);
    }
}

public interface IPriceProvider
{
    Task<decimal> GetCurrentPriceAsync(string productSymbol, CancellationToken ct = default);
}
