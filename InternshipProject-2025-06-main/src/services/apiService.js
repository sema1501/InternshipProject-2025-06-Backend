// src/services/apiService.js
import axios from "axios";

/**
 * API ayarları (dotenv ile .env dosyasından da okunur)
 * .env örneği:
 *   REACT_APP_BACKEND_URL=http://localhost:5002
 *   REACT_APP_COINGECKO_API_KEY=xxx (opsiyonel)
 *   REACT_APP_EXCHANGE_RATE_API_KEY=xxx (opsiyonel)
 *   REACT_APP_FIXER_API_KEY=xxx (opsiyonel)
 */
const BACKEND_URL =
  process.env.REACT_APP_BACKEND_URL || "http://localhost:5002";
const COINGECKO_API_KEY = process.env.REACT_APP_COINGECKO_API_KEY;
const EXCHANGE_RATE_API_KEY = process.env.REACT_APP_EXCHANGE_RATE_API_KEY;
const FIXER_API_KEY = process.env.REACT_APP_FIXER_API_KEY;

class ApiService {
  constructor() {
    this.backendBaseURL = BACKEND_URL;
    this.coingeckoBaseURL = "https://api.coingecko.com/api/v3";
    this.exchangeRateBaseURL = "https://api.exchangerate-api.com/v4";
    this.fixerBaseURL = "http://data.fixer.io/api";
  }

  // =====================
  // CoinGecko
  // =====================
  async getCoinMarkets(vsCurrency = "usd", perPage = 100, page = 1) {
    try {
      const headers = {};
      if (COINGECKO_API_KEY) headers["x-cg-demo-api-key"] = COINGECKO_API_KEY;

      const { data } = await axios.get(
        `${this.coingeckoBaseURL}/coins/markets`,
        {
          headers,
          params: {
            vs_currency: vsCurrency,
            order: "market_cap_desc",
            per_page: perPage,
            page,
            sparkline: false,
            price_change_percentage: "24h",
          },
        }
      );
      return data;
    } catch (error) {
      if (error.response?.status === 429) {
        throw new Error(
          "CoinGecko rate limit aşıldı. Bir API anahtarı kullanmayı düşünebilirsin."
        );
      }
      console.error("Error fetching coin markets:", error);
      throw error;
    }
  }

  async getCoinDetails(coinId) {
    try {
      const headers = {};
      if (COINGECKO_API_KEY) headers["x-cg-demo-api-key"] = COINGECKO_API_KEY;

      const { data } = await axios.get(
        `${this.coingeckoBaseURL}/coins/${coinId}`,
        {
          headers,
          params: {
            localization: false,
            tickers: false,
            market_data: true,
            community_data: false,
            developer_data: false,
            sparkline: true,
          },
        }
      );
      return data;
    } catch (error) {
      console.error("Error fetching coin details:", error);
      throw error;
    }
  }

  // =====================
  // Kur / Döviz
  // =====================
  async getExchangeRates(baseCurrency = "USD") {
    try {
      // Exchangerate-API (anahtarla)
      if (EXCHANGE_RATE_API_KEY) {
        const { data } = await axios.get(
          `https://v6.exchangerate-api.com/v6/${EXCHANGE_RATE_API_KEY}/latest/${baseCurrency}`
        );
        return data.rates;
      }

      // Exchangerate-API (anahtarsız public)
      const { data } = await axios.get(
        `${this.exchangeRateBaseURL}/latest/${baseCurrency}`
      );
      return data.rates;
    } catch (error) {
      console.warn("Exchange Rate API başarısız. Fixer deneniyor...");
      if (FIXER_API_KEY) {
        try {
          const { data: fixer } = await axios.get(
            `${this.fixerBaseURL}/latest`,
            {
              params: {
                access_key: FIXER_API_KEY,
                base: baseCurrency,
                symbols: "EUR,TRY,USD,GBP,JPY",
              },
            }
          );
          return fixer.rates;
        } catch (fixerError) {
          console.error("Fixer fallback failed:", fixerError);
        }
      }

      // Son çare statik oranlar
      return { USD: 1, EUR: 0.85, TRY: 27.5, GBP: 0.73, JPY: 110 };
    }
  }

  // =====================
  // Auth
  // =====================
  async login(emailOrUsername, password) {
    try {
      const { data } = await axios.post(
        `${this.backendBaseURL}/api/Auth/login`,
        {
          // ✅ Swagger ile birebir aynı isimler (camelCase)
          emailOrUsername,
          password,
        },
        { headers: { "Content-Type": "application/json" } }
      );
      return data;
    } catch (error) {
      console.error("Login error:", error?.response?.data || error.message);
      throw error;
    }
  }

  async register(name, username, email, password) {
    try {
      const { data } = await axios.post(
        `${this.backendBaseURL}/api/Auth/register`,
        { name, username, email, password },
        { headers: { "Content-Type": "application/json" } }
      );
      return data;
    } catch (error) {
      console.error("Registration error:", error?.response?.data || error);
      throw error;
    }
  }

  async getUserProfile(token) {
    try {
      const { data } = await axios.get(
        `${this.backendBaseURL}/api/user/profile`,
        {
          headers: { Authorization: `Bearer ${token}` },
        }
      );
      return data;
    } catch (error) {
      console.error("Error fetching user profile:", error);
      throw error;
    }
  }

  // =====================
  // Price Alerts
  // =====================
  async createPriceAlert(alertData, token) {
    try {
      // Backend DTO’su ile birebir uyumlu, tipleri netleştir
      const payload = {
        coinId: String(alertData.coinId),
        targetPrice: Number(alertData.targetPrice),
        alertType: String(alertData.alertType || "").toUpperCase(), // ABOVE | BELOW
        notes: alertData.notes ?? "",
      };

      const { data } = await axios.post(
        `${this.backendBaseURL}/api/PriceAlert`,
        payload,
        {
          headers: {
            Authorization: `Bearer ${token}`,
            "Content-Type": "application/json",
          },
        }
      );
      return data;
    } catch (error) {
      console.error("❌ Price alert creation failed:", {
        request: error.config?.data,
        response: error.response?.data,
        status: error.response?.status,
      });

      const msg =
        error.response?.data?.title ||
        error.response?.data?.message ||
        error.message;
      throw new Error(`Alarm oluşturulamadı: ${msg}`);
    }
  }

  async getUserPriceAlerts(token) {
    try {
      const { data } = await axios.get(
        `${this.backendBaseURL}/api/PriceAlert`,
        { headers: { Authorization: `Bearer ${token}` } }
      );
      return data;
    } catch (error) {
      console.error("Error fetching price alerts:", error);
      throw error;
    }
  }

  async deletePriceAlert(alertId, token) {
    try {
      const { data } = await axios.delete(
        `${this.backendBaseURL}/api/PriceAlert/${alertId}`,
        { headers: { Authorization: `Bearer ${token}` } }
      );
      return data;
    } catch (error) {
      console.error("Error deleting price alert:", error);
      throw error;
    }
  }

  async deleteAllPriceAlerts(token) {
    try {
      const { data } = await axios.delete(
        `${this.backendBaseURL}/api/PriceAlert/all`,
        { headers: { Authorization: `Bearer ${token}` } }
      );
      return data;
    } catch (error) {
      console.error("Error deleting all alerts:", error);
      throw error;
    }
  }

  async updateAlertStatus(alertId, isActive, token) {
    try {
      const { data } = await axios.put(
        `${this.backendBaseURL}/api/PriceAlert/${alertId}/status`,
        { isActive }, // backend modeline uygun
        {
          headers: {
            Authorization: `Bearer ${token}`,
            "Content-Type": "application/json",
          },
        }
      );
      return data;
    } catch (error) {
      console.error("Error updating alert status:", error);
      throw error;
    }
  }

  async getCoinsWithAlerts(token) {
    try {
      const { data } = await axios.get(
        `${this.backendBaseURL}/api/PriceAlert/coins-with-alerts`,
        { headers: { Authorization: `Bearer ${token}` } }
      );
      return data;
    } catch (error) {
      console.error("Error fetching alert coins:", error);
      throw error;
    }
  }

  // =====================
  // Favorites (opsiyonel)
  // =====================
  async addFavoriteCoin(userId, coinId) {
    try {
      const { data } = await axios.post(
        `${this.backendBaseURL}/api/favorites`,
        { userId, coinId }
      );
      return data;
    } catch (error) {
      console.error("Error adding favorite:", error);
      throw error;
    }
  }

  async removeFavoriteCoin(userId, coinId) {
    try {
      const { data } = await axios.delete(
        `${this.backendBaseURL}/api/favorites`,
        { data: { userId, coinId } }
      );
      return data;
    } catch (error) {
      console.error("Error removing favorite:", error);
      throw error;
    }
  }

  async getFavoriteCoins(userId) {
    try {
      const { data } = await axios.get(
        `${this.backendBaseURL}/api/favorites/${userId}`
      );
      return data;
    } catch (error) {
      console.error("Error fetching favorites:", error);
      throw error;
    }
  }

  // =====================
  // Coin DB (opsiyonel)
  // =====================
  async saveCoinsToBackend(coins) {
    try {
      const { data } = await axios.post(
        `${this.backendBaseURL}/api/coins`,
        { coins }
      );
      return data;
    } catch (error) {
      console.error("Error saving coins:", error);
      throw error;
    }
  }

  async getCoinsFromBackend() {
    try {
      const { data } = await axios.get(`${this.backendBaseURL}/api/coins`);
      return data;
    } catch (error) {
      console.error("Error fetching backend coins:", error);
      throw error;
    }
  }

  async getBackendCoins(page = 1, pageSize = 50, search = "") {
    try {
      const { data } = await axios.get(`${this.backendBaseURL}/api/coin`, {
        params: { page, pageSize, search },
      });
      return data;
    } catch (error) {
      console.error("Error fetching paginated coins:", error);
      throw error;
    }
  }

  async syncBinanceCoins() {
    try {
      const { data } = await axios.post(
        `${this.backendBaseURL}/api/coin/sync-binance`
      );
      return data;
    } catch (error) {
      console.error("Error syncing Binance coins:", error);
      throw error;
    }
  }

  // =====================
  // Diğer / Yardımcı
  // =====================
  async createWithdrawal(userId, amount, currency) {
    try {
      const { data } = await axios.post(
        `${this.backendBaseURL}/api/withdrawal`,
        { userId, amount, currency }
      );
      return data;
    } catch (error) {
      console.error("Error creating withdrawal:", error);
      throw error;
    }
  }

  async getLogs(userId) {
    try {
      const { data } = await axios.get(
        `${this.backendBaseURL}/api/logs/${userId}`
      );
      return data;
    } catch (error) {
      console.error("Error fetching logs:", error);
      throw error;
    }
  }

  getBinanceWebSocketURL() {
    return "wss://stream.binance.com:9443/ws/!ticker@arr";
    // alternatif tek sembol için: wss://stream.binance.com:9443/ws/btcusdt@trade
  }

  // Sistem sağlık kontrolü (opsiyonel)
  async checkApiStatus() {
    const status = {
      coingecko: false,
      exchangeRate: false,
      backend: false,
      hasApiKeys: {
        coingecko: !!COINGECKO_API_KEY,
        exchangeRate: !!EXCHANGE_RATE_API_KEY,
        fixer: !!FIXER_API_KEY,
      },
    };

    try {
      await axios.get(`${this.coingeckoBaseURL}/ping`);
      status.coingecko = true;
    } catch {}

    try {
      await axios.get(`${this.exchangeRateBaseURL}/latest/USD`);
      status.exchangeRate = true;
    } catch {}

    try {
      await axios.get(`${this.backendBaseURL}/api/hello`);
      status.backend = true;
    } catch {}

    return status;
  }
}

const apiService = new ApiService();
export default apiService;
