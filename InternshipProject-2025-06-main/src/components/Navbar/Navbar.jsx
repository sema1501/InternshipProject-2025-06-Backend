/* eslint-disable import/first */


import React, { useContext, useState, useEffect } from 'react'
// TĞ¼rkçe karakterler için gĞ¼venli base64 decode
function b64DecodeUnicode(str) {
  // atob ile base64 decode, sonra decodeURIComponent ile UTF-8 karakterleri dĞ¼zelt
  return decodeURIComponent(Array.prototype.map.call(atob(str), function(c) {
    return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
  }).join(''));
}
import './Navbar.css'
import logo from '../../assets/roobit.svg'
import { CoinContext } from '../../context/CoinContext'
import { Link, useNavigate } from 'react-router-dom'
import { useTheme } from '../../context/ThemeContext'
import NotificationButton from '../NotificationButton'
import CurrencyDropdown from './CurrencyDropdown'

const Navbar = () => {
  const {setCurrency, currency} = useContext(CoinContext)
  const navigate = useNavigate()
  const { isDark, toggleTheme } = useTheme()
  const [isLoggedIn, setIsLoggedIn] = useState(false)
  const [userProfile, setUserProfile] = useState(null)
  const [showProfileMenu, setShowProfileMenu] = useState(false)
  
  useEffect(() => {
    // Token kontrolĞ¼ ve kullanıcı bilgilerini al
    const checkAuthStatus = () => {
      const token = localStorage.getItem('authToken')
      if (token) {
        setIsLoggedIn(true)
        // Token'dan kullanıcı bilgilerini al
        try {
          const payload = JSON.parse(b64DecodeUnicode(token.split('.')[1]))
          setUserProfile({
            name: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || payload.name || 'Kullanıcı',
            username: payload.username || 'user',
            email: payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] || payload.email || '',
            roles: payload.role ? (Array.isArray(payload.role) ? payload.role : [payload.role]) : []
          })
        } catch (error) {
          console.error('Token decode error:', error)
          setUserProfile({ name: 'Kullanıcı', username: 'user', email: '', roles: [] })
        }
      } else {
        setIsLoggedIn(false)
        setUserProfile(null)
      }
    }

    // İlk yĞ¼klemede kontrol et
    checkAuthStatus()

    // Storage deÄŸişikliklerini dinle (diÄŸer tab'lardan deÄŸişiklik gelirse)
    const handleStorageChange = (e) => {
      if (e.key === 'authToken') {
        checkAuthStatus()
      }
    }

    // Custom event listener ekle (aynı tab'da deÄŸişiklik olursa)
    const handleAuthChange = () => {
      checkAuthStatus()
    }

    window.addEventListener('storage', handleStorageChange)
    window.addEventListener('authChange', handleAuthChange)
  // TĞ¼rkçe karakterler için JWT payload decode
  function b64DecodeUnicode(str) {
    return decodeURIComponent(Array.prototype.map.call(atob(str), c =>
      '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2)
    ).join(''));
  }

    return () => {
      window.removeEventListener('storage', handleStorageChange)
      window.removeEventListener('authChange', handleAuthChange)
    }
  }, [])
  
  const currencyHandler = (event) => {
    switch (event.target.value) {
      case "usd":
        setCurrency({name: "usd", symbol: "$"});
        break;
      case "eur":
        setCurrency({name: "eur", symbol: "â‚¬"});
        break;
      case "try":
        setCurrency({name: "try", symbol: "â‚º"});
        break;
      default:
        setCurrency({name: "try", symbol: "â‚º"});
        break;
    }
  }

  const handleLogout = () => {
    localStorage.removeItem('authToken')
    localStorage.removeItem('user')
    setIsLoggedIn(false)
    setUserProfile(null)
    setShowProfileMenu(false)
    
    // Auth deÄŸişikliÄŸi event'i dispatch et
    window.dispatchEvent(new Event('authChange'));
    
    navigate('/')
  }

  const toggleProfileMenu = () => {
    setShowProfileMenu(!showProfileMenu)
  }

  // MenĞ¼ dışında tıklanırsa kapat
  useEffect(() => {
    const handleClickOutside = (event) => {
      if (!event.target.closest('.profile-dropdown')) {
        setShowProfileMenu(false)
      }
    }
    
    document.addEventListener('mousedown', handleClickOutside)
    return () => document.removeEventListener('mousedown', handleClickOutside)
  }, [])

  return (
    <div className='navbar'>
      <Link to={''}>
      <img src={logo} alt="" className='logo' />
      </Link>
      
      <ul>
        <Link to={'/'}><li>Home</li></Link>
        <Link to={'/orderbook'}><li>Order Book</li></Link>
        {isLoggedIn && (
          <>
            <Link to={'/profile'}><li>Profil</li></Link>
            <Link to={'/price-alerts'}><li>Fiyat Alarmları</li></Link>
            <Link to={'/feedback'}><li>Feedback</li></Link>
            {userProfile?.roles?.includes('Admin') && (
              <Link to={'/admin'}><li>Admin Dashboard</li></Link>
            )}
          </>
        )}
      </ul>
      
      <div className="nav-right">
        <CurrencyDropdown />
        <button 
          className="theme-toggle" 
          onClick={toggleTheme}
          title={isDark ? 'Light Mode' : 'Dark Mode'}
        >
          <span className="theme-toggle-icon">
            {isDark ? 'â˜€ï¸' : 'ğŸŒ™'}
          </span>
        </button>
        
        {isLoggedIn && <NotificationButton />}
        
        {isLoggedIn ? (
          <div className="profile-dropdown">
            <button 
              className="profile-button" 
              onClick={toggleProfileMenu}
              title="Profil MenĞ¼sĞ¼"
            >
              <div className="profile-avatar">
                {userProfile?.name?.charAt(0).toUpperCase() || 'U'}
              </div>
              <span className="profile-name">{userProfile?.name || 'Kullanıcı'}</span>
              <span className="dropdown-arrow">â–¼</span>
            </button>
            
            {showProfileMenu && (
              <div className="profile-menu">
                <div className="profile-info">
                  <div className="profile-header">
                    <div className="profile-avatar-large">
                      {userProfile?.name?.charAt(0).toUpperCase() || 'U'}
                    </div>
                    <div className="profile-details">
                      <h4>{userProfile?.name}</h4>
                      <p>@{userProfile?.username}</p>
                      <p className="profile-email">{userProfile?.email}</p>
                    </div>
                  </div>
                  
                  <div className="profile-roles">
                    <span className="roles-label">Roller:</span>
                    {userProfile?.roles?.map((role, index) => (
                      <span key={index} className="role-badge-small">
                        {role}
                      </span>
                    ))}
                  </div>
                </div>
                
                <div className="profile-menu-actions">
                  <button 
                    onClick={() => {
                      navigate('/profile')
                      setShowProfileMenu(false)
                    }} 
                    className="menu-item"
                  >
                    ğŸ‘¤ Profili GörĞ¼ntĞ¼le
                  </button>
                  <button 
                    onClick={() => {
                      navigate('/profile')
                      setShowProfileMenu(false)
                    }} 
                    className="menu-item"
                  >
                    âš™ï¸ Profil Ayarları
                  </button>
                  <hr className="menu-divider" />
                  <button 
                    onClick={handleLogout} 
                    className="menu-item logout-item"
                  >
                    ğŸšª Çıkış Yap
                  </button>
                </div>
              </div>
            )}
          </div>
        ) : (
          <>
            <button onClick={() => navigate('/signup')}>Kayıt Ol</button>
            <button onClick={() => navigate('/signin')}>Giriş Yap</button>
          </>
        )}
      </div>
    </div>
  )
}

export default Navbar




