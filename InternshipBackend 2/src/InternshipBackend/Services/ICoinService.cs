using InternshipBackend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipBackend.Services;

namespace InternshipBackend.Services
{
    public interface ICoinService
    {
        Task<IEnumerable<Coin>> GetAllCoinsAsync();
        Task<Coin?> GetCoinByIdAsync(int id);
        Task<bool> SyncCoinsFromBinanceAsync();
        Task UpdateCoinPricesAsync();
        Task<decimal> GetCurrentPriceAsync(string coinId);
    }
}
