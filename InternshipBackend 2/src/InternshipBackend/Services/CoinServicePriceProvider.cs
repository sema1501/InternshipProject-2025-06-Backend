using System.Threading;
using System.Threading.Tasks;

namespace InternshipBackend.Services
{
    /// <summary>
    /// IPriceProvider adaptörü: mevcut ICoinService'i kullanarak gerçek fiyat döndürür.
    /// </summary>
    public sealed class CoinServicePriceProvider : IPriceProvider
    {
        private readonly ICoinService _coinService;

        public CoinServicePriceProvider(ICoinService coinService)
            => _coinService = coinService;

        public Task<decimal> GetCurrentPriceAsync(string productSymbol, CancellationToken ct = default)
            // ICoinService tarafında CancellationToken yoksa görmezden gelir
            => _coinService.GetCurrentPriceAsync(productSymbol);
    }
}
