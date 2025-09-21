import React, { useState } from "react";
import Swal from 'sweetalert2';
import { Link, useNavigate } from "react-router-dom";
import apiService from "../../services/apiService";
import "./SignIn.css";

const SignIn = () => {
  const [formData, setFormData] = useState({ email: "", password: "" });
  const [showPassword, setShowPassword] = useState(false);
  const [rememberMe, setRememberMe] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const navigate = useNavigate();

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
    setError(""); // Clear error when user types
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError("");

    try {
      const response = await apiService.login(formData.email, formData.password);
      
      // Save user data to localStorage
      localStorage.setItem('user', JSON.stringify(response.user));
      localStorage.setItem('authToken', response.token);
      window.dispatchEvent(new Event('authChange'));
      Swal.fire({
        title: 'Giriş Başarılı!',
        text: 'Hoş geldiniz.',
        icon: 'success',
        showConfirmButton: false,
        timer: 1800,
        background: '#f6faff',
        customClass: {
          popup: 'swal2-soft-popup'
        }
      });
      // EÄŸer kullanıcı admin ise admin dashboarda yönlendir
      if (response.user?.roles?.includes('Admin')) {
        navigate('/admin');
      } else {
        navigate('/profile');
      }
    } catch (error) {
      console.error("Login error:", error);
      setError(error.response?.data?.message || "Giriş başarısız. LĞ¼tfen bilgilerinizi kontrol edin.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-container">
      <div className="auth-card">
        <div className="auth-header">
          <h2>Giriş Yap</h2>
          <p>Hesabınıza Giriş yapın</p>
        </div>
        
        <form onSubmit={handleSubmit} className="auth-form">
          {error && (
            <div className="error-message" style={{
              color: '#ff4444',
              background: '#ffebee',
              padding: '10px',
              borderRadius: '5px',
              marginBottom: '15px',
              border: '1px solid #ffcdd2'
            }}>
              {error}
            </div>
          )}
          
          <div className="form-group">
            <input
              type="email"
              name="email"
              placeholder="ï¿½ E-posta"
              value={formData.email}
              onChange={handleChange}
              required
              disabled={loading}
            />
          </div>
          
          <div className="form-group password-group">
            <input
              type={showPassword ? "text" : "password"}
              name="password"
              placeholder="ğŸ”’ Åifre"
              value={formData.password}
              onChange={handleChange}
              required
              disabled={loading}
            />
            <button
              type="button"
              className="password-toggle"
              onClick={() => setShowPassword(!showPassword)}
              disabled={loading}
            >
              {showPassword ? "ğŸ‘ï¸" : "ğŸ‘ï¸â€ğŸ—¨ï¸"}
            </button>
          </div>

          <div className="form-options">
            <label className="remember-me">
              <input
                type="checkbox"
                checked={rememberMe}
                onChange={(e) => setRememberMe(e.target.checked)}
                disabled={loading}
              />
              Beni Hatırla
            </label>
            <Link to="/forgot-password" className="forgot-password">
              Åifremi Unuttum
            </Link>
          </div>

          <button type="submit" className="auth-button" disabled={loading}>
            {loading ? "Giriş Yapılıyor..." : "Giriş Yap"}
          </button>
        </form>

        <div className="auth-footer">
          <p>Hesabınız yok mu? <Link to="/signup">Kayıt Ol</Link></p>
        </div>
      </div>
    </div>
  );
};

export default SignIn;

