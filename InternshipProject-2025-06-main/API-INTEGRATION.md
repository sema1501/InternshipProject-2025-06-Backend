# Crypto Tracker - API Integration Guide

Bu proje kripto para verilerini çeşitli API'lerden çekerek kullanıcılara gerçek zamanlı bilgi sunar. API entegrasyonu için aşağıdaki adımları izleyin.

## 🔑 API Key Kurulumu

### 1. Environment Variables Dosyası Oluşturma

Proje kök dizininde `.env` dosyası oluşturun:

```bash
cp .env.example .env
```

### 2. API Key'leri Edinme

#### CoinGecko API (Kripto Para Verileri)

- **Ücretsiz Plan**: 30 çağrı/dakika
- **Pro Plan**: 500+ çağrı/dakika
- **Kayıt**: [https://www.coingecko.com/en/api](https://www.coingecko.com/en/api)

```env
REACT_APP_COINGECKO_API_KEY=your_coingecko_api_key_here
```

#### ExchangeRate-API (Döviz Kurları)

- **Ücretsiz Plan**: 1,500 çağrı/ay
- **Pro Plan**: 100,000+ çağrı/ay
- **Kayıt**: [https://exchangerate-api.com/](https://exchangerate-api.com/)

```env
REACT_APP_EXCHANGE_RATE_API_KEY=your_exchange_rate_api_key_here
```

#### Fixer.io (Backup Döviz API)

- **Ücretsiz Plan**: 1,000 çağrı/ay
- **Pro Plan**: 10,000+ çağrı/ay
- **Kayıt**: [https://fixer.io/](https://fixer.io/)

```env
REACT_APP_FIXER_API_KEY=your_fixer_api_key_here
```

### 3. Tam .env Dosyası Örneği

```env
# API Keys for Crypto Tracker App
REACT_APP_COINGECKO_API_KEY=cg-your-actual-api-key-here
REACT_APP_EXCHANGE_RATE_API_KEY=your-exchange-rate-api-key-here
REACT_APP_FIXER_API_KEY=your-fixer-api-key-here

# Backend Configuration
REACT_APP_BACKEND_URL=http://localhost:5000

# App Configuration
REACT_APP_DEFAULT_CURRENCY=try
REACT_APP_COINS_PER_PAGE=100
```

## 🚀 API Servisleri

### CoinGecko API

- **Amaç**: Kripto para fiyatları, market cap, 24s değişim
- **Rate Limit**: API key ile artar
- **Endpoint**: `/api/v3/coins/markets`

### ExchangeRate API

- **Amaç**: USD/EUR/TRY döviz kurları
- **Rate Limit**: Aylık limitli
- **Backup**: Fixer.io API'si otomatik devreye girer

### Binance WebSocket

- **Amaç**: Gerçek zamanlı fiyat güncellemeleri
- **Rate Limit**: Sınırsız (public stream)
- **API Key**: Gerekli değil

## 🔧 API Status Kontrolü

Uygulamada API durumunu kontrol etmek için `ApiStatus` componentini kullanabilirsiniz:

```jsx
import ApiStatus from "./components/ApiStatus/ApiStatus";

function App() {
  return (
    <div>
      <ApiStatus />
      {/* Diğer componentler */}
    </div>
  );
}
```

## 🛡️ Güvenlik

- ✅ `.env` dosyası `.gitignore`'da
- ✅ API key'ler sadece `REACT_APP_` ile başlayabilir
- ✅ Production'da environment variables kullanın
- ❌ API key'leri asla kodda hardcode etmeyin

## 🎯 Kullanım Örnekleri

### CoinContext'den API Durumu Alma

```jsx
import { useContext } from "react";
import { CoinContext } from "./context/CoinContext";

function MyComponent() {
  const { apiStatus, apiConfig } = useContext(CoinContext);

  return (
    <div>
      <p>CoinGecko: {apiStatus.coingecko ? "Online" : "Offline"}</p>
      <p>API Key: {apiConfig.hasApiKeys.coingecko ? "Yes" : "No"}</p>
    </div>
  );
}
```

### Manuel API Çağrısı

```jsx
import apiService from "./services/apiService";

// Coin verileri çekme
const coins = await apiService.getCoinMarkets("usd", 50, 1);

// Döviz kurları çekme
const rates = await apiService.getExchangeRates("USD");

// API durumu kontrolü
const status = await apiService.checkApiStatus();
```

## 🔄 Hata Yönetimi

API servisi otomatik hata yönetimi yapar:

1. **Primary API** çalışmazsa **backup API**'ye geçer
2. **API rate limit** aşılırsa uyarı verir
3. **Network hatası** durumunda **fallback data** kullanır

## 📊 Rate Limits

| Servis       | Ücretsiz  | Ücretli     |
| ------------ | --------- | ----------- |
| CoinGecko    | 30/dakika | 500+/dakika |
| ExchangeRate | 1,500/ay  | 100,000+/ay |
| Fixer.io     | 1,000/ay  | 10,000+/ay  |
| Binance WS   | Sınırsız  | Sınırsız    |

## 🛠️ Troubleshooting

### API Key Çalışmıyor

1. `.env` dosyasının kök dizinde olduğunu kontrol edin
2. `REACT_APP_` prefix'ini kontrol edin
3. Uygulamayı yeniden başlatın (`npm start`)

### Rate Limit Aşımı

1. API key kullanıyor musunuz kontrol edin
2. Pro plan'e geçmeyi değerlendirin
3. Cache mekanizması ekleyin

### CORS Hatası

1. Backend API'sinin çalıştığını kontrol edin
2. Proxy ayarlarını kontrol edin
3. API URL'lerini doğrulayın

## 📞 Destek

Sorunlar için:

1. Console log'larını kontrol edin
2. Network tab'ında API çağrılarını inceleyin
3. `ApiStatus` componentini kullanarak durumu kontrol edin
