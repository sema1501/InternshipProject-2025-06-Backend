# 🚀 Crypto Tracker - Full Stack Kripto Para Takip Uygulaması

Modern ve kullanıcı dostu full-stack kripto para takip uygulaması. React frontend ve .NET Core backend ile geliştirilmiştir.

## 📋 Proje Yapısı

```
backendfrontend/
├── InternshipBackend 2/        # .NET Core Backend API
│   └── src/InternshipBackend/
│       ├── Controllers/        # API Controllers
│       ├── Models/            # Data Models
│       ├── Services/          # Business Logic
│       ├── Data/              # Database Context
│       └── Migrations/        # EF Core Migrations
├── InternshipProject-2025-06-main/  # React Frontend
│   ├── src/
│   │   ├── components/        # React Components
│   │   ├── Pages/            # Page Components
│   │   ├── services/         # API Services
│   │   └── context/          # React Context
│   └── public/               # Static Files
└── README.md                 # Bu dosya
```

## 📱 Özellikler

### 🔥 Ana Özellikler
- **Gerçek Zamanlı Veri**: Binance WebSocket ile anlık fiyat güncellemeleri
- **Çoklu Para Birimi**: TRY, USD, EUR desteği
- **Modern UI/UX**: Glassmorphism tasarım ve responsive arayüz
- **Tema Desteği**: Dark/Light mode
- **API Entegrasyonu**: CoinGecko ve Exchange Rate API'leri
- **Kullanıcı Yönetimi**: Kayıt ol/Giriş yap sistemi

### 🎨 Tasarım Özellikleri
- Modern glassmorphism efektleri
- Smooth animasyonlar ve geçişler
- Responsive tasarım (mobil uyumlu)
- Tutarlı ve profesyonel arayüz
- Icon'lu form alanları
- Hover efektleri ve micro-interactions

## 🛠️ Teknoloji Yığını

### Frontend
- **React 18.2.0** - Modern UI kütüphanesi
- **React Router DOM** - Sayfa yönlendirme
- **Axios** - HTTP istekleri
- **CSS3** - Modern styling ve animasyonlar
- **Context API** - State yönetimi

### Backend
- **.NET Core 9.0** - Backend framework
- **Entity Framework Core** - ORM
- **SQL Server** - Veritabanı
- **JWT Authentication** - Güvenlik

### API'ler
- **CoinGecko API** - Kripto para verileri
- **Exchange Rate API** - Döviz kurları
- **Binance WebSocket** - Gerçek zamanlı fiyat güncellemeleri

## 📦 Kurulum

### Gereksinimler
- Node.js 16+
- .NET 9.0 SDK
- SQL Server (veya LocalDB)

### 1. Repository'yi Klonlayın
```bash
git clone <repository-url>
cd crypto-tracker
```

### 2. Frontend Kurulumu
```bash
cd InternshipProject-2025-06-main
npm install
```

### 3. Backend Kurulumu
```bash
cd "InternshipBackend 2/src/InternshipBackend"
dotnet restore
dotnet build
```

### 4. Veritabanı Kurulumu
```bash
# Backend dizininde
dotnet ef database update
```

### 5. Environment Variables Ayarları

#### Frontend (.env)
```env
# API Keys (Opsiyonel - Free tier kullanılabilir)
REACT_APP_COINGECKO_API_KEY=your_coingecko_api_key_here
REACT_APP_EXCHANGE_RATE_API_KEY=your_exchange_rate_api_key_here
REACT_APP_FIXER_API_KEY=your_fixer_api_key_here

# App Configuration
REACT_APP_BACKEND_URL=http://localhost:5000
REACT_APP_DEFAULT_CURRENCY=try
REACT_APP_COINS_PER_PAGE=100
```

#### Backend (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InternshipDb;Trusted_Connection=true;"
  },
  "Jwt": {
    "Key": "your-secret-key-here",
    "Issuer": "your-issuer",
    "Audience": "your-audience"
  }
}
```

## 🚀 Uygulamayı Çalıştırma

### Backend'i Başlatın
```bash
cd "InternshipBackend 2/src/InternshipBackend"
dotnet run
# http://localhost:5000 adresinde çalışacak
```

### Frontend'i Başlatın
```bash
cd InternshipProject-2025-06-main
npm start
# http://localhost:3000 adresinde çalışacak
```

## 🔑 API Keys Alma Rehberi

### CoinGecko API Key
1. [CoinGecko](https://www.coingecko.com/en/api) sitesine gidin
2. Ücretsiz hesap oluşturun
3. API key'inizi alın
4. `.env` dosyasına ekleyin

### Exchange Rate API Key
1. [ExchangeRate-API](https://exchangerate-api.com/) sitesine gidin
2. Ücretsiz plan için kayıt olun (1,500 istek/ay)
3. API key'inizi alın
4. `.env` dosyasına ekleyin

### Fixer.io API Key (Yedek)
1. [Fixer.io](https://fixer.io/) sitesine gidin
2. Ücretsiz plan için kayıt olun
3. API key'inizi alın
4. `.env` dosyasına ekleyin

## 📱 Kullanım

### Ana Sayfa
- Kripto paraların listesini görüntüleyin
- Gerçek zamanlı fiyat güncellemelerini takip edin
- Para birimi değiştirin (TRY/USD/EUR)
- Dark/Light tema arasında geçiş yapın

### Kullanıcı İşlemleri
- **Kayıt Ol**: Yeni hesap oluşturun
- **Giriş Yap**: Mevcut hesabınızla giriş yapın
- Modern ve kullanıcı dostu arayüz

### Para Birimi Değişimi
- Navbar'dan para birimi seçin
- Tüm fiyatlar otomatik olarak güncellenecek
- Gerçek zamanlı döviz kurları kullanılır

## 🎨 Tema Sistemi

Uygulama otomatik tema değişimi destekler:
- **Light Mode**: Açık renkli, günlük kullanım
- **Dark Mode**: Koyu renkli, göz yorgunluğunu azaltır
- Sistem tercihi otomatik algılanır

## 🔧 Geliştirme

### Kod Yapısı
```
InternshipProject-2025-06-main/
├── src/
│   ├── components/         # React bileşenleri
│   │   ├── Navbar/        # Navigasyon
│   │   └── ApiStatus/     # API durum göstergesi
│   ├── context/           # Context API
│   │   ├── CoinContext.jsx
│   │   └── ThemeContext.jsx
│   ├── Pages/             # Sayfa bileşenleri
│   │   ├── Home/
│   │   ├── SignIn/
│   │   └── SignUp/
│   ├── services/          # API servisleri
│   │   └── apiService.js
│   └── assets/            # Statik dosyalar
```

### CSS Metodolojisi
- **Glassmorphism** design pattern
- **CSS Variables** tema desteği için
- **Flexbox/Grid** layout için
- **Media Queries** responsive tasarım için

## 🔍 API Endpoints

### Backend Endpoints
```
POST /api/auth/login     # Kullanıcı girişi
POST /api/auth/register  # Kullanıcı kaydı
GET  /api/hello         # Health check
```

### External APIs
```
GET https://api.coingecko.com/api/v3/coins/markets    # Kripto veriler
GET https://api.exchangerate-api.com/v4/latest/USD   # Döviz kurları
WSS wss://stream.binance.com:9443/ws/!ticker@arr     # Gerçek zamanlı veriler
```

## 🚨 Sorun Giderme

### Yaygın Sorunlar

#### 1. API Rate Limit Hatası
```
Çözüm: API key kullanın veya istekleri azaltın
```

#### 2. CORS Hatası
```
Çözüm: Backend CORS ayarlarını kontrol edin
```

#### 3. WebSocket Bağlantı Hatası
```
Çözüm: İnternet bağlantınızı ve firewall ayarlarınızı kontrol edin
```

#### 4. Veritabanı Bağlantı Hatası
```
Çözüm: Connection string'i kontrol edin ve SQL Server'ın çalıştığından emin olun
```

## 🤝 Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun (`git checkout -b feature/amazing-feature`)
3. Commit edin (`git commit -m 'Add amazing feature'`)
4. Branch'i push edin (`git push origin feature/amazing-feature`)
5. Pull Request açın

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

## 👨‍💻 Geliştirici

**GitHub Copilot** ile geliştirilmiştir.

## 🙏 Teşekkürler

- CoinGecko API ekibine
- Binance WebSocket API'sine
- React ve .NET Core topluluklarına

---

## 📞 İletişim

Sorularınız için GitHub Issues kullanın.

**Keyifli kodlamalar! 🚀**
