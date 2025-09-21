import React, { useState, useEffect, useRef } from 'react'
import './NotificationButton.css'
import apiService from '../../services/apiService'

const NotificationButton = () => {
  const [showNotifications, setShowNotifications] = useState(false)
  const [alerts, setAlerts] = useState([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const dropdownRef = useRef(null)

  // Bildirim dropdown'unu aç/kapat
  const toggleNotifications = () => {
    setShowNotifications(!showNotifications)
    if (!showNotifications) {
      fetchAlerts()
    }
  }

  // Price alert'leri getir
  const fetchAlerts = async () => {
    const token = localStorage.getItem('authToken')
    if (!token) {
      setError('Oturum açmanız gerekiyor')
      return
    }

    setLoading(true)
    setError('')
    
    try {
      const response = await apiService.getUserPriceAlerts(token)
      setAlerts(response || [])
    } catch (err) {
      console.error('Error fetching alerts:', err)
      setError('Alarmlar yĞ¼klenirken hata oluştu')
    } finally {
      setLoading(false)
    }
  }

  // Tek bir alarmı sil
  const deleteAlert = async (alertId) => {
    const token = localStorage.getItem('authToken')
    if (!token) return

    try {
      await apiService.deletePriceAlert(alertId, token)
      setAlerts(prevAlerts => prevAlerts.filter(alert => alert.id !== alertId))
    } catch (err) {
      console.error('Error deleting alert:', err)
      setError('Alarm silinirken hata oluştu')
    }
  }

  // TĞ¼m alarmları sil
  const deleteAllAlerts = async () => {
    const token = localStorage.getItem('authToken')
    if (!token) return

    if (!window.confirm('TĞ¼m alarmları silmek istediÄŸinizden emin misiniz?')) {
      return
    }

    try {
      await apiService.deleteAllPriceAlerts(token)
      setAlerts([])
    } catch (err) {
      console.error('Error deleting all alerts:', err)
      setError('Alarmlar silinirken hata oluştu')
    }
  }

  // Alarm durumunu deÄŸiştir (aktif/pasif)
  const toggleAlertStatus = async (alertId, currentStatus) => {
    const token = localStorage.getItem('authToken')
    if (!token) return

    try {
      await apiService.updateAlertStatus(alertId, !currentStatus, token)
      setAlerts(prevAlerts => 
        prevAlerts.map(alert => 
          alert.id === alertId 
            ? { ...alert, isActive: !currentStatus }
            : alert
        )
      )
    } catch (err) {
      console.error('Error updating alert status:', err)
      setError('Alarm durumu gĞ¼ncellenirken hata oluştu')
    }
  }

  // Dropdown dışında tıklanırsa kapat
  useEffect(() => {
    const handleClickOutside = (event) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target)) {
        setShowNotifications(false)
      }
    }

    document.addEventListener('mousedown', handleClickOutside)
    return () => document.removeEventListener('mousedown', handleClickOutside)
  }, [])

  // Alarm tipine göre ikon
  const getAlertTypeIcon = (alertType) => {
    switch (alertType) {
      case 'Above':
        return 'ğŸ“ˆ'
      case 'Below':
        return 'ğŸ“‰'
      default:
        return 'ğŸ””'
    }
  }

  // Fiyat formatla
  const formatPrice = (price, currency = 'USD') => {
    const symbols = {
      'USD': '$',
      'EUR': 'â‚¬',
      'TRY': 'â‚º'
    }
    return `${symbols[currency] || '$'}${price.toLocaleString()}`
  }

  // Tarih formatla
  const formatDate = (dateString) => {
    const date = new Date(dateString)
    return date.toLocaleDateString('tr-TR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    })
  }

  return (
    <div className="notification-container" ref={dropdownRef}>
      <button 
        className="notification-button" 
        onClick={toggleNotifications}
        title="Bildirimler"
      >
        <span className="notification-icon">ğŸ””</span>
        {alerts.length > 0 && (
          <span className="notification-badge">{alerts.length}</span>
        )}
      </button>

      {showNotifications && (
        <div className="notification-dropdown">
          <div className="notification-header">
            <h3>Fiyat Alarmları</h3>
            <span className="notification-count">
              {alerts.length} alarm
            </span>
          </div>

          <div className="notification-content">
            {loading ? (
              <div className="notification-loading">
                <div className="loading-spinner"></div>
                <span>Alarmlar yĞ¼kleniyor...</span>
              </div>
            ) : error ? (
              <div className="notification-error">
                <span>âŒ {error}</span>
              </div>
            ) : alerts.length === 0 ? (
              <div className="notification-empty">
                <span>ğŸ”• HenĞ¼z alarm oluşturmamışsınız</span>
                <p>Coin detay sayfasından fiyat alarmı oluşturabilirsiniz.</p>
              </div>
            ) : (
              <>
                <div className="notification-list">
                  {alerts.map((alert) => (
                    <div 
                      key={alert.id} 
                      className={`notification-item ${!alert.isActive ? 'inactive' : ''}`}
                    >
                      <div className="notification-item-header">
                        <div className="notification-coin">
                          <span className="alert-type-icon">
                            {getAlertTypeIcon(alert.alertType)}
                          </span>
                          <div className="coin-info">
                            <span className="coin-name">{alert.coinName || 'Bilinmeyen Coin'}</span>
                            <span className="coin-symbol">{alert.coinSymbol?.toUpperCase() || 'N/A'}</span>
                          </div>
                        </div>
                        <div className="notification-actions">
                          <button
                            className="toggle-status-btn"
                            onClick={() => toggleAlertStatus(alert.id, alert.isActive)}
                            title={alert.isActive ? 'Pasif yap' : 'Aktif yap'}
                          >
                            {alert.isActive ? 'ğŸ”•' : 'ğŸ””'}
                          </button>
                          <button
                            className="delete-btn"
                            onClick={() => deleteAlert(alert.id)}
                            title="Alarmı sil"
                          >
                            ğŸ—‘ï¸
                          </button>
                        </div>
                      </div>
                      
                      <div className="notification-details">
                        <div className="alert-condition">
                          <span className="condition-text">
                            {alert.alertType === 'Above' ? 'ĞœstĞ¼ne çıkınca' : 'Altına dĞ¼şĞ¼nce'}: 
                          </span>
                          <span className="target-price">
                            {formatPrice(alert.targetPrice)}
                          </span>
                        </div>
                        <div className="alert-meta">
                          <span className="alert-date">
                            {formatDate(alert.createdAt)}
                          </span>
                          <span className={`alert-status ${alert.isActive ? 'active' : 'inactive'}`}>
                            {alert.isActive ? 'Aktif' : 'Pasif'}
                          </span>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>

                <div className="notification-footer">
                  <button 
                    className="delete-all-btn"
                    onClick={deleteAllAlerts}
                    disabled={alerts.length === 0}
                  >
                    ğŸ—‘ï¸ TĞ¼mĞ¼nĞ¼ Sil
                  </button>
                </div>
              </>
            )}
          </div>
        </div>
      )}
    </div>
  )
}

export default NotificationButton


