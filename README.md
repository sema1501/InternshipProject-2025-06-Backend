# 🚀 Internship Project 2025 - Full Stack Crypto Tracker

Bu proje, **ASP.NET Core Backend** ve **React Frontend** ile geliştirilmiş bir kripto para takip uygulamasıdır.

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
- **URL**: http://localhost:5000
- **Swagger**: http://localhost:5000/swagger

### **Frontend (React App):**
```bash
cd "InternshipProject-2025-06-main"
npm start
```
- **URL**: http://localhost:3000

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

## � Geliştirme Ayarları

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
InternshipProject-2025-06-Backend-1/
├── InternshipBackend 2/                    # Backend (ASP.NET Core)
│   ├── docker-compose.yml                  # Docker yapılandırması
│   ├── Dockerfile                          # Backend Docker image
│   └── src/InternshipBackend/
│       ├── Controllers/                    # API Controllers
│       ├── Models/                         # Data Models
│       ├── Services/                       # Business Logic
│       ├── Data/                          # Entity Framework DbContext
│       ├── Migrations/                    # Database Migrations
│       ├── appsettings.json               # Production ayarları
│       └── appsettings.Development.json   # Development ayarları
├── InternshipProject-2025-06-main/        # Frontend (React)
│   ├── public/                            # Static files
│   ├── src/
│   │   ├── components/                    # React components
│   │   ├── Pages/                         # Page components
│   │   ├── services/                      # API service
│   │   └── context/                       # React context
│   ├── package.json                       # NPM dependencies
│   └── README.md                          # Frontend README
└── README.md                              # Bu dosya
```

---

## 🌟 Özellikler

### **Backend API:**
- ✅ **Authentication**: BCrypt ile güvenli şifre hashleme
- ✅ **RESTful API**: Swagger dokümantasyonu
- ✅ **Entity Framework**: Code-first approach
- ✅ **MSSQL Database**: Docker containerized
- ✅ **CORS**: Frontend entegrasyonu için

### **Frontend React:**
- ✅ **Modern React**: Hooks & Functional Components
- ✅ **Responsive Design**: Mobile-first approach
- ✅ **API Integration**: Axios ile backend bağlantısı
- ✅ **State Management**: Context API
- ✅ **Error Handling**: User-friendly error messages

---

## 🤝 Katkıda Bulunma

1. **Fork** edin
2. **Feature branch** oluşturun (`git checkout -b feature/amazing-feature`)
3. **Commit** edin (`git commit -m 'Add amazing feature'`)
4. **Push** edin (`git push origin feature/amazing-feature`)
5. **Pull Request** açın

---

## � Destek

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

## � Deployment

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
```

---

**🎯 Happy Coding! 🎯**
