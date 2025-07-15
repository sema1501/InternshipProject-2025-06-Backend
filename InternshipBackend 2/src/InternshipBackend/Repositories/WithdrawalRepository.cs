using InternshipBackend.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace InternshipBackend.Repositories
{
    public class WithdrawalRepository : IWithdrawalRepository
    {
        private readonly HttpClient _httpClient;

        public WithdrawalRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<WithdrawResponseDto> ProcessWithdrawalAsync(WithdrawRequestDto request)
        {
            // Mevcut para çekme API'nize istek gönderin
            // Örnek: Bir ödeme sağlayıcısına POST isteği
            var apiUrl = "https://api.paymentprovider.com/withdraw"; // Gerçek API URL'sini buraya ekleyin
            var payload = new
            {
                amount = request.Amount,
                userId = request.UserId
            };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(apiUrl, content);
            response.EnsureSuccessStatusCode();

            // API yanıtını işleyin
            var responseContent = await response.Content.ReadAsStringAsync();
            // Örnek yanıt: { "transactionId": "123", "status": "success" }
            var apiResponse = JsonSerializer.Deserialize<WithdrawResponseDto>(responseContent);

            return apiResponse ?? new WithdrawResponseDto { TransactionId = "mock123", Status = "success" };
        }
    }
}