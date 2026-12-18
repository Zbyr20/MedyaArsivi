# 🗂️ Medya Arşivi

Yapay zeka destekli masaüstü medya arşivi. Bilgisayardaki fotoğraf, video, belge ve
ses dosyalarını tek bir yerde kataloglar; koleksiyonlara ayırır, etiketler ve
yapay zeka yardımıyla otomatik etiket önerir, doğal dille aranabilir hale getirir.

> Nesne Tabanlı Programlama (YMH 219) dersi dönem sonu projesidir.

## ✨ Özellikler

| Durum | Özellik |
|---|---|
| ⏳ | Dosya seçip arşive ekleme (tür, uzantıdan otomatik belirlenir) |
| ⏳ | Medyaları listeleme, düzenleme, silme |
| ⏳ | Koleksiyon oluşturma ve medyayı koleksiyona atama |
| ⏳ | Etiket ekleme/çıkarma ve etikete göre filtreleme |
| ⏳ | Başlık, tür ve tarihe göre arama |
| ⏳ | 🤖 Fotoğraf için yapay zekadan etiket ve açıklama önerisi |
| ⏳ | 🤖 Doğal dille arama ("geçen yaz çektiğim deniz fotoğrafları") |
| ⏳ | 🤖 Belge özeti çıkarma |
| ⏳ | Arşiv raporu / PDF dışa aktarma |

✅ tamamlandı · 🚧 geliştiriliyor · ⏳ planlandı

## 🛠️ Teknolojiler

- **Dil / Platform:** C#, .NET 10
- **Arayüz:** Windows Forms + DevExpress
- **Veritabanı:** SQLite + Entity Framework Core
- **Yapay zeka:** Bulut API (HttpClient ile)
- **Test:** xUnit, Moq

## 🏗️ Mimari

Proje 4 katmanlı mimariyle geliştirilmiştir. Bağımlılıklar tek yönde, yukarıdan
aşağıya doğrudur; arayüz katmanı veritabanına doğrudan erişmez.

```mermaid
graph TD
    UI[Arsiv.UI<br/>Formlar] --> BL[Arsiv.Business<br/>İş kuralları, yapay zeka servisi]
    BL --> DAL[Arsiv.Data<br/>EF Core, Repository]
    DAL --> DB[(SQLite)]
    UI --> E[Arsiv.Entities<br/>Varlık sınıfları]
    BL --> E
    DAL --> E
    T[Arsiv.Tests] --> BL
```

| Proje | Görevi |
|---|---|
| `Arsiv.Entities` | Varlık sınıfları: `MedyaOgesi` (soyut), `Fotograf`, `Video`, `Belge`, `Ses`, `Koleksiyon`, `Etiket` |
| `Arsiv.Data` | Veri erişimi: `DbContext`, generic `Repository<T>` |
| `Arsiv.Business` | İş kuralları, doğrulama, yapay zeka servisi |
| `Arsiv.UI` | Kullanıcı arayüzü |
| `Arsiv.Tests` | Birim testleri |

## 🚀 Çalıştırma

**Gereksinimler:** Visual Studio 2026, .NET 10 SDK, DevExpress WinForms

1. Repoyu klonlayın:
   ```
   git clone https://github.com/Zbyr21/MedyaArsivi.git
   ```
2. `MedyaArsivi.slnx` dosyasını Visual Studio ile açın.
3. `Arsiv.UI` projesini başlangıç projesi yapıp **F5** ile çalıştırın.

> Yapay zeka özellikleri için API anahtarı gerekir. Kurulum adımları ilgili özellik
> tamamlandığında eklenecektir.

## 📋 Geliştirme Süreci

- Her özellik ayrı bir dalda (`feature/...`) geliştirilir ve Pull Request ile `master`'a alınır.
- Commit mesajları [Conventional Commits](https://www.conventionalcommits.org/) formatındadır
  (`feat:`, `fix:`, `docs:`, `chore:`).

## 👤 Geliştirici

**Zübeyir** · [GitHub](https://github.com/Zbyr21)