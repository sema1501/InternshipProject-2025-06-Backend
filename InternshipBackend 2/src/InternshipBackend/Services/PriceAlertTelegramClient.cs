using System.Net.Http.Json;
using InternshipBackend.Options;
using Microsoft.Extensions.Options;

namespace InternshipBackend.Services;

public interface IPriceAlertTelegramClient
{
    Task SendAsync(string text, CancellationToken ct = default);
}

public sealed class PriceAlertTelegramClient : IPriceAlertTelegramClient
{
    private readonly HttpClient _http;
    private readonly PriceAlertTelegramOptions _o;

    public PriceAlertTelegramClient(HttpClient http, IOptions<PriceAlertTelegramOptions> opt)
    {
        _http = http;
        _o = opt.Value;
    }

    public async Task SendAsync(string text, CancellationToken ct = default)
    {
        var url = $"https://api.telegram.org/bot{_o.BotToken}/sendMessage";
        var payload = new { chat_id = _o.ChatId, text, parse_mode = "HTML" };

        using var res = await _http.PostAsJsonAsync(url, payload, ct);
        res.EnsureSuccessStatusCode();
    }
}
