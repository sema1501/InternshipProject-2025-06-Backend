using InternshipBackend.Models;

namespace InternshipBackend.Services
{
    public interface IPriceAlertService
    {
        Task<PriceAlertResponseDto> CreatePriceAlertAsync(int userId, CreatePriceAlertDto createAlertDto);
        Task<IEnumerable<PriceAlertResponseDto>> GetUserPriceAlertsAsync(int userId);
        Task<bool> DeletePriceAlertAsync(int userId, int alertId);
        Task<int> DeleteAllUserPriceAlertsAsync(int userId);
        Task<bool> UpdatePriceAlertStatusAsync(int alertId, bool isActive);
        Task CheckAndTriggerAlertsAsync();
        Task<IEnumerable<CoinWithPriceDto>> GetCoinsWithUserAlertsAsync(int userId);
    }
}
