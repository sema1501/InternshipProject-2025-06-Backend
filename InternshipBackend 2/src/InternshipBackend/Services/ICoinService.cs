using InternshipBackend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InternshipBackend.Services
{
    public interface ICoinService
    {
        Task<IEnumerable<Coin>> GetAllCoinsAsync();
        Task<bool> SyncCoinsFromBinanceAsync();
        
        Task UpdateCoinPricesAsync();
    }
}
