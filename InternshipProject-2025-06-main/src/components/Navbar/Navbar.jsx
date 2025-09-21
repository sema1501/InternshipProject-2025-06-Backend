import React, { useContext, useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';

import './Navbar.css';
import logo from '../../assets/roobit.svg';
import { CoinContext } from '../../context/CoinContext';
import { useTheme } from '../../context/ThemeContext';
import NotificationButton from '../NotificationButton';
import CurrencyDropdown from './CurrencyDropdown';

// JWT base64url güvenli decode (Türkçe karakter uyumlu)
function b64DecodeUnicode(str) {
  // base64url -> base64
  const base64 = str.replace(/-/g, '+').replace(/_/g, '/');
  const padded = base64 + '='.repeat((4 - (base64.length % 4)) % 4);
  // atob + URI decode (UTF-8)
  return decodeURIComponent(
    Array.prototype.map.call(atob(padded), c =>
      '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2)
    ).join('')
  );
}

const Navbar = () => {
  const { setCurrency, currency } = useContext(CoinContext); // currency kullanılmıyorsa istersen kaldırabilirsin
  const navigate = useNavigate();
  const { isDark, toggleTheme } = useTheme();

  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [userProfile, setUserProfile] = useState(null);
  const [showProfileMenu, setShowProfileMenu] = useState(false);

  useEffect(() => {
    const checkAuthStatus = () => {
      const token = localStorage.getItem('authToken');
      if (!token) {
        setIsLoggedIn(false);
        setUserProfile(null);
        return;
      }

      setIsLoggedIn(true);
      try {
        const payload = JSON.parse(b64DecodeUnicode(token.split('.')[1]));
        setUserProfile({
          name:
            payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ||
            payload.name ||
            'Kullanıcı',
          username: payload.username || 'user',
          email:
            payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'] ||
            payload.email ||
            '',
          roles: payload.role
            ? Array.isArray(payload.role)
              ? payload.role
              : [payload.role]
            : [],
        });
      } catch (err) {
        console.error('Token decode error:', err);
        setUserProfile({ name: 'Kullanıcı', username: 'user', email: '', roles: [] });
      }
    };

    // ilk yüklemede kontrol
    checkAuthStatus();

    // diğer sekmelerden auth değişirse
    const handleStorageChange = (e) => {
      if (e.key === 'authToken') checkAuthStatus();
    };
    // aynı sekmede (manuel dispatch ettiğimiz) değişiklikler için
    const handleAuthChange = () => checkAuthStatus();

    window.addEventListener('storage', handleStorageChange);
    window.addEventListener('authChange', handleAuthChange);
    return () => {
      window.removeEventListener('storage', handleStorageChange);
      window.removeEventListener('authChange', handleAuthChange);
    };
  }, []);

  const handleLogout = () => {
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
    setIsLoggedIn(false);
    setUserProfile(null);
    setShowProfileMenu(false);
    window.dispatchEvent(new Event('authChange'));
    navigate('/');
  };

  const toggleProfileMenu = () => setShowProfileMenu((s) => !s);

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (!event.target.closest('.profile-dropdown')) setShowProfileMenu(false);
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  return (
    <div className="navbar">
      <Link to={''}>
        <img src={logo} alt="roobit" className="logo" />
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
            {isDark ? '☀️' : '🌙'}
          </span>
        </button>

        {isLoggedIn && <NotificationButton />}

        {isLoggedIn ? (
          <div className="profile-dropdown">
            <button
              className="profile-button"
              onClick={toggleProfileMenu}
              title="Profil Menüsü"
            >
              <div className="profile-avatar">
                {(userProfile?.name?.charAt(0) || 'U').toUpperCase()}
              </div>
              <span className="profile-name">{userProfile?.name || 'Kullanıcı'}</span>
              <span className="dropdown-arrow">▼</span>
            </button>

            {showProfileMenu && (
              <div className="profile-menu">
                <div className="profile-info">
                  <div className="profile-header">
                    <div className="profile-avatar-large">
                      {(userProfile?.name?.charAt(0) || 'U').toUpperCase()}
                    </div>
                    <div className="profile-details">
                      <h4>{userProfile?.name}</h4>
                      <p>@{userProfile?.username}</p>
                      <p className="profile-email">{userProfile?.email}</p>
                    </div>
                  </div>

                  <div className="profile-roles">
                    <span className="roles-label">Roller:</span>
                    {userProfile?.roles?.map((role, i) => (
                      <span key={i} className="role-badge-small">{role}</span>
                    ))}
                  </div>
                </div>

                <div className="profile-menu-actions">
                  <button
                    onClick={() => {
                      navigate('/profile');
                      setShowProfileMenu(false);
                    }}
                    className="menu-item"
                  >
                    👤 Profili Görüntüle
                  </button>
                  <button
                    onClick={() => {
                      navigate('/profile');
                      setShowProfileMenu(false);
                    }}
                    className="menu-item"
                  >
                    ⚙️ Profil Ayarları
                  </button>
                  <hr className="menu-divider" />
                  <button onClick={handleLogout} className="menu-item logout-item">
                    🚪 Çıkış Yap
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
  );
};

export default Navbar;
