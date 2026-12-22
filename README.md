# 🗂️ Medya Arşivi

Yapay zeka destekli masaüstü medya arşivi. Bilgisayardaki fotoğraf, video, belge ve
ses dosyalarını tek bir yerde kataloglar; koleksiyonlara ayırır, etiketler ve
yapay zeka yardımıyla otomatik etiket önerir, doğal dille aranabilir hale getirir.

> Nesne Tabanlı Programlama (YMH 219) dersi dönem sonu projesidir.

## ✨ Özellikler

| Durum | Özellik |
|---|---|
| ✅ | Dosya seçip arşive ekleme (tür, uzantıdan otomatik belirlenir) |
| ✅ | Medyaları listeleme, düzenleme, silme (diskteki dosyaya dokunulmaz) |
| ✅ | Koleksiyon oluşturma ve medyayı koleksiyona atama |
| ✅ | Etiket ekleme/çıkarma ve etikete göre filtreleme |
| ✅ | Başlık, tür ve eklenme tarihine göre arama |
| ✅ | 🤖 Fotoğraf için yapay zekadan etiket ve açıklama önerisi |
| ✅ | 🤖 Doğal dille arama ("bu ay eklediğim deniz fotoğrafları") |
| ✅ | 🤖 Belge özeti çıkarma (`.pdf`, `.docx`, `.txt`) |
| ✅ | Arşiv raporunu PDF olarak dışa aktarma |

### Ekran görüntüleri

![Ana ekran](docs/ekran-goruntuleri/01-ana-ekran.png)

| Doğal dille arama | Etiket önerisi |
|---|---|
| ![Doğal dille arama](docs/ekran-goruntuleri/04-dogal-dille-arama.png) | ![Etiket önerisi](docs/ekran-goruntuleri/05-etiket-onerisi.png) |

### Bilinen sınırlar

- Tarih filtresi ve doğal dille arama, fotoğrafın çekildiği tarihe değil arşive eklendiği tarihe bakar.
- Uzun belgelerin yalnızca baş kısmı (yaklaşık 6000 karakter) özetlenir; taranmış PDF'ler okunamaz.
- Video ve ses süresi ile belgenin sayfa sayısı dosyadan henüz okunmaz, 0 görünür.

## 🛠️ Teknolojiler

- **Dil / Platform:** C#, .NET 10
- **Arayüz:** Windows Forms + DevExpress 26.1
- **Veritabanı:** SQLite + Entity Framework Core
- **Yapay zeka:** Bilgisayarda çalışan yerel model (Ollama ya da Foundry Local). Dosyalar internete gönderilmez.
- **Test:** xUnit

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

**Gereksinimler:** Visual Studio 2026, .NET 10 SDK, DevExpress WinForms 26.1

1. Repoyu klonlayın:
   ```
   git clone https://github.com/Zbyr20/MedyaArsivi.git
   ```
2. `MedyaArsivi.slnx` dosyasını Visual Studio ile açın.
3. `Arsiv.UI` projesini başlangıç projesi yapıp **F5** ile çalıştırın.
   Veritabanı (`arsiv.db`) ilk açılışta programın yanında oluşturulur.

Testleri çalıştırmak için:

```
dotnet test Arsiv.Tests
```

### Kurulum dosyası (setup)

`kurulum/MedyaArsivi.iss` betiği, [Inno Setup 6](https://jrsoftware.org/isinfo.php) ile `MedyaArsivi-Setup.exe` dosyasını üretir. Önce betiğin başındaki `dotnet publish` komutu çalıştırılır, sonra betik derlenir. Kurulum yönetici izni istemez; hedef bilgisayarda .NET kurulu olması gerekmez. Üretilen dosya boyutu nedeniyle depoya eklenmez.

Kurulum adımları: [hoş geldiniz](docs/kurulum/01-hosgeldiniz.png) → [konum](docs/kurulum/02-konum.png) → [kısayol](docs/kurulum/03-kisayol.png) → [kurulmaya hazır](docs/kurulum/04-hazir.png)

### Yapay zeka kurulumu (isteğe bağlı)

Yapay zeka kurulu değilse program yine çalışır, yalnızca "Yapay Zeka" sekmesi kullanılamaz.

1. [Ollama](https://ollama.com)'yı kurun ve modeli indirin (3,3 GB):
   ```
   ollama pull qwen3-vl:4b-instruct
   ```
2. `Arsiv.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.json` adıyla kopyalayın.

| Ayar | Ollama | Foundry Local |
|---|---|---|
| `Adres` | `http://localhost:11434` | `otomatik` |
| `Model` | `qwen3-vl:4b-instruct` | `qwen3-4b` |
| `GorselDestekli` | `true` | `false` (etiket önerisi çalışmaz) |

## 📋 Geliştirme Süreci

- Her özellik ayrı bir dalda (`feature/...`) geliştirilir ve Pull Request ile `master`'a alınır.
- Commit mesajları [Conventional Commits](https://www.conventionalcommits.org/) formatındadır
  (`feat:`, `fix:`, `docs:`, `chore:`).

## 👤 Geliştirici

**Zübeyir** · [GitHub](https://github.com/Zbyr20)