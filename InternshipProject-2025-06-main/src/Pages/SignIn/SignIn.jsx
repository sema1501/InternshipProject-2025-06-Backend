import React, { useState } from "react";
import Swal from "sweetalert2";
import { Link, useNavigate } from "react-router-dom";
import "./SignIn.css";

const SignIn = () => {
  // email yerine "identifier" (e-posta veya kullanıcı adı)
  const [formData, setFormData] = useState({ identifier: "", password: "" });
  const [showPassword, setShowPassword] = useState(false);
  const [rememberMe, setRememberMe] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const navigate = useNavigate();

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
    setError("");
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError("");

    try {
      // Doğrudan backend'e doğru alan adıyla gidiyoruz
      const resp = await fetch("/api/Auth/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          emailOrUsername: formData.identifier,
          password: formData.password,
        }),
      });

      const data = await resp.json();

      if (!resp.ok) {
        throw new Error(
          data?.message ||
            "Giriş başarısız. Lütfen bilgilerinizi kontrol edin."
        );
      }

      // Token + kullanıcı bilgilerini kaydet
      localStorage.setItem("user", JSON.stringify(data.user));
      localStorage.setItem("authToken", data.token);

      // Diğer sekmelere/komponentlere haber ver
      window.dispatchEvent(new Event("authChange"));

      Swal.fire({
        title: "Giriş Başarılı!",
        text: "Hoş geldiniz.",
        icon: "success",
        showConfirmButton: false,
        timer: 1800,
        background: "#f6faff",
        customClass: { popup: "swal2-soft-popup" },
      });

      // Rolüne göre yönlendir
      if (data.user?.roles?.includes("Admin")) {
        navigate("/admin");
      } else {
        navigate("/profile");
      }
    } catch (err) {
      console.error("Login error:", err);
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-container">
      <div className="auth-card">
        <div className="auth-header">
          <h2>Giriş Yap</h2>
          <p>Hesabınıza giriş yapın</p>
        </div>

        <form onSubmit={handleSubmit} className="auth-form">
          {error && (
            <div
              className="error-message"
              style={{
                color: "#ff4444",
                background: "#ffebee",
                padding: "10px",
                borderRadius: "5px",
                marginBottom: "15px",
                border: "1px solid #ffcdd2",
              }}
            >
              {error}
            </div>
          )}

          <div className="form-group">
            <input
              type="text"
              name="identifier"
              placeholder="E-posta veya kullanıcı adı"
              value={formData.identifier}
              onChange={handleChange}
              required
              disabled={loading}
            />
          </div>

          <div className="form-group password-group">
            <input
              type={showPassword ? "text" : "password"}
              name="password"
              placeholder="🔒 Şifre"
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
              aria-label="Parolayı göster/gizle"
              title={showPassword ? "Gizle" : "Göster"}
            >
              {showPassword ? "👁️" : "👁️‍🗨️"}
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
              Şifremi Unuttum
            </Link>
          </div>

          <button type="submit" className="auth-button" disabled={loading}>
            {loading ? "Giriş Yapılıyor..." : "Giriş Yap"}
          </button>
        </form>

        <div className="auth-footer">
          <p>
            Hesabınız yok mu? <Link to="/signup">Kayıt Ol</Link>
          </p>
        </div>
      </div>
    </div>
  );
};

export default SignIn;
