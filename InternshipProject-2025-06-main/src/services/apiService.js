import axios from 'axios';

// API Configuration
const COINGECKO_API_KEY = process.env.REACT_APP_COINGECKO_API_KEY;
const EXCHANGE_RATE_API_KEY = process.env.REACT_APP_EXCHANGE_RATE_API_KEY;
const FIXER_API_KEY = process.env.REACT_APP_FIXER_API_KEY;
const BACKEND_URL = process.env.REACT_APP_BACKEND_URL || 'http://localhost:5000';

// API Service Class
class ApiService {
    constructor() {
        this.coingeckoBaseURL = 'https://api.coingecko.com/api/v3';
        this.exchangeRateBaseURL = 'https://api.exchangerate-api.com/v4';
        this.fixerBaseURL = 'http://data.fixer.io/api';
        this.backendBaseURL = BACKEND_URL;
    }

    // CoinGecko API calls
    async getCoinMarkets(vsCurrency = 'usd', perPage = 100, page = 1) {
        try {
            const headers = {};
            if (COINGECKO_API_KEY) {
                headers['x-cg-demo-api-key'] = COINGECKO_API_KEY;
            }

            const response = await axios.get(
                `${this.coingeckoBaseURL}/coins/markets`,
                {
                    headers,
                    params: {
                        vs_currency: vsCurrency,
                        order: 'market_cap_desc',
                        per_page: perPage,
                        page: page,
                        sparkline: false,
                        price_change_percentage: '24h'
                    }
                }
            );
            return response.data;
        } catch (error) {
            console.error('Error fetching coin markets:', error);
            if (error.response?.status === 429) {
                throw new Error('Rate limit exceeded. Consider using an API key.');
            }
            throw error;
        }
    }

    async getCoinDetails(coinId) {
        try {
            const headers = {};
            if (COINGECKO_API_KEY) {
                headers['x-cg-demo-api-key'] = COINGECKO_API_KEY;
            }

            const response = await axios.get(
                `${this.coingeckoBaseURL}/coins/${coinId}`,
                {
                    headers,
                    params: {
                        localization: false,
                        tickers: false,
                        market_data: true,
                        community_data: false,
                        developer_data: false,
                        sparkline: true
                    }
                }
            );
            return response.data;
        } catch (error) {
            console.error('Error fetching coin details:', error);
            throw error;
        }
    }

    // Exchange Rate API calls
    async getExchangeRates(baseCurrency = 'USD') {
        try {
            let response;
            
            // Try premium API first if key is available
            if (EXCHANGE_RATE_API_KEY) {
                response = await axios.get(
                    `https://v6.exchangerate-api.com/v6/${EXCHANGE_RATE_API_KEY}/latest/${baseCurrency}`
                );
            } else {
                // Use free tier
                response = await axios.get(
                    `${this.exchangeRateBaseURL}/latest/${baseCurrency}`
                );
            }
            
            return response.data.rates;
        } catch (error) {
            console.error('Error fetching exchange rates from primary API:', error);
            
            // Try Fixer.io as backup
            if (FIXER_API_KEY) {
                try {
                    const fixerResponse = await axios.get(
                        `${this.fixerBaseURL}/latest`,
                        {
                            params: {
                                access_key: FIXER_API_KEY,
                                base: baseCurrency,
                                symbols: 'EUR,TRY,USD,GBP,JPY'
                            }
                        }
                    );
                    return fixerResponse.data.rates;
                } catch (fixerError) {
                    console.error('Error fetching from Fixer.io:', fixerError);
                }
            }
            
            // Return fallback rates
            return {
                USD: 1,
                EUR: 0.85,
                TRY: 27.5,
                GBP: 0.73,
                JPY: 110
            };
        }
    }

    // Backend API calls (for authentication, user data, etc.)
    async login(credentials) {
        try {
            const response = await axios.post(
                `${this.backendBaseURL}/api/auth/login`,
                credentials
            );
            return response.data;
        } catch (error) {
            console.error('Login error:', error);
            throw error;
        }
    }

    async register(userData) {
        try {
            const response = await axios.post(
                `${this.backendBaseURL}/api/auth/register`,
                userData
            );
            return response.data;
        } catch (error) {
            console.error('Registration error:', error);
            throw error;
        }
    }

    async getUserProfile(token) {
        try {
            const response = await axios.get(
                `${this.backendBaseURL}/api/user/profile`,
                {
                    headers: {
                        Authorization: `Bearer ${token}`
                    }
                }
            );
            return response.data;
        } catch (error) {
            console.error('Error fetching user profile:', error);
            throw error;
        }
    }

    // WebSocket configuration
    getBinanceWebSocketURL() {
        return 'wss://stream.binance.com:9443/ws/!ticker@arr';
    }

    // API status check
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
            // Check CoinGecko
            await axios.get(`${this.coingeckoBaseURL}/ping`);
            status.coingecko = true;
        } catch (error) {
            console.warn('CoinGecko API not available');
        }

        try {
            // Check Exchange Rate API
            await axios.get(`${this.exchangeRateBaseURL}/latest/USD`);
            status.exchangeRate = true;
        } catch (error) {
            console.warn('Exchange Rate API not available');
        }

        try {
            // Check Backend
            await axios.get(`${this.backendBaseURL}/api/hello`);
            status.backend = true;
        } catch (error) {
            console.warn('Backend API not available');
        }

        return status;
    }
}

// Export singleton instance
const apiService = new ApiService();
export default apiService;
