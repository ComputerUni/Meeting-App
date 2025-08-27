# 📅 MeetingApp

Bu proje, ASP.NET Core MVC kullanılarak geliştirilmiş basit bir toplantı başvuru sistemidir. Kullanıcılar toplantıya katılım durumlarını bildirebilir ve katılımcı listesini görüntüleyebilir.

## 🚀 Özellikler

- **Ana Sayfa**: Toplantı bilgilerini görüntüleme
- **Başvuru Formu**: Toplantıya katılım başvurusu yapma
- **Katılımcı Listesi**: Tüm başvuru yapan kişilerin listesi
- **Detay Görüntüleme**: Her katılımcının detay bilgilerini görme
- **Responsive Tasarım**: Bootstrap ile modern ve mobil uyumlu arayüz

## 🛠️ Teknolojiler

- **.NET 9.0** - Framework
- **ASP.NET Core MVC** - Web framework
- **Bootstrap 5** - CSS framework
- **Razor Pages** - View engine
- **C#** - Programlama dili

## 📁 Proje Yapısı

```
MeetingApp/
├── Controllers/
│   ├── HomeController.cs      # Ana sayfa kontrolcüsü
│   └── MeetingController.cs   # Toplantı işlemleri kontrolcüsü
├── Models/
│   ├── MeetingInfo.cs         # Toplantı bilgileri modeli
│   ├── UserInfo.cs           # Kullanıcı bilgileri modeli
│   └── Repository.cs         # Veri erişim katmanı
├── Views/
│   ├── Home/
│   │   └── Index.cshtml      # Ana sayfa görünümü
│   ├── Meeting/
│   │   ├── Apply.cshtml      # Başvuru formu
│   │   ├── List.cshtml       # Katılımcı listesi
│   │   ├── Details.cshtml    # Detay görünümü
│   │   └── Thanks.cshtml     # Teşekkür sayfası
│   └── Shared/
│       ├── _Layout.cshtml    # Ana layout
│       └── _Layout2.cshtml   # Alternatif layout
└── wwwroot/
    ├── css/
    │   └── styles.css        # Özel CSS dosyaları
    └── lib/
        └── bootstrap/        # Bootstrap kütüphanesi
```

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- .NET 9.0 SDK
- Visual Studio 2022 veya Visual Studio Code

### Adımlar

1. **Projeyi klonlayın**

   ```bash
   git clone https://github.com/kullaniciadi/MeetingApp.git
   cd MeetingApp
   ```

2. **Bağımlılıkları yükleyin**

   ```bash
   dotnet restore
   ```

3. **Projeyi çalıştırın**

   ```bash
   dotnet run
   ```

4. **Tarayıcıda açın**
   ```
   https://localhost:5001
   ```

## 📋 Kullanım

### Ana Sayfa

- Toplantı bilgilerini görüntüler
- Katılımcı sayısını gösterir
- "Başvuru Yap" butonu ile başvuru formuna yönlendirir

### Başvuru Formu

- Ad Soyad (zorunlu)
- Telefon (zorunlu)
- E-posta (zorunlu, geçerli format kontrolü)
- Katılım durumu (zorunlu)

### Katılımcı Listesi

- Tüm başvuru yapan kişilerin listesi
- Katılım durumuna göre renk kodlaması
- Her katılımcı için detay görüntüleme linki

## 🔧 Özelleştirme

### Toplantı Bilgilerini Değiştirme

`HomeController.cs` dosyasındaki `MeetingInfo` nesnesini düzenleyerek toplantı bilgilerini değiştirebilirsiniz:

```csharp
var meetingInfo = new MeetingInfo()
{
    Id = 1,
    Location = "Yeni Lokasyon",
    Date = new DateTime(2025, 12, 25, 14, 0, 0),
    NumberofPeople = UserCount
};
```

### Varsayılan Kullanıcıları Değiştirme

`Repository.cs` dosyasındaki `static Repository()` metodunda varsayılan kullanıcıları düzenleyebilirsiniz.

## 📝 Model Validasyonları

`UserInfo.cs` modelinde aşağıdaki validasyonlar bulunmaktadır:

- **Name**: Zorunlu alan
- **Phone**: Zorunlu alan
- **Email**: Zorunlu alan, geçerli e-posta formatı kontrolü
- **WillAttend**: Zorunlu alan

## 🎨 Tasarım

Proje Bootstrap 5 kullanılarak tasarlanmıştır:

- Responsive tasarım
- Modern ve temiz arayüz
- Mobil uyumlu
- Özel CSS ile ek stillendirmeler

⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!

