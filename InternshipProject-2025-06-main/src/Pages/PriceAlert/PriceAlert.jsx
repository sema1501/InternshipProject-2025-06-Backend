import React, { useState, useEffect, useContext } from 'react';
import './PriceAlert.css';
import apiService from '../../services/apiService';
import { CoinContext } from '../../context/CoinContext';

const PriceAlert = () => {
    const { allCoin, currency } = useContext(CoinContext);
    const [coins, setCoins] = useState([]);
    const [filteredCoins, setFilteredCoins] = useState([]);
    const [searchTerm, setSearchTerm] = useState('');
    const [alerts, setAlerts] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showCreateForm, setShowCreateForm] = useState(false);
    const [selectedCoin, setSelectedCoin] = useState('');
    const [targetPrice, setTargetPrice] = useState('');
    const [alertType, setAlertType] = useState('ABOVE');
    const [notes, setNotes] = useState('');
    const token = localStorage.getItem('authToken');

    useEffect(() => {
        if (token) {
            fetchAlerts();
        }
    }, [token]);

    useEffect(() => {
        if (allCoin && allCoin.length > 0) {
            setCoins(allCoin);
            setFilteredCoins(allCoin);
        }
    }, [allCoin]);

    useEffect(() => {
        if (!searchTerm.trim()) {
            setFilteredCoins(coins);
        } else {
            const filtered = coins.filter(coin =>
                coin?.name?.toLowerCase().includes(searchTerm.toLowerCase()) ||
                coin?.symbol?.toLowerCase().includes(searchTerm.toLowerCase()) ||
                coin?.id?.toLowerCase().includes(searchTerm.toLowerCase())
            );
            setFilteredCoins(filtered);
        }
    }, [searchTerm, coins]);

    const fetchAlerts = async () => {
        try {
            setLoading(true);
            const alertsData = await apiService.getUserPriceAlerts(token);
            setAlerts(alertsData || []);
        } catch (error) {
            console.error('Error fetching alerts:', error);
        } finally {
            setLoading(false);
        }
    };

    const handleCreateAlert = async (e) => {
    e.preventDefault();

    const parsedPrice = parseFloat(targetPrice);
    if (!selectedCoin || isNaN(parsedPrice) || parsedPrice <= 0) {
        alert('LĞ¼tfen geçerli bir coin ve pozitif hedef fiyat girin!');
        return;
    }

    // API'nin beklediÄŸi formatta veri oluştur (createAlertDto içinde)
   const requestData = {
    coinId: selectedCoin,
    targetPrice: parseFloat(targetPrice),
    alertType: alertType.toUpperCase(),
    notes: notes?.trim() || ""
};

    
    console.log("Gönderilen veri:", requestData);
    console.log("Token deÄŸerim:", token);
    

    try {
        const result = await apiService.createPriceAlert(requestData, token);
        alert('Fiyat alarmı başarıyla oluşturuldu!');
        setSelectedCoin('');
        setTargetPrice('');
        setNotes('');
        setSearchTerm('');
        setShowCreateForm(false);
        await fetchAlerts();
    } catch (error) {
    try {
        const raw = error.response?.data;

        // EÄŸer response JSON ise, ayrıştır
        if (raw instanceof Blob) {
            const text = await raw.text();
            console.error('âŒ Price alert creation failed (from Blob):', text);
            alert('Alarm oluşturulamadı! Hata:\n' + text);
        } else if (typeof raw === 'string') {
            console.error('âŒ Price alert creation failed (string):', raw);
            alert('Alarm oluşturulamadı! Hata:\n' + raw);
        } else if (raw?.errors) {
            const messages = Object.entries(raw.errors)
                .map(([field, msgs]) => `${field}: ${msgs.join(', ')}`)
                .join('\n');
            alert(`Alarm oluşturulamadı!\n${messages}`);
        } else if (raw?.title) {
            alert(`Alarm oluşturulamadı!\n${raw.title}`);
        } else {
            alert('Alarm oluşturulamadı! Bilinmeyen hata:\n' + JSON.stringify(raw || error.message));
        }
    } catch (e) {
        console.error('Hata mesajı çözĞ¼mlenemedi:', e);
        alert('Alarm oluşturulamadı! Hata okunamadı.');
    }
}


};


    const handleDeleteAlert = async (alertId) => {
        if (window.confirm('Bu alarmı silmek istediÄŸinizden emin misiniz?')) {
            try {
                await apiService.deletePriceAlert(alertId, token);
                await fetchAlerts();
                alert('Alarm başarıyla silindi!');
            } catch (error) {
                console.error('Error deleting alert:', error);
                alert('Alarm silinirken hata oluştu!');
            }
        }
    };

    const handleToggleAlert = async (alertId, currentStatus) => {
        try {
            await apiService.updateAlertStatus(alertId, !currentStatus, token);
            await fetchAlerts();
        } catch (error) {
            console.error('Error updating alert status:', error);
            alert('Alarm durumu gĞ¼ncellenirken hata oluştu!');
        }
    };

    const formatPrice = (price) => {
        if (!price || isNaN(price)) return `${currency?.symbol || '$'}0`;

        return new Intl.NumberFormat('tr-TR', {
            style: 'currency',
            currency: currency?.name === 'try' ? 'TRY' : currency?.name === 'eur' ? 'EUR' : 'USD',
            minimumFractionDigits: 2,
            maximumFractionDigits: 6
        }).format(price);
    };

    const getCurrentPrice = (coinId) => {
        const coin = allCoin.find(c => c.id === coinId);
        return coin?.current_price || 0;
    };

    const formatDate = (dateString) => {
        return new Date(dateString).toLocaleString('tr-TR');
    };

    if (!token) {
        return (
            <div className="price-alert-container">
                <div className="auth-required">
                    <h2>Giriş Gerekli</h2>
                    <p>Fiyat alarmı oluşturmak için Giriş yapmalısınız.</p>
                </div>
            </div>
        );
    }

    return (
        <div className="price-alert-container">
            <div className="price-alert-header">
                <h1>Fiyat Alarmları</h1>
                <button 
                    className="create-alert-btn"
                    onClick={() => setShowCreateForm(!showCreateForm)}
                >
                    {showCreateForm ? 'İptal' : 'Yeni Alarm Oluştur'}
                </button>
            </div>

            {showCreateForm && (
                <div className="create-alert-form">
                    <h3>Yeni Fiyat Alarmı</h3>
                    <form onSubmit={handleCreateAlert}>
                        <div className="form-group">
                            <label>Coin Arama:</label>
                            <input
                                type="text"
                                value={searchTerm}
                                onChange={(e) => setSearchTerm(e.target.value)}
                                placeholder="Coin ara... (örn: bitcoin, btc)"
                                className="search-input"
                            />
                        </div>

                        <div className="form-group">
                            <label>Coin Seçin:</label>
                            <select 
                                value={selectedCoin} 
                                onChange={(e) => setSelectedCoin(e.target.value)}
                                required
                                size="6"
                                className="coin-select"
                            >
                                <option value="">Coin seçin...</option>
                                {filteredCoins.map(coin => (
                                    <option key={coin.id} value={coin.id}>
                                        {coin.name} ({coin.symbol?.toUpperCase()}) - {formatPrice(coin.current_price)}
                                    </option>
                                ))}
                            </select>
                            <small className="form-hint">
                                {filteredCoins.length} coin listeleniyor
                            </small>
                        </div>

                        <div className="form-group">
                            <label>Hedef Fiyat:</label>
                            <input
                                type="number"
                                step="0.000001"
                                value={targetPrice}
                                onChange={(e) => setTargetPrice(e.target.value)}
                                placeholder="Hedef fiyat girin..."
                                required
                            />
                        </div>

                        <div className="form-group">
                            <label>Alarm TĞ¼rĞ¼:</label>
                            <select 
                                value={alertType} 
                                onChange={(e) => setAlertType(e.target.value)}
                            >
                                <option value="ABOVE">Yukarı (Fiyat hedefin Ğ¼zerine çıktıÄŸında)</option>
                                <option value="BELOW">AşaÄŸı (Fiyat hedefin altına dĞ¼ştĞ¼ÄŸĞ¼nde)</option>
                            </select>
                        </div>

                        <div className="form-group">
                            <label>Notlar (Opsiyonel):</label>
                            <textarea
                                value={notes}
                                onChange={(e) => setNotes(e.target.value)}
                                placeholder="Alarm hakkında notlarınız..."
                                rows="3"
                            />
                        </div>

                        <div className="form-actions">
                            <button type="submit" className="create-btn">Alarm Oluştur</button>
                            <button 
                                type="button" 
                                className="cancel-btn"
                                onClick={() => setShowCreateForm(false)}
                            >
                                İptal
                            </button>
                        </div>
                    </form>
                </div>
            )}

            {/* Aktif Alarmlar */}
            <div className="alerts-list">
                <h3>Aktif Alarmlarım</h3>
                {loading ? (
                    <div className="loading">Alarmlar yĞ¼kleniyor...</div>
                ) : alerts.filter(a => a.isActive && !a.isTriggered).length === 0 ? (
                    <div className="no-alerts">
                        <p>Aktif alarmınız yok.</p>
                    </div>
                ) : (
                    <div className="alerts-grid">
                        {alerts.filter(a => a.isActive && !a.isTriggered).map(alert => (
                            <div key={alert.id} className={`alert-card`}>
                                <div className="alert-header">
                                    <h4>{alert.coinName} ({alert.coinSymbol})</h4>
                                    <div className="alert-actions">
                                        <button
                                            className={`toggle-btn active`}
                                            onClick={() => handleToggleAlert(alert.id, alert.isActive)}
                                            title="Alarmı Pasifleştir"
                                        >
                                            Pasifleştir
                                        </button>
                                        <button
                                            className="delete-btn"
                                            onClick={() => handleDeleteAlert(alert.id)}
                                            title="Alarmı Sil"
                                        >
                                            ğŸ—‘ï¸
                                        </button>
                                    </div>
                                </div>
                                <div className="alert-details">
                                    <div className="price-info">
                                        <span className="current-price">
                                            GĞ¼ncel: {formatPrice(getCurrentPrice(alert.coinId))}
                                        </span>
                                        <span className={`target-price ${alert.alertType.toLowerCase()}`}>
                                            Hedef: {formatPrice(alert.targetPrice)} 
                                            <span className="alert-type">
                                                ({alert.alertType === 'ABOVE' ? 'â†—ï¸' : 'â†˜ï¸'})
                                            </span>
                                        </span>
                                    </div>
                                    {alert.notes && (
                                        <div className="alert-notes">
                                            <strong>Not:</strong> {alert.notes}
                                        </div>
                                    )}
                                    <div className="alert-status">
                                        <span className="status active">ğŸŸ¢ Aktif</span>
                                    </div>
                                    <div className="created-date">
                                        Oluşturulma: {formatDate(alert.createdAt)}
                                    </div>
                                </div>
                            </div>
                        ))}
                    </div>
                )}
            </div>

            {/* Gerçekleşen Alarmlar */}
            <div className="alerts-list">
                <h3>Gerçekleşen Alarmlar</h3>
                {loading ? (
                    <div className="loading">Alarmlar yĞ¼kleniyor...</div>
                ) : alerts.filter(a => a.isTriggered).length === 0 ? (
                    <div className="no-alerts">
                        <p>Gerçekleşen alarmınız yok.</p>
                    </div>
                ) : (
                    <div className="alerts-grid">
                        {alerts.filter(a => a.isTriggered).map(alert => (
                            <div key={alert.id} className={`alert-card triggered`}>
                                <div className="alert-header">
                                    <h4>{alert.coinName} ({alert.coinSymbol})</h4>
                                    <div className="alert-actions">
                                        <button
                                            className="delete-btn"
                                            onClick={() => handleDeleteAlert(alert.id)}
                                            title="Alarmı Sil"
                                        >
                                            ğŸ—‘ï¸
                                        </button>
                                    </div>
                                </div>
                                <div className="alert-details">
                                    <div className="price-info">
                                        <span className="current-price">
                                            GĞ¼ncel: {formatPrice(getCurrentPrice(alert.coinId))}
                                        </span>
                                        <span className={`target-price ${alert.alertType.toLowerCase()}`}>
                                            Hedef: {formatPrice(alert.targetPrice)} 
                                            <span className="alert-type">
                                                ({alert.alertType === 'ABOVE' ? 'â†—ï¸' : 'â†˜ï¸'})
                                            </span>
                                        </span>
                                    </div>
                                    {alert.notes && (
                                        <div className="alert-notes">
                                            <strong>Not:</strong> {alert.notes}
                                        </div>
                                    )}
                                    <div className="alert-status">
                                        <span className="status triggered">
                                            âœ… Tetiklendi ({formatDate(alert.triggeredAt)})
                                        </span>
                                    </div>
                                    <div className="created-date">
                                        Oluşturulma: {formatDate(alert.createdAt)}
                                    </div>
                                </div>
                            </div>
                        ))}
                    </div>
                )}
            </div>
        </div>
    );
};

export default PriceAlert;


