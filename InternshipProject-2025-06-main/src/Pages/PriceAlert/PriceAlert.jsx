import React, { useState, useEffect } from 'react';
import './PriceAlert.css';
import apiService from '../../services/apiService';

const PriceAlert = () => {
    const [coins, setCoins] = useState([]);
    const [alerts, setAlerts] = useState([]);
    const [loading, setLoading] = useState(true);
    const [showCreateForm, setShowCreateForm] = useState(false);
    const [selectedCoin, setSelectedCoin] = useState('');
    const [targetPrice, setTargetPrice] = useState('');
    const [alertType, setAlertType] = useState('ABOVE');
    const [notes, setNotes] = useState('');
    const [currentPage, setCurrentPage] = useState(1);
    const [totalPages, setTotalPages] = useState(1);

    const token = localStorage.getItem('authToken');

    useEffect(() => {
        if (token) {
            fetchCoins();
            fetchAlerts();
        }
    }, [token, currentPage]);

    const fetchCoins = async () => {
        try {
            const response = await apiService.getBackendCoins(currentPage, 20, '');
            setCoins(response.data || []);
            setTotalPages(response.totalPages || 1);
        } catch (error) {
            console.error('Error fetching coins:', error);
        }
    };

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
        
        if (!selectedCoin || !targetPrice) {
            alert('Lütfen coin ve hedef fiyat seçin!');
            return;
        }

        try {
            const alertData = {
                coinId: parseInt(selectedCoin),
                targetPrice: parseFloat(targetPrice),
                alertType,
                notes
            };

            await apiService.createPriceAlert(alertData, token);
            
            // Reset form
            setSelectedCoin('');
            setTargetPrice('');
            setNotes('');
            setShowCreateForm(false);
            
            // Refresh alerts
            fetchAlerts();
            
            alert('Fiyat alarmı başarıyla oluşturuldu!');
        } catch (error) {
            console.error('Error creating alert:', error);
            alert('Alarm oluşturulurken hata oluştu!');
        }
    };

    const handleDeleteAlert = async (alertId) => {
        if (window.confirm('Bu alarmı silmek istediğinizden emin misiniz?')) {
            try {
                await apiService.deletePriceAlert(alertId, token);
                fetchAlerts();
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
            fetchAlerts();
        } catch (error) {
            console.error('Error updating alert status:', error);
            alert('Alarm durumu güncellenirken hata oluştu!');
        }
    };

    const formatPrice = (price) => {
        return new Intl.NumberFormat('tr-TR', {
            style: 'currency',
            currency: 'USD',
            minimumFractionDigits: 2,
            maximumFractionDigits: 6
        }).format(price);
    };

    const formatDate = (dateString) => {
        return new Date(dateString).toLocaleString('tr-TR');
    };

    if (!token) {
        return (
            <div className="price-alert-container">
                <div className="auth-required">
                    <h2>Giriş Gerekli</h2>
                    <p>Fiyat alarmı oluşturmak için giriş yapmalısınız.</p>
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
                            <label>Coin Seçin:</label>
                            <select 
                                value={selectedCoin} 
                                onChange={(e) => setSelectedCoin(e.target.value)}
                                required
                            >
                                <option value="">Coin seçin...</option>
                                {coins.map(coin => (
                                    <option key={coin.id} value={coin.id}>
                                        {coin.name} ({coin.symbol}) - {formatPrice(coin.currentPrice)}
                                    </option>
                                ))}
                            </select>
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
                            <label>Alarm Türü:</label>
                            <select 
                                value={alertType} 
                                onChange={(e) => setAlertType(e.target.value)}
                            >
                                <option value="ABOVE">Yukarı (Fiyat hedefin üzerine çıktığında)</option>
                                <option value="BELOW">Aşağı (Fiyat hedefin altına düştüğünde)</option>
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

                    {/* Pagination for coins */}
                    {totalPages > 1 && (
                        <div className="pagination">
                            <button 
                                onClick={() => setCurrentPage(prev => Math.max(1, prev - 1))}
                                disabled={currentPage === 1}
                            >
                                Önceki
                            </button>
                            <span>Sayfa {currentPage} / {totalPages}</span>
                            <button 
                                onClick={() => setCurrentPage(prev => Math.min(totalPages, prev + 1))}
                                disabled={currentPage === totalPages}
                            >
                                Sonraki
                            </button>
                        </div>
                    )}
                </div>
            )}

            <div className="alerts-list">
                <h3>Aktif Alarmlarım</h3>
                {loading ? (
                    <div className="loading">Alarmlar yükleniyor...</div>
                ) : alerts.length === 0 ? (
                    <div className="no-alerts">
                        <p>Henüz alarm oluşturmamışsınız.</p>
                    </div>
                ) : (
                    <div className="alerts-grid">
                        {alerts.map(alert => (
                            <div key={alert.id} className={`alert-card ${alert.isTriggered ? 'triggered' : ''} ${!alert.isActive ? 'inactive' : ''}`}>
                                <div className="alert-header">
                                    <h4>{alert.coinName} ({alert.coinSymbol})</h4>
                                    <div className="alert-actions">
                                        <button
                                            className={`toggle-btn ${alert.isActive ? 'active' : 'inactive'}`}
                                            onClick={() => handleToggleAlert(alert.id, alert.isActive)}
                                            title={alert.isActive ? 'Alarmı Durdur' : 'Alarmı Aktifleştir'}
                                        >
                                            {alert.isActive ? '🔔' : '🔕'}
                                        </button>
                                        <button
                                            className="delete-btn"
                                            onClick={() => handleDeleteAlert(alert.id)}
                                            title="Alarmı Sil"
                                        >
                                            🗑️
                                        </button>
                                    </div>
                                </div>
                                
                                <div className="alert-details">
                                    <div className="price-info">
                                        <span className="current-price">
                                            Güncel: {formatPrice(alert.currentPrice)}
                                        </span>
                                        <span className={`target-price ${alert.alertType.toLowerCase()}`}>
                                            Hedef: {formatPrice(alert.targetPrice)} 
                                            <span className="alert-type">
                                                ({alert.alertType === 'ABOVE' ? '↗️' : '↘️'})
                                            </span>
                                        </span>
                                    </div>
                                    
                                    {alert.notes && (
                                        <div className="alert-notes">
                                            <strong>Not:</strong> {alert.notes}
                                        </div>
                                    )}
                                    
                                    <div className="alert-status">
                                        {alert.isTriggered ? (
                                            <span className="status triggered">
                                                ✅ Tetiklendi ({formatDate(alert.triggeredAt)})
                                            </span>
                                        ) : alert.isActive ? (
                                            <span className="status active">🟢 Aktif</span>
                                        ) : (
                                            <span className="status inactive">⏸️ Durduruldu</span>
                                        )}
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
