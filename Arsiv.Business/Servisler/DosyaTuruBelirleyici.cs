using Arsiv.Entities;

namespace Arsiv.Business.Servisler
{
    public static class DosyaTuruBelirleyici
    {
        // Uzantı → tür eşlemesi. Büyük/küçük harf fark etmez (.JPG = .jpg)
        private static readonly Dictionary<string, MedyaTuru> _uzantilar =
            new Dictionary<string, MedyaTuru>(StringComparer.OrdinalIgnoreCase)
            {
                [".jpg"] = MedyaTuru.Fotograf,
                [".jpeg"] = MedyaTuru.Fotograf,
                [".png"] = MedyaTuru.Fotograf,
                [".bmp"] = MedyaTuru.Fotograf,
                [".gif"] = MedyaTuru.Fotograf,
                [".webp"] = MedyaTuru.Fotograf,

                [".mp4"] = MedyaTuru.Video,
                [".avi"] = MedyaTuru.Video,
                [".mkv"] = MedyaTuru.Video,
                [".mov"] = MedyaTuru.Video,

                [".pdf"] = MedyaTuru.Belge,
                [".docx"] = MedyaTuru.Belge,
                [".txt"] = MedyaTuru.Belge,
                [".pptx"] = MedyaTuru.Belge,
                [".xlsx"] = MedyaTuru.Belge,

                [".mp3"] = MedyaTuru.Ses,
                [".wav"] = MedyaTuru.Ses,
                [".flac"] = MedyaTuru.Ses,
                [".m4a"] = MedyaTuru.Ses
            };

        public static IReadOnlyCollection<string> DesteklenenUzantilar => _uzantilar.Keys;

        public static MedyaTuru? TurBelirle(string dosyaYolu)
        {
            string uzanti = Path.GetExtension(dosyaYolu);
            return _uzantilar.TryGetValue(uzanti, out MedyaTuru tur) ? tur : null;
        }

        // Fabrika metodu: türe göre doğru alt sınıfı üretir
        public static MedyaOgesi Olustur(MedyaTuru tur) => tur switch
        {
            MedyaTuru.Fotograf => new Fotograf(),
            MedyaTuru.Video => new Video(),
            MedyaTuru.Belge => new Belge(),
            MedyaTuru.Ses => new Ses(),
            _ => throw new ArgumentOutOfRangeException(nameof(tur))
        };
    }
}