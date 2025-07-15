import React, { useContext, useEffect, useState } from 'react';
import './Home.css';
import { CoinContext } from '../../context/CoinContext';
import { Link } from 'react-router-dom';

const Home = () => {
  const { allCoin, currency, fetchCoins, convertPrice } = useContext(CoinContext);
  const [displayCoin, setDisplayCoin] = useState([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [lastUpdated, setLastUpdated] = useState(new Date());
  const [sortBy, setSortBy] = useState('market_cap'); // Default sort by market cap

const formatNumber = (value) => {
  if (!value || isNaN(value)) return `${currency.symbol}0`;
  
  // Convert USD value to selected currency
  const convertedValue = convertPrice ? convertPrice(value, 'usd') : value;
  
  if (convertedValue >= 1e12) return `${currency.symbol}${(convertedValue / 1e12).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.')}T`;
  if (convertedValue >= 1e9) return `${currency.symbol}${(convertedValue / 1e9).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.')}B`;
  if (convertedValue >= 1e6) return `${currency.symbol}${(convertedValue / 1e6).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.')}M`;
  return `${currency.symbol}${convertedValue.toFixed(0).replace(/\B(?=(\d{3})+(?!\d))/g, '.')}`;
};
// Format price based on value and currency
const formatPrice = (price) => {
  if (!price || isNaN(price)) return `${currency.symbol}0`;

  // Convert USD price to selected currency
  const convertedPrice = convertPrice ? convertPrice(price, 'usd') : price;
  
  // Get the correct symbol based on currency
  const symbol = currency.symbol || '₺'; // Default to ₺ if not specified

  // Formatting for large numbers (trillions, billions, millions)
  if (convertedPrice >= 1e12) return `${symbol}${(convertedPrice / 1e12).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}T`;
  if (convertedPrice >= 1e9) return `${symbol}${(convertedPrice / 1e9).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}B`;
  if (convertedPrice >= 1e6) return `${symbol}${(convertedPrice / 1e6).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}M`;

  // Default formatting based on price size
  if (convertedPrice >= 1000) return `${symbol}${convertedPrice.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}`;
  if (convertedPrice >= 1) return `${symbol}${convertedPrice.toFixed(4).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}`;
  return `${symbol}${convertedPrice.toFixed(8).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}`;
};
  // Auto-refresh data every 60 seconds
  useEffect(() => {
    console.log('Fetching coins at', new Date().toLocaleString());
    fetchCoins(); // Initial fetch
    const interval = setInterval(() => {
      console.log('Interval fetch at', new Date().toLocaleString());
      fetchCoins();
      setLastUpdated(new Date());
    }, 60000);

    return () => clearInterval(interval);
  }, [fetchCoins]);

  // Filter and sort coins
  useEffect(() => {
    // Debug: Log allCoin data to check total_volume and current_price
    console.log('allCoin data:', allCoin.map(coin => ({
      name: coin.name,
      symbol: coin.symbol,
      total_volume: coin.total_volume,
      current_price: coin.current_price,
      market_cap_rank: coin.market_cap_rank
    })));

    // Check if allCoin is empty
    if (!allCoin || allCoin.length === 0) {
      console.warn('allCoin is empty or undefined');
      setDisplayCoin([]);
      return;
    }

    let filtered = allCoin.filter(
      (coin) =>
        coin.name?.toLowerCase().includes(searchTerm.toLowerCase()) ||
        coin.symbol?.toLowerCase().includes(searchTerm.toLowerCase())
    );

    // Debug: Log filtered coins
    console.log('Filtered coins:', filtered.map(coin => ({
      name: coin.name,
      total_volume: coin.total_volume,
      current_price: coin.current_price
    })));

    // Apply sorting
    let sorted = [...filtered]; // Create a copy to avoid mutating filtered array
    if (sortBy === 'volume') {
      console.log('Applying volume sort');
      sorted = sorted.sort((a, b) => {
        const volumeA = Number(a.total_volume) || 0;
        const volumeB = Number(b.total_volume) || 0;
        return volumeB - volumeA; // Descending order
      });
    } else if (sortBy === 'price') {
      console.log('Applying price sort');
      sorted = sorted.sort((a, b) => {
        const priceA = Number(a.current_price) || 0;
        const priceB = Number(b.current_price) || 0;
        return priceB - priceA; // Descending order
      });
    } else {
      console.log('Applying market cap rank sort');
      sorted = sorted.sort((a, b) => {
        const rankA = Number(a.market_cap_rank) || 9999;
        const rankB = Number(b.market_cap_rank) || 9999;
        return rankA - rankB; // Ascending order for market cap rank
      });
    }

    // Debug: Log sorted coins
    console.log('Sorted coins:', sorted.map(coin => ({
      name: coin.name,
      total_volume: coin.total_volume,
      current_price: coin.current_price
    })));

    setDisplayCoin(sorted);
  }, [allCoin, searchTerm, sortBy]);

  return (
    <div className="Ana Sayfa">
      <div className="hero">
        <h1>Crypto Marketplace</h1>
        <p>roobit_ staj projesi...</p>
        <form onSubmit={(e) => e.preventDefault()}>
          <input
            type="text"
            placeholder="kripto ..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
          <button type="submit">Arama</button>
        </form>
        <div style={{ marginTop: '1rem' }}>
          <label htmlFor="sortBy">Sırala: </label>
          <select id="sortBy" value={sortBy} onChange={(e) => {
            console.log('Sort changed to:', e.target.value);
            setSortBy(e.target.value);
          }}>
            <option value="market_cap">Varsayılan</option>
            <option value="price">Güncel Fiyata Göre</option>
            <option value="volume">Hacim Değişimine Göre</option>
          </select>
        </div>
      </div>
      <div className="crypto-table">
        <div className="table-layout header">
          <p>#</p>
          <p>İşlem Çifti</p>
          <p>Güncel Fiyat</p>
          <p style={{ textAlign: 'center' }}>24s % Değişim</p>
          <p className="volume">24s Hacim</p>
        </div>
        {displayCoin.length === 0 ? (
          <p>Yükleniyor veya veri yok...</p>
        ) : (
          displayCoin.slice(0, 50).map((item, index) => (
            <Link
              to={`/coin/${item.symbol?.toLowerCase() || ''}`}
              className="table-layout link-row"
              key={item.id || index}
            >
              <p>{item.market_cap_rank || index + 1}</p>
              <p className="coin-name">
                <img src={item.image} alt={item.name || 'Coin'} width="20" />
                {item.name || 'N/A'} ({item.symbol?.toUpperCase() || 'N/A'})
              </p>
              <p className={`price-cell ${item.price_change_percentage_24h }`}>
                {formatPrice(item.current_price)}
              </p>
              <p
                style={{
                  color: item.price_change_percentage_24h >= 0 ? 'var(--up-color)' : 'var(--down-color)',
                  textAlign: 'center',
                }}
              >
                {item.price_change_percentage_24h
                  ? `${item.price_change_percentage_24h.toFixed(2)}%`
                  : 'N/A'}
              </p>
              <p className="volume">{formatNumber(item.total_volume)}</p>
            </Link>
          ))
        )}
      </div>
    </div>
  );
};

export default Home;