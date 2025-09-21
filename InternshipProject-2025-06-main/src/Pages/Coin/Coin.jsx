import React, { useState, useEffect, useContext, useRef } from 'react';
import './Coin.css';
import { useParams } from 'react-router-dom';
import { CoinContext } from '../../context/CoinContext';
import axios from 'axios';
import Chart from 'react-apexcharts';

const BinanceCoin = () => {
  const { coinId } = useParams();
  const [coinData, setCoinData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const { currency, convertPrice } = useContext(CoinContext);
  const ws = useRef(null);
  const [isConnected, setIsConnected] = useState(false);
  const [chartData, setChartData] = useState({
    series: [],
    options: {
      chart: {
        type: 'candlestick',
        height: 350,
      },
      title: {
        text: `${coinId ? coinId.toUpperCase() : ''} Price Chart`,
        align: 'left'
      },
      xaxis: {
        type: 'datetime'
      },
      yaxis: {
        tooltip: {
          enabled: true
        }
      }
    }
  });

  // Binance uses different symbols (e.g., BTCUSDT, ETHUSDT)
  const binanceSymbol = `${coinId}${currency.name}`.toUpperCase();

  useEffect(() => {
    const fetchInitialData = async () => {
      try {
        setLoading(true);
        setError(null);
        
        const [tickerResponse, infoResponse, klinesResponse, historicalData] = await Promise.all([
          axios.get(`https://api.binance.com/api/v3/ticker/24hr?symbol=${binanceSymbol}`),
          axios.get(`https://api.binance.com/api/v3/exchangeInfo?symbol=${binanceSymbol}`),
          axios.get(`https://api.binance.com/api/v3/klines`, {
            params: {
              symbol: binanceSymbol,
              interval: '1d',
              startTime: new Date(Date.now() - 90 * 24 * 60 * 60 * 1000).getTime(),
              limit: 1
            }
          }),
          axios.get(`https://api.binance.com/api/v3/klines`, {
            params: {
              symbol: binanceSymbol,
              interval: '1h',
              limit: 24 * 7 // 1 week of hourly data
            }
          })
        ]);

        const formattedData = {
          symbol: coinId.toUpperCase(),
          price: parseFloat(tickerResponse.data.lastPrice),
          priceChange24h: parseFloat(tickerResponse.data.priceChangePercent),
          volume24h: parseFloat(tickerResponse.data.volume),
          marketCap: parseFloat(tickerResponse.data.lastPrice) * parseFloat(tickerResponse.data.volume),
          priceChange90d: calculate90DayChange(klinesResponse.data, tickerResponse.data.lastPrice),
        };

        setCoinData(formattedData);
        setupWebSocket();
        prepareChartData(historicalData.data);
      } catch (err) {
        console.error("Binance API Error:", err);
        setError(err.response?.data?.msg || err.message || 'Failed to fetch data from Binance');
      } finally {
        setLoading(false);
      }
    };

    fetchInitialData();

    return () => {
      // Clean up WebSocket on component unmount
      if (ws.current) {
        ws.current.close();
      }
    };
  }, [coinId, currency.name]);

  const prepareChartData = (klines) => {
    const seriesData = klines.map(kline => ({
      x: new Date(kline[0]),
      y: [
        parseFloat(kline[1]), // open
        parseFloat(kline[2]), // high
        parseFloat(kline[3]), // low
        parseFloat(kline[4])  // close
      ]
    }));

    setChartData(prev => ({
      ...prev,
      series: [{
        data: seriesData
      }],
      options: {
        ...prev.options,
        title: {
          ...prev.options.title,
          text: `${coinId ? coinId.toUpperCase() : ''} Price Chart (${currency.symbol})`
        }
      }
    }));
  };

  const setupWebSocket = () => {
    // Close previous connection if exists
    if (ws.current) {
      ws.current.close();
    }

    const wsUrl = `wss://stream.binance.com:9443/ws/${binanceSymbol.toLowerCase()}@ticker`;
    ws.current = new WebSocket(wsUrl);

    ws.current.onopen = () => {
      setIsConnected(true);
      console.log('WebSocket connected');
    };

    ws.current.onmessage = (e) => {
      const message = JSON.parse(e.data);
      updateCoinData(message);
    };

    ws.current.onerror = (e) => {
      console.error('WebSocket error:', e);
      setIsConnected(false);
    };

    ws.current.onclose = () => {
      setIsConnected(false);
      console.log('WebSocket disconnected');
      // Attempt to reconnect after a delay
      setTimeout(setupWebSocket, 5000);
    };
  };

  const updateCoinData = (wsData) => {
    setCoinData(prevData => ({
      ...prevData,
      price: parseFloat(wsData.c),
      priceChange24h: parseFloat(wsData.P),
      volume24h: parseFloat(wsData.v),
      marketCap: parseFloat(wsData.c) * parseFloat(wsData.v),
      // 90d change remains the same as it's not updated via WebSocket
    }));
  };

  function calculate90DayChange(klinesData, currentPrice) {
    if (!klinesData || !klinesData.length) return 0;
    const oldPrice = parseFloat(klinesData[0][1]);
    return ((currentPrice - oldPrice) / oldPrice) * 100;
  }

  const formatNumber = (value) => {
  if (!value || isNaN(value)) return `â‚º0`;  // Return â‚º0 if the value is falsy or not a valid number

  // Convert USD value to selected currency
  const convertedValue = convertPrice ? convertPrice(value, 'usd') : value;
  const symbol = currency.symbol || 'â‚º';

  // Formatting for large numbers (trillions, billions, millions)
  if (convertedValue >= 1e12) return `${symbol}${(convertedValue / 1e12).toFixed(2).replace('.', ',')}T`;
  if (convertedValue >= 1e9) return `${symbol}${(convertedValue / 1e9).toFixed(2).replace('.', ',')}B`;
  if (convertedValue >= 1e6) return `${symbol}${(convertedValue / 1e6).toFixed(2).replace('.', ',')}M`;

  // Default formatting for smaller numbers with Turkish conventions
  return `${symbol}${convertedValue.toLocaleString('tr-TR').replace('.', ',')}`;
};


  if (loading) return <div className="loading">Loading from Binance...</div>;
  if (error) return <div className="error">Binance Error: {error}</div>;
  if (!coinData) return <div className="error">No Binance data available</div>;

  return (
    <div className="binance-container">
      <div className="coin-header">
        <h1>
          {coinData.name} ({coinData.symbol})
        </h1>
        <div className={`connection-status ${isConnected ? 'connected' : 'disconnected'}`}>
          {isConnected ? 'Live' : 'Disconnected'}
        </div>
      </div>

      <div className="binance-stats">
        <div className="stat-card">
          <h3>GĞ¼ncel Fiyat</h3>
          <p>{currency.symbol} {formatNumber(coinData.price)}</p>
        </div>

        <div className="stat-card">
          <h3>24s DeÄŸişim</h3>
          <p className={coinData.priceChange24h >= 0 ? 'positive' : 'negative'}>
            {coinData.priceChange24h.toFixed(2)}%
          </p>
        </div>

        <div className="stat-card">
          <h3>24s Hacim</h3>
          <p>{currency.symbol} {formatNumber(coinData.volume24h)}</p>
        </div>

        <div className="stat-card">
          <h3>Piyasa DeÄŸeri</h3>
          <p>{currency.symbol}{formatNumber(coinData.marketCap)}</p>
        </div>

        <div className="stat-card">
          <h3>Fiyat DeÄŸişimi(90 gĞ¼n)</h3>
          <p className={coinData.priceChange90d >= 0 ? 'positive' : 'negative'}>
            {coinData.priceChange90d.toFixed(2)}%
          </p>
        </div>
      </div>

      <div className="chart-container">
        <Chart
          options={chartData.options}
          series={chartData.series}
          type="candlestick"
          height={350}
        />
      </div>
    </div>
  );
};

export default BinanceCoin;

