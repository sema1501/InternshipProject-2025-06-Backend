import React, { useContext, useEffect, useState } from 'react';
import './Home.css';
import { CoinContext } from '../../context/CoinContext';
import { Link } from 'react-router-dom';

const Home = () => {
  const { allCoin, currency, fetchCoins, convertPrice } = useContext(CoinContext);
  const [displayCoin, setDisplayCoin] = useState([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [lastUpdated, setLastUpdated] = useState(new Date());
  const [sortBy, setSortBy] = useState('market_cap');
  const [sortDirection, setSortDirection] = useState('desc');

  const safeConvertPrice = (value, fromCurrency) => {
    if (!convertPrice) return value;
    return convertPrice(value, fromCurrency) || value;
  };

  const formatNumber = (value) => {
    if (!value || isNaN(value)) return `${currency?.symbol || 'â‚º'}0`;

    const convertedValue = safeConvertPrice(value, 'usd');
    const symbol = currency?.symbol || 'â‚º';

    if (convertedValue >= 1e12) return `${symbol}${(convertedValue / 1e12).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.')}T`;
    if (convertedValue >= 1e9) return `${symbol}${(convertedValue / 1e9).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.')}B`;
    if (convertedValue >= 1e6) return `${symbol}${(convertedValue / 1e6).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.')}M`;
    return `${symbol}${convertedValue.toFixed(0).replace(/\B(?=(\d{3})+(?!\d))/g, '.')}`;
  };

  const formatPrice = (price) => {
    if (!price || isNaN(price)) return `${currency?.symbol || 'â‚º'}0`;

    const convertedPrice = safeConvertPrice(price, 'usd');
    const symbol = currency?.symbol || 'â‚º';

    if (convertedPrice >= 1e12) return `${symbol}${(convertedPrice / 1e12).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}T`;
    if (convertedPrice >= 1e9) return `${symbol}${(convertedPrice / 1e9).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}B`;
    if (convertedPrice >= 1e6) return `${symbol}${(convertedPrice / 1e6).toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}M`;

    if (convertedPrice >= 1000) return `${symbol}${convertedPrice.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}`;
    if (convertedPrice >= 1) return `${symbol}${convertedPrice.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, '.').replace('.', ',')}`;
    return `${symbol}${convertedPrice.toFixed(4).replace(/\B(?=()+(?!\d))/g, '.').replace('.', ',')}`;
  };

  useEffect(() => {
    fetchCoins();
    const interval = setInterval(() => {
      fetchCoins();
      setLastUpdated(new Date());
    }, 60000);

    return () => clearInterval(interval);
  }, [fetchCoins]);

  useEffect(() => {
    if (!allCoin || allCoin.length === 0) {
      setDisplayCoin([]);
      return;
    }

    let filtered = allCoin.filter(
      (coin) =>
        coin?.name?.toLowerCase().includes(searchTerm.toLowerCase()) ||
        coin?.symbol?.toLowerCase().includes(searchTerm.toLowerCase())
    );

    let sorted = [...filtered];
    if (sortBy === 'volume') {
      sorted.sort((a, b) => {
        const volumeA = Number(a?.total_volume) || 0;
        const volumeB = Number(b?.total_volume) || 0;
        return sortDirection === 'asc' ? volumeA - volumeB : volumeB - volumeA;
      });
    } else if (sortBy === 'price') {
      sorted.sort((a, b) => {
        const priceA = Number(a?.current_price) || 0;
        const priceB = Number(b?.current_price) || 0;
        return sortDirection === 'asc' ? priceA - priceB : priceB - priceA;
      });
    } else {
      sorted.sort((a, b) => {
        const rankA = Number(a?.market_cap_rank) || 9999;
        const rankB = Number(b?.market_cap_rank) || 9999;
        return sortDirection === 'asc' ? rankA - rankB : rankB - rankA;
      });
    }

    setDisplayCoin(sorted);
  }, [allCoin, searchTerm, sortBy, sortDirection]);

  return (
    <div className="home">
      <div className="hero">
        <h1>Crypto Marketplace</h1>
        <p>roobit_ staj projesi...</p>
        <div className="hero-actions">
          <form onSubmit={(e) => e.preventDefault()}>
            <input
              type="text"
              placeholder="kripto ..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
            />
            <button type="submit">Arama</button>
          </form>
          <Link to="/price-alerts" className="price-alert-btn">
            ğŸ”” Fiyat Alarmı Oluştur
          </Link>
        </div>
      </div>

      <div className="crypto-table">
        <div className="table-layout header">
          <p
            onClick={() => {
              setSortBy('market_cap');
              setSortDirection(prev => (sortBy === 'market_cap' && prev === 'desc' ? 'asc' : 'desc'));
            }}
            style={{
              cursor: 'pointer',
              fontWeight: sortBy === 'market_cap' ? 'bold' : 'normal',
              userSelect: 'none',
            }}
          >
            # {sortBy === 'market_cap' && (sortDirection === 'asc' ? 'â–²' : 'â–¼')}
          </p>

          <p>İşlem Çifti</p>

          <p
            onClick={() => {
              setSortBy('price');
              setSortDirection(prev => (sortBy === 'price' && prev === 'desc' ? 'asc' : 'desc'));
            }}
            style={{
              cursor: 'pointer',
              fontWeight: sortBy === 'price' ? 'bold' : 'normal',
              userSelect: 'none',
            }}
          >
            GĞ¼ncel Fiyat {sortBy === 'price' && (sortDirection === 'asc' ? 'â–²' : 'â–¼')}
          </p>

          <p style={{ textAlign: 'center' }}>24s % DeÄŸişim</p>

          <p
            className="volume"
            onClick={() => {
              setSortBy('volume');
              setSortDirection(prev => (sortBy === 'volume' && prev === 'desc' ? 'asc' : 'desc'));
            }}
            style={{
              cursor: 'pointer',
              fontWeight: sortBy === 'volume' ? 'bold' : 'normal',
              userSelect: 'none',
              textAlign: 'right',
            }}
          >
            24s Hacim {sortBy === 'volume' && (sortDirection === 'asc' ? 'â–²' : 'â–¼')}
          </p>
        </div>

        {displayCoin.length === 0 ? (
          <p>YĞ¼kleniyor veya veri yok...</p>
        ) : (
          displayCoin.slice(0, 50).map((item = {}, index) => (
            <Link
              to={`/coin/${item?.symbol?.toLowerCase() || ''}`}
              className="table-layout link-row"
              key={item?.id || index}
            >
              <p>{item?.market_cap_rank || index + 1}</p>
              <p className="coin-name">
                {item?.image && (
                  <img 
                    src={item.image} 
                    alt={item?.name || 'Coin'} 
                    width="20"
                    onError={(e) => {
                      e.target.onerror = null; 
                      e.target.src = '/default-coin.png';
                    }}
                  />
                )}
                {item?.name || 'N/A'} ({item?.symbol?.toUpperCase() || 'N/A'})
              </p>
              <p className={`price-cell ${item?.price_change_percentage_24h >= 0 ? 'up' : 'down'}`}>
                {formatPrice(item?.current_price)}
              </p>
              <p
                style={{
                  color: item?.price_change_percentage_24h >= 0 ? 'var(--up-color)' : 'var(--down-color)',
                  textAlign: 'center',
                }}
              >
                {item?.price_change_percentage_24h
                  ? `${item.price_change_percentage_24h.toFixed(2)}%`
                  : 'N/A'}
              </p>
              <p className="volume">{formatNumber(item?.total_volume)}</p>
            </Link>
          ))
        )}
      </div>
    </div>
  );
};

export default Home;

