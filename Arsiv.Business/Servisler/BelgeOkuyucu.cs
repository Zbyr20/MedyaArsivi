using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using Arsiv.Business.Istisnalar;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace Arsiv.Business.Servisler
{
    // Belgelerin içindeki yazıyı düz metin olarak çıkarır (yapay zekaya özetletmek için)
    public static class BelgeOkuyucu
    {
        // Uzantı → okuma metodu. Yeni bir belge türü eklemek için buraya bir satır yeter.
        private static readonly Dictionary<string, Func<string, IEnumerable<string>>> _okuyucular =
            new Dictionary<string, Func<string, IEnumerable<string>>>(StringComparer.OrdinalIgnoreCase)
            {
                [".txt"] = File.ReadLines,
                [".pdf"] = PdfSayfalari,
                [".docx"] = WordParagraflari
            };

        public static bool OkunabilirMi(string dosyaYolu)
            => _okuyucular.ContainsKey(Path.GetExtension(dosyaYolu));

        // enFazla karaktere ulaşınca durur; uzun bir PDF'in tamamını okumak gereksiz.
        // Dönen metin enFazla'dan uzunsa belgenin devamı var demektir.
        public static string MetinOku(string dosyaYolu, int enFazla)
        {
            if (!_okuyucular.TryGetValue(Path.GetExtension(dosyaYolu), out var oku))
                throw new GecersizMedyaException("Yalnızca .txt, .pdf ve .docx belgeleri okunabilir.");

            var metin = new StringBuilder();
            try
            {
                foreach (string parca in oku(dosyaYolu))
                {
                    if (!string.IsNullOrWhiteSpace(parca)) metin.AppendLine(parca.Trim());
                    if (metin.Length > enFazla) break;
                }
            }
            catch (Exception hata)
            {
                // Bozuk ya da şifreli dosyada kütüphaneler çok farklı hatalar fırlatabiliyor
                throw new GecersizMedyaException(
                    $"Belge okunamadı. Dosya bozuk, şifreli ya da başka bir programda açık olabilir.\n({hata.Message})");
            }

            if (metin.Length == 0)
                throw new GecersizMedyaException(
                    "Belgede okunabilir yazı bulunamadı. Taranmış (fotoğraf halinde) bir belge olabilir.");
            return metin.ToString();
        }

        private static IEnumerable<string> PdfSayfalari(string yol)
        {
            using PdfDocument belge = PdfDocument.Open(yol);
            foreach (var sayfa in belge.GetPages())
                yield return ContentOrderTextExtractor.GetText(sayfa);
        }

        // .docx aslında bir zip dosyasıdır; yazı word/document.xml içinde durur
        private static IEnumerable<string> WordParagraflari(string yol)
        {
            using ZipArchive paket = ZipFile.OpenRead(yol);
            ZipArchiveEntry icerik = paket.GetEntry("word/document.xml")
                ?? throw new InvalidDataException("Geçerli bir Word belgesi değil.");

            using Stream akis = icerik.Open();
            XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
            foreach (XElement paragraf in XDocument.Load(akis).Descendants(w + "p"))
                yield return string.Concat(paragraf.Descendants(w + "t").Select(t => t.Value));
        }
    }
}