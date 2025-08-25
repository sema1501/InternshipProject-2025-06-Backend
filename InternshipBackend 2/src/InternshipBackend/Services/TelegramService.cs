using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace InternshipBackend.Services
{
    public interface ITelegramService
    {
        Task SendMessageAsync(string message);
    }

    public class TelegramService : ITelegramService
    {
    private readonly string? _botToken;
    private readonly string? _chatId;
        private readonly HttpClient _httpClient;

        public TelegramService(IConfiguration configuration)
        {
            _botToken = configuration["Telegram:BotToken"];
            _chatId = configuration["Telegram:ChatId"];
            _httpClient = new HttpClient();
        }

        public async Task SendMessageAsync(string message)
        {
            if (string.IsNullOrEmpty(_botToken) || string.IsNullOrEmpty(_chatId))
                return;
            var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";
            var payload = new
            {
                chat_id = _chatId,
                text = message
            };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            await _httpClient.PostAsync(url, content);
        }
    }
}
