using InternshipBackend.Models;

namespace InternshipBackend.Services
{
    public interface IEmailService
    {
        Task SendPriceAlertAsync(User user, PriceAlert alert);
    }
}
