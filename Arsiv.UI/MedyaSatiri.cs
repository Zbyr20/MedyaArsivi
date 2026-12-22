using Arsiv.Entities;

namespace Arsiv.UI
{
    // Tablonun bir satırı. Varlığı doğrudan bağlamak yerine yalnızca
    // ekranda görünecek alanları taşır (DTO / görünüm modeli).
    public class MedyaSatiri
    {
        public int Id { get; }
        public string Baslik { get; }
        public string Tur { get; }
        public string Boyut { get; }
        public DateTime EklenmeTarihi { get; }
        public string Koleksiyon { get; }
        public string Etiketler { get; }

        public MedyaSatiri(MedyaOgesi medya)
        {
            Id = medya.Id;
            Baslik = medya.Baslik;
            Tur = TurAdi(medya.Tur);
            Boyut = medya.BoyutMetni();
            EklenmeTarihi = medya.EklenmeTarihi;
            Koleksiyon = medya.Koleksiyon?.Ad ?? string.Empty;
            Etiketler = string.Join(", ", medya.Etiketler.Select(me => me.Etiket.Ad).Order());
        }

        // Enum adında ğ yok, ekranda doğru yazılsın
        public static string TurAdi(MedyaTuru tur)
            => tur == MedyaTuru.Fotograf ? "Fotoğraf" : tur.ToString();
    }
}
