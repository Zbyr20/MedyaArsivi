using System.Text.Json;
using Arsiv.Business.Istisnalar;

namespace Arsiv.Business.YapayZeka
{
    // appsettings.json içindeki "YapayZeka" bölümünün C# karşılığı
    public class YapayZekaAyarlari
    {
        public const string OtomatikAdres = "otomatik";

        // "otomatik" = Foundry Local'in adresi çalışma anında bulunur.
        // Ollama için örnek: "http://localhost:11434"
        public string Adres { get; set; } = OtomatikAdres;
        public string Model { get; set; } = "qwen3-4b";
        public bool GorselDestekli { get; set; }

        // Dosya yoksa varsayılan ayarlar kullanılır
        public static YapayZekaAyarlari Yukle(string dosyaYolu)
        {
            if (!File.Exists(dosyaYolu)) return new YapayZekaAyarlari();

            try
            {
                using JsonDocument belge = JsonDocument.Parse(File.ReadAllText(dosyaYolu));
                if (!belge.RootElement.TryGetProperty("YapayZeka", out JsonElement bolum))
                    return new YapayZekaAyarlari();

                return bolum.Deserialize<YapayZekaAyarlari>() ?? new YapayZekaAyarlari();
            }
            catch (Exception hata) when (hata is JsonException or InvalidOperationException or IOException)
            {
                throw new YapayZekaException($"Ayar dosyası okunamadı: {hata.Message}", hata);
            }
        }
    }
}
