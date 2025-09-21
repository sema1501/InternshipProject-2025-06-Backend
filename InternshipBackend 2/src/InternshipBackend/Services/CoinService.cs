using InternshipBackend.Models;
using InternshipBackend.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;

namespace InternshipBackend.Services
{
    public class CoinService : ICoinService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;

        public CoinService(HttpClient httpClient, AppDbContext context)
        {
            _httpClient = httpClient;
            _context = context;
        }

        // --------------------------------------------------------------------
        // DB -> Coins
        // --------------------------------------------------------------------
        public async Task<IEnumerable<Coin>> GetAllCoinsAsync()
            => await _context.Coins.ToListAsync();

        public async Task<Coin?> GetCoinByIdAsync(int id)
            => await _context.Coins.FindAsync(id);

        // Binance price ticker ile DB'deki coin fiyatlarını güncelle
        public async Task UpdateCoinPricesAsync()
        {
            try
            {
                using var resp = await _httpClient.GetAsync("https://api.binance.com/api/v3/ticker/price");
                resp.EnsureSuccessStatusCode();

                var json = await resp.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(json);

                if (jsonDoc.RootElement.ValueKind != JsonValueKind.Array)
                    return; // beklenen format değil

                var tickers = jsonDoc.RootElement.EnumerateArray();
                var coins = await _context.Coins.ToListAsync();

                foreach (var ticker in tickers)
                {
                    if (!ticker.TryGetProperty("symbol", out var symNode)) continue;
                    if (!ticker.TryGetProperty("price", out var priceNode)) continue;

                    var symbol = symNode.GetString();
                    var priceStr = priceNode.GetString();

                    if (string.IsNullOrWhiteSpace(symbol) || string.IsNullOrWhiteSpace(priceStr))
                        continue;

                    var coin = coins.Find(c => symbol.StartsWith(c.Symbol ?? string.Empty, StringComparison.OrdinalIgnoreCase));
                    if (coin is null) continue;

                    if (decimal.TryParse(priceStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
                    {
                        coin.CurrentPrice = price;
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating coin prices: {ex}");
                throw;
            }
        }

        // Binance exchangeInfo ile yeni coin ekle (varsa geç)
        public async Task<bool> SyncCoinsFromBinanceAsync()
        {
            try
            {
                using var resp = await _httpClient.GetAsync("https://api.binance.com/api/v3/exchangeInfo");
                resp.EnsureSuccessStatusCode();

                var json = await resp.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(json);

                if (!jsonDoc.RootElement.TryGetProperty("symbols", out var symbolsNode) ||
                    symbolsNode.ValueKind != JsonValueKind.Array)
                {
                    return false; // beklenen format değil
                }

                var toInsert = new List<Coin>();

                foreach (var symbolElement in symbolsNode.EnumerateArray())
                {
                    if (!symbolElement.TryGetProperty("baseAsset", out var baseAssetNode)) continue;
                    var baseAsset = baseAssetNode.GetString();
                    if (string.IsNullOrWhiteSpace(baseAsset)) continue;

                    var exists = await _context.Coins.AnyAsync(c => c.Symbol == baseAsset);
                    if (!exists)
                    {
                        toInsert.Add(new Coin
                        {
                            Name = baseAsset,
                            Symbol = baseAsset,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

                if (toInsert.Count > 0)
                {
                    await _context.Coins.AddRangeAsync(toInsert);
                    await _context.SaveChangesAsync();
                }

                await UpdateCoinPricesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error syncing coins from Binance: {ex}");
                return false;
            }
        }

        // --------------------------------------------------------------------
        // Gerçek fiyat sağlayıcı (CoinGecko simple/price)
        // coinId = CoinGecko ID (örn: "bitcoin", "ethereum")
        // --------------------------------------------------------------------
        public async Task<decimal> GetCurrentPriceAsync(string coinId)
        {
            if (string.IsNullOrWhiteSpace(coinId))
                throw new ArgumentException("coinId boş olamaz.", nameof(coinId));

            // CoinGecko: simple/price
            var url = $"https://api.coingecko.com/api/v3/simple/price?ids={coinId}&vs_currencies=usd";

            using var resp = await _httpClient.GetAsync(url);
            resp.EnsureSuccessStatusCode();

            await using var stream = await resp.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(stream);

            if (!json.RootElement.TryGetProperty(coinId, out var coinNode))
                throw new InvalidOperationException($"Price not found for '{coinId}' on CoinGecko.");

            if (!coinNode.TryGetProperty("usd", out var usdNode))
                throw new InvalidOperationException($"USD price not found for '{coinId}' on CoinGecko.");

            // GetDecimal güvenli (ValueKind Number ise)
            if (usdNode.ValueKind == JsonValueKind.Number)
                return usdNode.GetDecimal();

            // Number değilse string olabilir; yine de deneriz
            var asString = usdNode.GetRawText().Trim('"');
            if (decimal.TryParse(asString, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
                return parsed;

            throw new InvalidOperationException($"Invalid price format for '{coinId}'.");
        }
    }
}
