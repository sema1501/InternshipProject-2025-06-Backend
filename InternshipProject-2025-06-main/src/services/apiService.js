import axios from 'axios';

// API Configuration
const COINGECKO_API_KEY = process.env.REACT_APP_COINGECKO_API_KEY;
const EXCHANGE_RATE_API_KEY = process.env.REACT_APP_EXCHANGE_RATE_API_KEY;
const FIXER_API_KEY = process.env.REACT_APP_FIXER_API_KEY;
const BACKEND_URL = process.env.REACT_APP_BACKEND_URL || 'http://localhost:5002';

class ApiService {
    constructor() {
        this.coingeckoBaseURL = 'https://api.coingecko.com/api/v3';
        this.exchangeRateBaseURL = 'https://api.exchangerate-api.com/v4';
        this.fixerBaseURL = 'http://data.fixer.io/api';
        this.backendBaseURL = BACKEND_URL;
    }

    // --- CoinGecko ---
    async getCoinMarkets(vsCurrency = 'usd', perPage = 100, page = 1) {
        try {
            const headers = {};
            if (COINGECKO_API_KEY) headers['x-cg-demo-api-key'] = COINGECKO_API_KEY;

            const response = await axios.get(`${this.coingeckoBaseURL}/coins/markets`, {
                headers,
                params: {
                    vs_currency: vsCurrency,
                    order: 'market_cap_desc',
                    per_page: perPage,
                    page: page,
                    sparkline: false,
                    price_change_percentage: '24h'
                }
            });
            return response.data;
        } catch (error) {
            if (error.response?.status === 429) {
                throw new Error('Rate limit exceeded. Consider using an API key.');
            }
            console.error('Error fetching coin markets:', error);
            throw error;
        }
    }

    async getCoinDetails(coinId) {
        try {
            const headers = {};
            if (COINGECKO_API_KEY) headers['x-cg-demo-api-key'] = COINGECKO_API_KEY;

            const response = await axios.get(`${this.coingeckoBaseURL}/coins/${coinId}`, {
                headers,
                params: {
                    localization: false,
                    tickers: false,
                    market_data: true,
                    community_data: false,
                    developer_data: false,
                    sparkline: true
                }
            });
            return response.data;
        } catch (error) {
            console.error('Error fetching coin details:', error);
            throw error;
        }
    }

    // --- Currency Conversion ---
    async getExchangeRates(baseCurrency = 'USD') {
        try {
            if (EXCHANGE_RATE_API_KEY) {
                const response = await axios.get(
                    `https://v6.exchangerate-api.com/v6/${EXCHANGE_RATE_API_KEY}/latest/${baseCurrency}`
                );
                return response.data.rates;
            }

            const response = await axios.get(`${this.exchangeRateBaseURL}/latest/${baseCurrency}`);
            return response.data.rates;
        } catch (error) {
            console.warn('Exchange Rate API failed. Trying Fixer...');
            if (FIXER_API_KEY) {
                try {
                    const fixerResponse = await axios.get(`${this.fixerBaseURL}/latest`, {
                        params: {
                            access_key: FIXER_API_KEY,
                            base: baseCurrency,
                            symbols: 'EUR,TRY,USD,GBP,JPY'
                        }
                    });
                    return fixerResponse.data.rates;
                } catch (fixerError) {
                    console.error('Fixer fallback failed:', fixerError);
                }
            }

            return {
                USD: 1,
                EUR: 0.85,
                TRY: 27.5,
                GBP: 0.73,
                JPY: 110
            };
        }
    }

    // --- Auth ---
    async login(email, password) {
        try {
            const response = await axios.post(`${this.backendBaseURL}/api/Auth/login`, {
                EmailOrUsername: email,
                Password: password
            });
            return response.data;
        } catch (error) {
            console.error('Login error:', error);
            throw error;
        }
    }

    async register(name, username, email, password) {
        try {
            const response = await axios.post(`${this.backendBaseURL}/api/Auth/register`, {
                name,
                username,
                email,
                password
            });
            return response.data;
        } catch (error) {
            console.error('Registration error:', error);
            throw error;
        }
    }

    async getUserProfile(token) {
        try {
            const response = await axios.get(`${this.backendBaseURL}/api/user/profile`, {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            });
            return response.data;
        } catch (error) {
            console.error('Error fetching user profile:', error);
            throw error;
        }
    }

    // --- Price Alerts ---
async createPriceAlert(alertData, token) {
    try {
        console.log("ğŸ” Gönderilen alertData:", JSON.stringify(alertData, null, 2));
        console.log("ğŸ§ª Tipler:", {
  coinId: typeof alertData.coinId,
  targetPrice: typeof alertData.targetPrice,
  alertType: typeof alertData.alertType
});


        const response = await axios.post(
            `${this.backendBaseURL}/api/pricealert`,
            alertData,  // DoÄŸrudan DTO objesi
            {
                headers: {
                    Authorization: `Bearer ${token}`,
                    'Content-Type': 'application/json'
                }
            }
        );
        return response.data;
    } catch (error) {
        console.error('âŒ Price alert creation failed:', {
            request: error.config?.data,
            response: error.response?.data,
            status: error.response?.status
        });

        const errorMessage = error.response?.data?.title || 
                           error.response?.data?.message || 
                           error.message;
        throw new Error(`Alarm oluşturulamadı: ${errorMessage}`);
    }
}


    async getUserPriceAlerts(token) {
        try {
            const response = await axios.get(`${this.backendBaseURL}/api/pricealert`, {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            });
            return response.data;
        } catch (error) {
            console.error('Error fetching price alerts:', error);
            throw error;
        }
    }

    async deletePriceAlert(alertId, token) {
        try {
            const response = await axios.delete(`${this.backendBaseURL}/api/pricealert/${alertId}`, {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            });
            return response.data;
        } catch (error) {
            console.error('Error deleting price alert:', error);
            throw error;
        }
    }

    async deleteAllPriceAlerts(token) {
        try {
            const response = await axios.delete(`${this.backendBaseURL}/api/pricealert/all`, {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            });
            return response.data;
        } catch (error) {
            console.error('Error deleting all alerts:', error);
            throw error;
        }
    }

    async updateAlertStatus(alertId, isActive, token) {
        try {
            const response = await axios.put(
                `${this.backendBaseURL}/api/pricealert/${alertId}/status`,
                { isActive }, // âœ… backend model ile uyumlu nesne formatında gönder
                {
                    headers: {
                        Authorization: `Bearer ${token}`,
                        'Content-Type': 'application/json'
                    }
                }
            );
            return response.data;
        } catch (error) {
            console.error('Error updating alert status:', error);
            throw error;
        }
    }

    async getCoinsWithAlerts(token) {
        try {
            const response = await axios.get(`${this.backendBaseURL}/api/pricealert/coins-with-alerts`, {
                headers: {
                    Authorization: `Bearer ${token}`
                }
            });
            return response.data;
        } catch (error) {
            console.error('Error fetching alert coins:', error);
            throw error;
        }
    }

    // --- Favorites ---
    async addFavoriteCoin(userId, coinId) {
        try {
            const response = await axios.post(`${this.backendBaseURL}/api/favorites`, { userId, coinId });
            return response.data;
        } catch (error) {
            console.error('Error adding favorite:', error);
            throw error;
        }
    }

    async removeFavoriteCoin(userId, coinId) {
        try {
            const response = await axios.delete(`${this.backendBaseURL}/api/favorites`, {
                data: { userId, coinId }
            });
            return response.data;
        } catch (error) {
            console.error('Error removing favorite:', error);
            throw error;
        }
    }

    async getFavoriteCoins(userId) {
        try {
            const response = await axios.get(`${this.backendBaseURL}/api/favorites/${userId}`);
            return response.data;
        } catch (error) {
            console.error('Error fetching favorites:', error);
            throw error;
        }
    }

    // --- Coin DB ---
    async saveCoinsToBackend(coins) {
        try {
            const response = await axios.post(`${this.backendBaseURL}/api/coins`, { coins });
            return response.data;
        } catch (error) {
            console.error('Error saving coins:', error);
            throw error;
        }
    }

    async getCoinsFromBackend() {
        try {
            const response = await axios.get(`${this.backendBaseURL}/api/coins`);
            return response.data;
        } catch (error) {
            console.error('Error fetching backend coins:', error);
            throw error;
        }
    }

    async getBackendCoins(page = 1, pageSize = 50, search = '') {
        try {
            const response = await axios.get(`${this.backendBaseURL}/api/coin`, {
                params: { page, pageSize, search }
            });
            return response.data;
        } catch (error) {
            console.error('Error fetching paginated coins:', error);
            throw error;
        }
    }

    async syncBinanceCoins() {
        try {
            const response = await axios.post(`${this.backendBaseURL}/api/coin/sync-binance`);
            return response.data;
        } catch (error) {
            console.error('Error syncing Binance coins:', error);
            throw error;
        }
    }

    // --- Other ---
    async createWithdrawal(userId, amount, currency) {
        try {
            const response = await axios.post(`${this.backendBaseURL}/api/withdrawal`, {
                userId, amount, currency
            });
            return response.data;
        } catch (error) {
            console.error('Error creating withdrawal:', error);
            throw error;
        }
    }

    async getLogs(userId) {
        try {
            const response = await axios.get(`${this.backendBaseURL}/api/logs/${userId}`);
            return response.data;
        } catch (error) {
            console.error('Error fetching logs:', error);
            throw error;
        }
    }

    getBinanceWebSocketURL() {
        return 'wss://stream.binance.com:9443/ws/!ticker@arr';
    }

    async checkApiStatus() {
        const status = {
            coingecko: false,
            exchangeRate: false,
            backend: false,
            hasApiKeys: {
                coingecko: !!COINGECKO_API_KEY,
                exchangeRate: !!EXCHANGE_RATE_API_KEY,
                fixer: !!FIXER_API_KEY
            }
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


