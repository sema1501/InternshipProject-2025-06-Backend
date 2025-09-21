import { createContext, useState, useEffect, useRef, useCallback } from "react";
import apiService from '../services/apiService';

export const CoinContext = createContext();

// API Configuration
const COINGECKO_API_KEY = process.env.REACT_APP_COINGECKO_API_KEY;
const EXCHANGE_RATE_API_KEY = process.env.REACT_APP_EXCHANGE_RATE_API_KEY;
const FIXER_API_KEY = process.env.REACT_APP_FIXER_API_KEY;
const BACKEND_URL = process.env.REACT_APP_BACKEND_URL || 'http://localhost:5000';
const DEFAULT_CURRENCY = process.env.REACT_APP_DEFAULT_CURRENCY || 'try';
const COINS_PER_PAGE = process.env.REACT_APP_COINS_PER_PAGE || 100;

export const CoinContextProvider = ({ children }) => {
    const [allCoin, setAllCoin] = useState([]);
    const [currency, setCurrency] = useState({
        name: DEFAULT_CURRENCY,
        symbol: DEFAULT_CURRENCY === "try" ? "â‚º" : DEFAULT_CURRENCY === "eur" ? "â‚¬" : "$"
    });
    const [exchangeRates, setExchangeRates] = useState({
        usd: 1,
        eur: 0.85,
        try: 27.5
    });
    const [apiStatus, setApiStatus] = useState({
        coingecko: false,
        exchangeRate: false,
        backend: false,
        hasApiKeys: {
            coingecko: false,
            exchangeRate: false,
            fixer: false
        }
    });
    const wsRef = useRef(null);

    // Fetch exchange rates
    const fetchExchangeRates = useCallback(async () => {
        try {
            const rates = await apiService.getExchangeRates('USD');
            setExchangeRates({
                usd: 1,
                eur: rates.EUR || 0.85,
                try: rates.TRY || 27.5
            });
        } catch (error) {
            console.error("Error fetching exchange rates:", error);
            // Fallback to static rates
            setExchangeRates({
                usd: 1,
                eur: 0.85,
                try: 27.5
            });
        }
    }, []);

    const fetchCoins = useCallback(async () => {
        try {
            const coinData = await apiService.getCoinMarkets('usd', COINS_PER_PAGE, 1);
            setAllCoin(coinData);
        } catch (error) {
            console.error("Error fetching coin data:", error);
            
            if (error.message.includes('Rate limit exceeded')) {
                console.error("Consider using an API key for higher limits.");
            }
        }
    }, []);

    // Convert price based on selected currency
    const convertPrice = useCallback((price, fromCurrency = 'usd') => {
        if (!price || !exchangeRates) return 0;
        
        // Convert to USD first if not already
        let priceInUSD = price;
        if (fromCurrency !== 'usd') {
            priceInUSD = price / exchangeRates[fromCurrency];
        }
        
        // Convert to target currency
        return priceInUSD * exchangeRates[currency.name];
    }, [exchangeRates, currency.name]);

    useEffect(() => {
        // Check API status first
        apiService.checkApiStatus().then(status => {
            setApiStatus(status);
        });
        
        fetchExchangeRates(); // Fetch exchange rates first
        fetchCoins();

        // Close previous connection if exists
        if (wsRef.current) {
            wsRef.current.close();
        }

        // Set up new WebSocket connection
        const wsUrl = apiService.getBinanceWebSocketURL();
        wsRef.current = new WebSocket(wsUrl);

        const handleWebSocketMessage = (event) => {
            const data = JSON.parse(event.data);
            setAllCoin(prevCoins => {
                return prevCoins.map(coin => {
                    const symbol = `${coin.symbol.toLowerCase()}usdt`;
                    const ticker = data.find(t => t.s === symbol.toUpperCase());
                    if (ticker) {
                        const basePrice = parseFloat(ticker.c);
                        return {
                            ...coin,
                            current_price: basePrice,
                            price_change_percentage_24h: parseFloat(ticker.P),
                            market_cap: basePrice * (coin.circulating_supply || 0)
                        };
                    }
                    return coin;
                });
            });
        };

        wsRef.current.onopen = () => {
            console.log('WebSocket connected');
        };

        wsRef.current.onmessage = handleWebSocketMessage;

        wsRef.current.onerror = (error) => {
            console.error('WebSocket error:', error);
        };

        wsRef.current.onclose = () => {
            console.log('WebSocket disconnected');
        };

        return () => {
            if (wsRef.current) {
                wsRef.current.close();
            }
        };
    }, [fetchCoins, fetchExchangeRates]);

    const contextValue = {
        allCoin,
        currency,
        setCurrency,
        fetchCoins,
        exchangeRates,
        convertPrice,
        ws: wsRef.current,
        apiStatus,
        apiService,
        apiConfig: {
            backendUrl: BACKEND_URL,
            coinsPerPage: COINS_PER_PAGE,
            hasApiKeys: {
                coingecko: !!COINGECKO_API_KEY,
                exchangeRate: !!EXCHANGE_RATE_API_KEY,
                fixer: !!FIXER_API_KEY
            }
        }
    };

    return (
        <CoinContext.Provider value={contextValue}>
            {children}
        </CoinContext.Provider>
    );
};

// Only export the provider as default
export default CoinContextProvider;
