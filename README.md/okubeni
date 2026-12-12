# Görev ve Proje Takip Uygulaması

- **Seçilen Konu:** Ödev 1 — Görev ve Proje Takip Uygulaması
- **Geliştirici:** Erdem Çamur
- **Çalıştırma Adımları:**
  1. .NET 8 SDK veya üzerinin kurulu olduğundan emin olun.
  2. Proje klasöründe `dotnet run` komutunu çalıştırın.
- **Sınıfların Kısa Açıklaması:**
  - `IsKalemi` (abstract): İş kalemlerinin ortak alanlarını, `SonTarih` ve `GeciktiMi()` mantığını, `IAranabilir` uygulamasını ve `TeslimSuresiGun()` soyut metodunu barındırır.
  - `Gorev`, `HataKaydi`, `Arastirma`: `IsKalemi` sınıfından türeyen alt sınıflardır; kendi teslim sürelerini ve ek alanlarını yönetir.
  - `Calisan`: Çalışan bilgilerini, otomatik `Id` sayacını, atanan iş listesini ve arama eşleşmesini yönetir.
  - `IAranabilir`: Metin tabanlı arama için `Eslesir(string metin)` sözleşmesini tanımlar.
  - `GecersizIslemException`: İş kuralı ihlallerinde fırlatılan özel istisna sınıfıdır.
  - `Proje`: Çalışan ve iş kalemi koleksiyonlarını, atama/tamamlama kurallarını ve gecikme raporunu yönetir.