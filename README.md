# 🚀 Internship Project 2025 - Full Stack Crypto Tracker with Role Management

Bu proje, **ASP.NET Core Backend** ve **React Frontend** ile geliştirilmiş, **kapsamlı rol yönetimi sistemi** bulunan bir kripto para takip uygulamasıdır.

## ✨ Yeni Özellikler (v2.0)

### 🔐 **Rol Yönetimi Sistemi**
- **5 Farklı Rol**: SuperAdmin, Admin, Moderator, PremiumUser, User
- **JWT Authentication**: Multi-rol desteği ile güvenli kimlik doğrulama
- **Dinamik Yetkilendirme**: Kullanıcılara farklı roller atanabilir
- **Database Seeding**: Otomatik rol oluşturma ve atama

### 👤 **Gelişmiş Kullanıcı Yönetimi**
- **Username Sistemi**: Email veya username ile login
- **Profil Yönetimi**: Tam profil görüntüleme ve düzenleme
- **Şifre Değiştirme**: Güvenli şifre güncelleme
- **BCrypt Güvenlik**: Şifre hash'leme ve doğrulama

### 🎨 **Modern Frontend UI**
- **Sofistike Navbar**: Avatar ve rol rozet'leri ile dropdown menü
- **Responsive Profil Sayfası**: Tam profil yönetimi arayüzü
- **Real-time Auth**: Sayfa yenileme olmadan authentication durumu güncelleme
- **Dark/Light Tema**: Kullanıcı tercihi ile tema değiştirme

## 📋 Sistem Gereksinimleri

### 🖥️ **Gerekli Yazılımlar:**

#### **1. .NET SDK**
- **Versiyon**: .NET 9.0 veya üstü
- **İndirme**: [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)
- **Kontrol**: `dotnet --version`

#### **2. Node.js & npm**
- **Versiyon**: Node.js 18.0+ ve npm 9.0+
- **İndirme**: [https://nodejs.org/](https://nodejs.org/)
- **Kontrol**: `node --version` && `npm --version`

#### **3. Docker Desktop**
- **Versiyon**: Docker Desktop 4.0+
- **İndirme**: [https://www.docker.com/products/docker-desktop](https://www.docker.com/products/docker-desktop)
- **Kontrol**: `docker --version`

#### **4. Git**
- **Versiyon**: Git 2.30+
- **İndirme**: [https://git-scm.com/downloads](https://git-scm.com/downloads)
- **Kontrol**: `git --version`

### 🛠️ **VS Code Gerekli Extensionlar:**

#### **Backend Development:**
```bash
# C# ve .NET için
code --install-extension ms-dotnettools.csharp
code --install-extension ms-dotnettools.vscode-dotnet-runtime

# SQL Server için
code --install-extension ms-mssql.mssql

# Docker için
code --install-extension ms-azuretools.vscode-docker
```

#### **Frontend Development:**
```bash
# React ve JavaScript için
code --install-extension ms-vscode.vscode-typescript-next
code --install-extension bradlc.vscode-tailwindcss
code --install-extension esbenp.prettier-vscode
code --install-extension ms-vscode.vscode-eslint

# Auto import ve IntelliSense için
code --install-extension christian-kohler.npm-intellisense
code --install-extension christian-kohler.path-intellisense
```

#### **Genel Development:**
```bash
# Git ve debugging için
code --install-extension eamodio.gitlens
code --install-extension ms-vscode.powershell
code --install-extension ms-python.python
```

---

## 🚀 Kurulum Adımları

### **1. Repository'yi Klonlayın:**
```bash
git clone https://github.com/MatriksIQ-Intern/InternshipProject-2025-06-Backend.git
cd InternshipProject-2025-06-Backend
```

### **2. Backend Kurulumu:**

#### **a) Gerekli .NET Tools:**
```bash
# Entity Framework CLI tool
dotnet tool install --global dotnet-ef

# Developer Certificates (HTTPS için)
dotnet dev-certs https --trust
```

#### **b) Backend Dependencies:**
```bash
cd "InternshipBackend 2/src/InternshipBackend"
dotnet restore
dotnet build
```

#### **c) Veritabanı Kurulumu:**
```bash
# Docker container'ı başlat
cd "../../"
docker-compose up -d db

# Veritabanı migration'larını çalıştır
cd "src/InternshipBackend"
dotnet ef database update
```

### **3. Frontend Kurulumu:**
```bash
cd "../../../InternshipProject-2025-06-main"
npm install
```

---

## ▶️ Projeyi Çalıştırma

### **Backend (ASP.NET Core API):**
```bash
cd "InternshipBackend 2/src/InternshipBackend"
dotnet run
```
- **URL**: http://localhost:5002
- **Swagger**: http://localhost:5002/swagger

### **Frontend (React App):**
```bash
cd "InternshipProject-2025-06-main"
npm start
```
- **URL**: http://localhost:3000

### **Test Kullanıcıları:**
Uygulama başlatıldıktan sonra aşağıdaki test kullanıcıları ile giriş yapabilirsiniz:

#### **Admin Kullanıcısı:**
- **Username/Email**: testadmin
- **Password**: 123456
- **Roller**: User, Admin

#### **Normal Kullanıcı:**
- **Username/Email**: frontendtest
- **Password**: 123456
- **Roller**: User

### **Veritabanı (MSSQL Docker):**
```bash
cd "InternshipBackend 2"
docker-compose up -d db
```
- **Server**: localhost,1433
- **Username**: SA
- **Password**: YourStrong@Passw0rd
- **Database**: InternshipDb

---

## 📚 API Endpoints

### **Authentication & User Management:**
- `POST /api/Auth/register` - Kullanıcı kaydı
- `POST /api/Auth/login` - Kullanıcı girişi (email/username)
- `GET /api/Auth/me` - Mevcut kullanıcı profili
- `PUT /api/Auth/me` - Profil güncelleme
- `PUT /api/Auth/me/password` - Şifre değiştirme
- `GET /api/Auth/users` - Tüm kullanıcıları listele

### **Role Management:**
- `GET /api/Role` - Tüm rolleri listele
- `POST /api/Role` - Yeni rol oluştur
- `GET /api/Role/{id}` - Rol detayı
- `PUT /api/Role/{id}` - Rol güncelle
- `DELETE /api/Role/{id}` - Rol sil
- `POST /api/Role/{roleId}/assign/{userId}` - Kullanıcıya rol ata
- `DELETE /api/Role/{roleId}/remove/{userId}` - Kullanıcıdan rol kaldır
- `GET /api/Role/user/{userId}` - Kullanıcının rollerini listele
- `GET /api/Role/{roleId}/users` - Roldeki kullanıcıları listele

### **Mevcut Roller:**
- **SuperAdmin** (ID: 1): Tam sistem erişimi
- **Admin** (ID: 2): Yönetim yetkileri
- **Moderator** (ID: 3): Moderasyon yetkisi
- **PremiumUser** (ID: 4): Premium özellikler
- **User** (ID: 5): Standart kullanıcı (varsayılan)

---

##   Geliştirme Ayarları

### **VS Code Settings (Workspace):**

`.vscode/settings.json` dosyasını oluşturun:
```json
{
  "dotnet.defaultSolution": "InternshipBackend 2/InternshipBackend.sln",
  "omnisharp.enableRoslynAnalyzers": true,
  "editor.formatOnSave": true,
  "editor.codeActionsOnSave": {
    "source.fixAll.eslint": true
  },
  "emmet.includeLanguages": {
    "javascript": "javascriptreact"
  },
  "typescript.preferences.importModuleSpecifier": "relative"
}
```

### **VS Code Launch Configuration:**

`.vscode/launch.json` dosyasını oluşturun:
```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": ".NET Core Launch (web)",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build",
      "program": "${workspaceFolder}/InternshipBackend 2/src/InternshipBackend/bin/Debug/net9.0/InternshipBackend.dll",
      "args": [],
      "cwd": "${workspaceFolder}/InternshipBackend 2/src/InternshipBackend",
      "stopAtEntry": false,
      "serverReadyAction": {
        "action": "openExternally",
        "pattern": "\\bNow listening on:\\s+(https?://\\S+)"
      },
      "env": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      },
      "sourceFileMap": {
        "/Views": "${workspaceFolder}/Views"
      }
    }
  ]
}
```

### **VS Code Tasks:**

`.vscode/tasks.json` dosyasını oluşturun:
```json
{
  "version": "2.0.0",
  "tasks": [
    {
      "label": "build",
      "command": "dotnet",
      "type": "process",
      "args": [
        "build",
        "${workspaceFolder}/InternshipBackend 2/src/InternshipBackend/InternshipBackend.csproj",
        "/property:GenerateFullPaths=true",
        "/consoleloggerparameters:NoSummary"
      ],
      "problemMatcher": "$msCompile"
    },
    {
      "label": "publish",
      "command": "dotnet",
      "type": "process",
      "args": [
        "publish",
        "${workspaceFolder}/InternshipBackend 2/src/InternshipBackend/InternshipBackend.csproj",
        "/property:GenerateFullPaths=true",
        "/consoleloggerparameters:NoSummary"
      ],
      "problemMatcher": "$msCompile"
    },
    {
      "label": "watch",
      "command": "dotnet",
      "type": "process",
      "args": [
        "watch",
        "run",
        "--project",
        "${workspaceFolder}/InternshipBackend 2/src/InternshipBackend/InternshipBackend.csproj"
      ],
      "problemMatcher": "$msCompile"
    }
  ]
}
```

---

## 🔧 Sorun Giderme

### **Port Çakışması:**
```bash
# Backend portu değiştirme
$env:ASPNETCORE_URLS="http://localhost:5001"

# Frontend portu değiştirme
$env:PORT=3001
npm start
```

### **Docker Sorunları:**
```bash
# Container'ları yeniden başlat
docker-compose down
docker-compose up -d db

# Docker temizliği
docker system prune -f
```

### **Database Bağlantı Sorunları:**
```bash
# Connection string kontrol
# appsettings.Development.json dosyasında:
# "Server=localhost,1433;Database=InternshipDb;User Id=SA;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"

# Migration sıfırlama
dotnet ef database drop
dotnet ef database update
```

### **Entity Framework Sorunları:**
```bash
# EF Tool güncellemesi
dotnet tool update --global dotnet-ef

# Migration yeniden oluşturma
dotnet ef migrations remove
dotnet ef migrations add InitialMigration
dotnet ef database update
```

---

## 📁 Proje Yapısı

```
InternshipProject-2025-06-Backend/
├── InternshipBackend 2/                    # Backend (ASP.NET Core)
│   ├── docker-compose.yml                  # Docker yapılandırması
│   ├── Dockerfile                          # Backend Docker image
│   └── src/InternshipBackend/
│       ├── Controllers/                    # API Controllers
│       │   ├── AuthController.cs           # Authentication & Profile
│       │   ├── RoleController.cs           # Role Management
│       │   └── (diğer controllers...)
│       ├── Models/                         # Data Models
│       │   ├── User.cs                     # User entity with roles
│       │   ├── Role.cs                     # Role entity
│       │   ├── UserRole.cs                 # Many-to-many relationship
│       │   └── (diğer models...)
│       ├── Services/                       # Business Logic
│       │   ├── AuthService.cs              # Authentication logic
│       │   ├── UserService.cs              # User management
│       │   ├── RoleService.cs              # Role management
│       │   ├── JwtService.cs               # JWT token management
│       │   └── (diğer services...)
│       ├── Data/                          # Entity Framework DbContext
│       │   ├── AppDbContext.cs             # Database context
│       │   └── DataSeeder.cs               # Database seeding
│       ├── Migrations/                    # Database Migrations
│       ├── appsettings.json               # Production ayarları
│       └── appsettings.Development.json   # Development ayarları
├── InternshipProject-2025-06-main/        # Frontend (React)
│   ├── public/                            # Static files
│   ├── src/
│   │   ├── components/
│   │   │   └── Navbar/                    # Enhanced navbar with profile
│   │   ├── Pages/
│   │   │   ├── Profile/                   # Profile management page
│   │   │   ├── SignIn/                    # Enhanced login page
│   │   │   ├── SignUp/                    # Enhanced registration
│   │   │   └── (diğer pages...)
│   │   ├── services/
│   │   │   └── apiService.js              # Enhanced API integration
│   │   └── context/                       # React context
│   ├── package.json                       # NPM dependencies
│   └── README.md                          # Frontend README
└── README.md                              # Bu dosya
```

---

## 🌟 Özellikler

### **Backend API:**
- ✅ **Role Management**: 5 seviyeli rol sistemi (SuperAdmin, Admin, Moderator, PremiumUser, User)
- ✅ **JWT Authentication**: Multi-rol desteği ile güvenli kimlik doğrulama
- ✅ **User Management**: Kapsamlı kullanıcı CRUD işlemleri
- ✅ **Profile System**: Profil görüntüleme, düzenleme ve şifre değiştirme
- ✅ **Username Support**: Email veya username ile login imkanı
- ✅ **BCrypt Security**: Güvenli şifre hashleme ve doğrulama
- ✅ **RESTful API**: Swagger dokümantasyonu ile API endpoints
- ✅ **Entity Framework**: Code-first approach ile database yönetimi
- ✅ **MSSQL Database**: Docker containerized database
- ✅ **Database Seeding**: Otomatik rol ve test verisi oluşturma
- ✅ **CORS**: Frontend entegrasyonu için

### **Frontend React:**
- ✅ **Modern UI/UX**: Responsive ve kullanıcı dostu arayüz
- ✅ **Profile Management**: Tam profil yönetimi sayfası
- ✅ **Smart Navbar**: Avatar, kullanıcı detayları ve rol rozet'leri ile dropdown
- ✅ **Authentication**: Real-time login/logout durumu yönetimi
- ✅ **Role Display**: Kullanıcı rollerinin görsel olarak gösterilmesi
- ✅ **Theme Support**: Dark/Light tema değiştirme
- ✅ **Form Validation**: Kapsamlı hata yönetimi ve kullanıcı geri bildirimi
- ✅ **React Hooks**: Modern React ile state management
- ✅ **API Integration**: Axios ile optimized backend bağlantısı
- ✅ **Responsive Design**: Mobile-first approach
- ✅ **Context API**: Global state management

---

## 🤝 Katkıda Bulunma

1. **Fork** edin
2. **Feature branch** oluşturun (`git checkout -b feature/amazing-feature`)
3. **Commit** edin (`git commit -m 'Add amazing feature'`)
4. **Push** edin (`git push origin feature/amazing-feature`)
5. **Pull Request** açın

---

##   Destek

Herhangi bir sorun yaşarsanız:

1. **GitHub Issues** sekmesini kontrol edin
2. **Logs** kontrol edin:
   - Backend: Console output
   - Frontend: Browser console (F12)
   - Database: Docker logs (`docker logs internshipbackend2-db-1`)

---

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

---

##   Deployment

### **Production Build:**
```bash
# Backend
dotnet publish -c Release

# Frontend
npm run build
```

### **Docker Production:**
```bash
docker-compose up -d




## 📊 Dashboard API'ları

Admin paneli için geliştirilen dashboard uç noktaları aşağıda listelenmiştir. Bu uç noktalar sistemle ilgili temel istatistikleri sağlar.

### ✅ 1. Günlük Yeni Kullanıcı Sayısı
- **URL:** `GET /api/dashboard/daily-new-users`
- **Açıklama:** Bugün içinde kayıt olan kullanıcıların sayısını döner.
- **Örnek Cevap:**
```json
{
  "date": "2025-07-18",
  "newUserCount": 5
}

```

---

**🎯 Happy Coding! 🎯**
Harika 👍 şimdi sana README.md’nin en altına eklemen için **tek parça kopyala-yapıştır hazır Markdown bloğu** veriyorum.

Bunu **hiç değiştirmeden** al → README.md’nin en altına yapıştır → kaydet (`Ctrl+S`).

---

````markdown
---

# 🧩 SonarQube Kullanım Dokümantasyonu — Görev 1 & Görev 2

Bu doküman, SonarQube’u **Docker** ile lokal ortamda kurup; **Backend (.NET)** ve **Frontend (React/JS)** kodlarını analiz etme adımlarını özetler. Aşağıdaki adımlar tamamlandığında SonarQube’de **Crypto Backend (.NET)** ve **Crypto Frontend (Web)** projeleri “**Passed**” olarak görünür.

---

## 1) Önkoşullar

* **Docker Desktop 4+**
* **.NET SDK 9.0+** → `dotnet --version`
* **Node.js 18+ & npm 9+** → `node --version` / `npm --version`
* **Git 2.30+** → `git --version`

> Windows’ta Docker’a en az **2 GB RAM** ayrılmış olmalı.

---

## 2) SonarQube’u Docker ile Ayağa Kaldırma (Görev-1)

`C:\Users\<kullanıcı>\sonarqube-local\docker-compose.yml` oluşturun (senin makinede `<kullanıcı>` = **lenovo**):

```yaml
version: "3.8"
services:
  db:
    image: postgres:15
    container_name: sonar-db
    environment:
      POSTGRES_USER: sonar
      POSTGRES_PASSWORD: sonar
      POSTGRES_DB: sonarqube
    volumes:
      - db_data:/var/lib/postgresql/data

  sonarqube:
    image: sonarqube:community
    container_name: sonarqube
    depends_on:
      - db
    ports:
      - "9000:9000"
    environment:
      SONAR_JDBC_URL: jdbc:postgresql://db:5432/sonarqube
      SONAR_JDBC_USERNAME: sonar
      SONAR_JDBC_PASSWORD: sonar

volumes:
  db_data:
````

Çalıştır:

```powershell
mkdir $env:USERPROFILE\sonarqube-local -Force | Out-Null
cd $env:USERPROFILE\sonarqube-local
docker compose up -d
```

Durum kontrol:

```powershell
docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"
```

Tarayıcıdan aç: **[http://localhost:9000](http://localhost:9000)**

---

## 3) İlk Giriş ve Token

1. **Kullanıcı/Şifre:** `admin / admin` → ilk girişte şifreyi değiştir.
2. Sağ üst → **My Account → Security → Generate Tokens** → bir **token** üret.
3. Token’ı dosyaya kaydet:

```powershell
Set-Content "$env:USERPROFILE\sonarqube-local\token.txt" "<BURAYA_OLUŞAN_TOKEN>" -NoNewline -Encoding utf8
```

---

## 4) Backend (.NET) Analizi (Görev-2/1)

```powershell
dotnet tool update --global dotnet-sonarscanner
$TOKEN = Get-Content "$env:USERPROFILE\sonarqube-local\token.txt" -Raw
cd "C:\Users\lenovo\Desktop\InternshipProject-2025-06-Backend\InternshipBackend 2"

dotnet sonarscanner begin /k:"crypto-backend" /d:sonar.host.url="http://localhost:9000" /d:sonar.token="$TOKEN"
dotnet build .\src\InternshipBackend\InternshipBackend.csproj -c Release
dotnet sonarscanner end /d:sonar.token="$TOKEN"
```

Sonuç: SonarQube UI’da **Crypto Backend (.NET)** projesi oluşur.

---

## 5) Frontend (React/JS) Analizi (Görev-2/2)

### Seçenek A — SonarScanner CLI

```powershell
choco install sonarscanner-cli -y
$TOKEN = Get-Content "$env:USERPROFILE\sonarqube-local\token.txt" -Raw
cd "C:\Users\lenovo\Desktop\InternshipProject-2025-06-Backend\InternshipProject-2025-06-main"

sonar-scanner `
  -D"sonar.projectKey=crypto-frontend" `
  -D"sonar.sources=src" `
  -D"sonar.host.url=http://localhost:9000" `
  -D"sonar.token=$TOKEN"
```

### Seçenek B — dotnet-sonarscanner içindeki `sonar-scanner.bat`

```powershell
$TOKEN = Get-Content "$env:USERPROFILE\sonarqube-local\token.txt" -Raw
$cli = (Get-ChildItem "$HOME\.dotnet\tools\.store" -Recurse -Filter sonar-scanner.bat | Select-Object -First 1 -Expand FullName)
cd "C:\Users\lenovo\Desktop\InternshipProject-2025-06-Backend\InternshipProject-2025-06-main"
& $cli -D"sonar.projectKey=crypto-frontend" -D"sonar.sources=src" -D"sonar.host.url=http://localhost:9000" -D"sonar.token=$TOKEN"
```

Sonuç: SonarQube UI’da **Crypto Frontend (Web)** projesi oluşur.

---

## 6) Sonuçların Görüntülenmesi

[http://localhost:9000/projects](http://localhost:9000/projects) → iki proje görünür:

* **Crypto Backend (.NET)**
* **Crypto Frontend (Web)**

“Quality Gate: **Passed**” görünür.

---

## 7) Servisleri Yönetme

```powershell
# Başlatma
cd $env:USERPROFILE\sonarqube-local ; docker compose up -d

# Durdurma
cd $env:USERPROFILE\sonarqube-local ; docker compose down

# Loglar
docker logs sonarqube -f
docker logs sonar-db -f

# Yeniden başlatma
docker restart sonarqube
```

> Windows yeniden başlarsa: `docker start sonar-db sonarqube`

---

## 8) README’ye Ekleme ve GitHub’a Gönderme

```powershell
cd "C:\Users\lenovo\Desktop\InternshipProject-2025-06-Backend"
git add README.md
git commit -m "docs: SonarQube Görev 1 & 2 kullanım dokümantasyonu eklendi"
git push
```

---

## 9) Sorun Giderme

* **`sonarqube` “unhealthy”** ama UI açılıyor → healthcheck gecikmesi, birkaç dk bekle.
* **9000 portu dolu** → `netstat -ano | findstr :9000` ile kontrol et.
* **Bellek yetersiz** → Docker Desktop → Resources → RAM ≥ 2 GB.
* **Frontend analiz “sources not found”** → `-D"sonar.sources=src"` doğru mu bak.
* **Backend build hatası** → Önce `dotnet build` ile derleyip hatayı çöz.

---

### Görevlerin Durumu

* **Görev-1 (Docker ile SonarQube kurulum):** ✅
* **Görev-2 (Backend & Frontend analizi):** ✅
  → Sonuçlar SonarQube UI’da **Passed**.

---

```

---

👉 Şimdi bunu README.md’nin en altına yapıştır, kaydet.  
Bitirince bana haber ver, sana hemen `git add/commit/push` komutlarını verdireyim 🚀
```

