# T-Soft ERP Demo - ASP.NET Core 8.0

Modern ve güvenli T-Soft REST API entegrasyonu için hazırlanmış demo projesi.

## 🚀 Özellikler

- ✅ ASP.NET Core 8.0
- ✅ JWT Authentication
- ✅ T-Soft REST API Entegrasyonu
- ✅ Modern Dark Theme UI/UX
- ✅ Swagger/OpenAPI Dokümantasyonu
- ✅ Dashboard with Charts
- ✅ Responsive Design

## 📋 Gereksinimler

- .NET 8.0 SDK
- Visual Studio 2022 veya VS Code
- T-Soft API Token (appsettings.json'da yapılandırılmalı)

## 🛠️ Kurulum

1. Projeyi açın:
```bash
cd TSoftErpDemo
```

2. `appsettings.json` dosyasını düzenleyin:
```json
{
  "TSoftApi": {
    "Token": "YOUR_TSOFT_API_TOKEN_HERE",
    "BaseUrl": "https://your-domain.tsoft.biz/rest1",
    "Debug": "true"
  }
}
```

3. Bağımlılıkları yükleyin:
```bash
dotnet restore
```

4. Projeyi çalıştırın:
```bash
dotnet run
```

5. Tarayıcınızda açın:
- Ana Sayfa: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/api/docs`

## 👤 Demo Kullanıcılar

| Kullanıcı Adı | Şifre      | Rol     |
|---------------|------------|---------|
| admin         | admin123   | Admin   |
| manager       | manager123 | Manager |
| user          | user123    | User    |

## 📚 API Endpoints

### Authentication
- `POST /api/auth/login` - Kullanıcı girişi
- `POST /api/auth/logout` - Kullanıcı çıkışı
- `GET /api/auth/me` - Mevcut kullanıcı bilgisi
- `GET /api/auth/demo-users` - Demo kullanıcılar listesi

## 🏗️ Proje Yapısı

```
TSoftErpDemo/
├── Controllers/          # API ve MVC Controller'lar
│   ├── HomeController.cs
│   └── AuthController.cs
├── Models/              # Veri modelleri
│   └── TSoftApiResponse.cs
├── Services/            # İş mantığı servisleri
│   ├── TSoftApiService.cs
│   └── AuthService.cs
├── Views/               # Razor view dosyaları
│   ├── Home/
│   └── Shared/
├── wwwroot/            # Static dosyalar
│   └── css/
│       └── detail.css
├── Program.cs          # Uygulama giriş noktası
└── appsettings.json    # Yapılandırma dosyası
```

## 🎨 Tasarım

- Modern dark theme
- Responsive design
- Gradient cards
- Interactive dashboard
- Clean data tables

## 🔐 Güvenlik

- JWT token tabanlı authentication
- Secure cookie kullanımı
- CORS politikaları
- API endpoint'lerinde yetkilendirme

## 📝 Notlar

- Bu proje demo amaçlıdır
- Production ortamında HTTPS kullanılmalıdır
- T-Soft API token'ı güvenli bir şekilde saklanmalıdır

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

---

Made with ❤️ using ASP.NET Core 8.0
