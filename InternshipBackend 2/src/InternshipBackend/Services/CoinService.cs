using InternshipBackend.Models;
using InternshipBackend.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Globalization;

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

        public async Task<IEnumerable<Coin>> GetAllCoinsAsync()
        {
            return await _context.Coins.ToListAsync();
        }

        public async Task<Coin?> GetCoinByIdAsync(int id)
        {
            return await _context.Coins.FindAsync(id);
        }

       public async Task UpdateCoinPricesAsync()
{
    try
    {
        var response = await _httpClient.GetAsync("https://api.binance.com/api/v3/ticker/price");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var jsonDoc = JsonDocument.Parse(json);

        var priceData = jsonDoc.RootElement.EnumerateArray();

        var coins = await _context.Coins.ToListAsync();

        foreach (var ticker in priceData)
        {
            string symbol = ticker.GetProperty("symbol").GetString();

            var coin = coins.Find(c => symbol.StartsWith(c.Symbol));

            if (coin != null)
            {
                string priceStr = ticker.GetProperty("price").GetString();
                if (decimal.TryParse(priceStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
                {
                    coin.CurrentPrice = price;
                }
            }
        }

        await _context.SaveChangesAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error updating coin prices: {ex.Message}");
        throw;
    }
}


        public async Task<bool> SyncCoinsFromBinanceAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("https://api.binance.com/api/v3/exchangeInfo");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(json);

                var symbols = jsonDoc.RootElement.GetProperty("symbols").EnumerateArray();

                var coins = new List<Coin>();

                foreach (var symbolElement in symbols)
                {
                    var baseAsset = symbolElement.GetProperty("baseAsset").GetString() ?? string.Empty;

                    var exists = await _context.Coins.AnyAsync(c => c.Symbol == baseAsset);
                    if (!exists)
                    {
                        coins.Add(new Coin
                        {
                            Name = baseAsset,
                            Symbol = baseAsset,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

                if (coins.Count > 0)
                {
                    await _context.Coins.AddRangeAsync(coins);
                    await _context.SaveChangesAsync();
                }

                 await UpdateCoinPricesAsync();

                return true;
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                Console.WriteLine($"Error syncing coins from Binance: {ex.Message}");
                return false;
            }
        }

        public async Task<decimal> GetCurrentPriceAsync(string coinId)
    {
        // Dummy logic - örnek
        if (coinId.ToLower() == "bitcoin") return 62000m;
        else if (coinId.ToLower() == "ethereum") return 3400m;
        else return 1000m;
    }
    }
}
