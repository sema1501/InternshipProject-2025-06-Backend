import React, { useEffect, useState, useRef } from 'react';
import './DepthBook.css';

const BINANCE_WS_URL = 'wss://stream.binance.com:9443/ws/btcusdt@depth20@100ms';

function formatNumber(num, digits = 4) {
  return Number(num).toLocaleString('en-US', {
    minimumFractionDigits: digits,
    maximumFractionDigits: digits,
  });
}

const DepthBook = () => {
  const [bids, setBids] = useState([]);
  const [asks, setAsks] = useState([]);
  const ws = useRef(null);

  useEffect(() => {
    ws.current = new WebSocket(BINANCE_WS_URL);
    ws.current.onmessage = (event) => {
      const data = JSON.parse(event.data);
      if (data.bids && data.asks) {
        setBids(data.bids.slice(0, 10));
        setAsks(data.asks.slice(0, 10));
      }
    };
    return () => {
      ws.current && ws.current.close();
    };
  }, []);

  // Toplam USDT hesaplama
  const calcTotal = (arr) => {
    let total = 0;
    return arr.map(([price, qty]) => {
      total += parseFloat(price) * parseFloat(qty);
      return total;
    });
  };
  const bidsTotal = calcTotal(bids);
  const asksTotal = calcTotal(asks);

  return (
    <div className="depth-book-container">
      <h2>BTC/USDT Derinlik Ekranı</h2>
      <div className="depth-book-tables">
        <table className="depth-table bids">
          <thead>
            <tr>
              <th>Fiyat (USDT)</th>
              <th>Miktar (BTC)</th>
              <th>Toplam (USDT)</th>
            </tr>
          </thead>
          <tbody>
            {bids.map(([price, qty], i) => (
              <tr key={i}>
                <td className="bid-price">{formatNumber(price, 2)}</td>
                <td>{formatNumber(qty, 6)}</td>
                <td>{formatNumber(bidsTotal[i], 2)}</td>
              </tr>
            ))}
          </tbody>
        </table>
        <table className="depth-table asks">
          <thead>
            <tr>
              <th>Fiyat (USDT)</th>
              <th>Miktar (BTC)</th>
              <th>Toplam (USDT)</th>
            </tr>
          </thead>
          <tbody>
            {asks.map(([price, qty], i) => (
              <tr key={i}>
                <td className="ask-price">{formatNumber(price, 2)}</td>
                <td>{formatNumber(qty, 6)}</td>
                <td>{formatNumber(asksTotal[i], 2)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default DepthBook;


