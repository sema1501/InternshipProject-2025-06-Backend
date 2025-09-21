import React, { useContext } from 'react';
import { CoinContext } from '../../context/CoinContext';
import './ApiStatus.css';

const ApiStatus = () => {
    const { apiStatus, apiConfig } = useContext(CoinContext);

    if (!apiStatus) return null;

    return (
        <div className="api-status">
            <h3>API Status</h3>
            
            <div className="status-grid">
                <div className="status-item">
                    <span className="status-label">CoinGecko:</span>
                    <span className={`status-indicator ${apiStatus.coingecko ? 'online' : 'offline'}`}>
                        {apiStatus.coingecko ? 'ğŸŸ¢ Online' : 'ğŸ”´ Offline'}
                    </span>
                    <span className="api-key-status">
                        {apiConfig.hasApiKeys.coingecko ? 'ğŸ”‘ API Key' : 'ğŸ†“ Free Tier'}
                    </span>
                </div>

                <div className="status-item">
                    <span className="status-label">Exchange Rate:</span>
                    <span className={`status-indicator ${apiStatus.exchangeRate ? 'online' : 'offline'}`}>
                        {apiStatus.exchangeRate ? 'ğŸŸ¢ Online' : 'ğŸ”´ Offline'}
                    </span>
                    <span className="api-key-status">
                        {apiConfig.hasApiKeys.exchangeRate ? 'ğŸ”‘ API Key' : 'ğŸ†“ Free Tier'}
                    </span>
                </div>

                <div className="status-item">
                    <span className="status-label">Backend:</span>
                    <span className={`status-indicator ${apiStatus.backend ? 'online' : 'offline'}`}>
                        {apiStatus.backend ? 'ğŸŸ¢ Online' : 'ğŸ”´ Offline'}
                    </span>
                    <span className="api-key-status">
                        {apiConfig.backendUrl}
                    </span>
                </div>

                {apiConfig.hasApiKeys.fixer && (
                    <div className="status-item">
                        <span className="status-label">Fixer.io:</span>
                        <span className="status-indicator">ğŸ”‘ Backup API</span>
                    </div>
                )}
            </div>

            <div className="api-info">
                <h4>API Key Status:</h4>
                <ul>
                    <li>CoinGecko: {apiConfig.hasApiKeys.coingecko ? 'âœ… Configured' : 'âŒ Not configured (using free tier)'}</li>
                    <li>Exchange Rate: {apiConfig.hasApiKeys.exchangeRate ? 'âœ… Configured' : 'âŒ Not configured (using free tier)'}</li>
                    <li>Fixer.io: {apiConfig.hasApiKeys.fixer ? 'âœ… Configured (backup)' : 'âŒ Not configured'}</li>
                </ul>
                
                <div className="api-limits">
                    <h4>Rate Limits:</h4>
                    <ul>
                        <li>CoinGecko Free: 30 calls/minute | Pro: 500 calls/minute</li>
                        <li>Exchange Rate Free: 1,500 calls/month | Pro: 100,000+ calls/month</li>
                        <li>Binance WebSocket: Unlimited (public stream)</li>
                    </ul>
                </div>
            </div>
        </div>
    );
};

export default ApiStatus;

