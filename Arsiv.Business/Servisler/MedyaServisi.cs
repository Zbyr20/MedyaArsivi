using System.Globalization;
using Arsiv.Business.Istisnalar;
using Arsiv.Data;
using Arsiv.Data.Repositories;
using Arsiv.Entities;

namespace Arsiv.Business.Servisler
{
    public class MedyaServisi
    {
        private readonly ArsivDbContext _context;
        private readonly MedyaRepository _medyalar;
        private readonly Repository<Etiket> _etiketler;
        private static readonly CultureInfo _tr = new CultureInfo("tr-TR");

        public MedyaServisi(ArsivDbContext context)
        {
            _context = context;
            _medyalar = new MedyaRepository(context);
            _etiketler = new Repository<Etiket>(context);
        }

        public MedyaOgesi DosyadanEkle(string dosyaYolu, int? koleksiyonId = null)
        {
            if (!File.Exists(dosyaYolu))
                throw new GecersizMedyaException($"Dosya bulunamadı: {dosyaYolu}");

            MedyaTuru? tur = DosyaTuruBelirleyici.TurBelirle(dosyaYolu);
            if (tur == null)
                throw new GecersizMedyaException(
                    $"Desteklenmeyen dosya türü: {Path.GetExtension(dosyaYolu)}");

            string tamYol = Path.GetFullPath(dosyaYolu);
            if (_context.Medyalar.Any(m => m.DosyaYolu == tamYol))
                throw new GecersizMedyaException("Bu dosya zaten arşivde.");

            MedyaOgesi medya = DosyaTuruBelirleyici.Olustur(tur.Value);
            medya.Baslik = Path.GetFileNameWithoutExtension(dosyaYolu);
            medya.DosyaYolu = tamYol;
            medya.Boyut = new FileInfo(dosyaYolu).Length;
            medya.KoleksiyonId = koleksiyonId;

            _medyalar.Ekle(medya);
            return medya;
        }

        public List<MedyaOgesi> Listele() => _medyalar.Listele();

        public List<MedyaOgesi> Ara(AramaKriteri kriter) => _medyalar.Ara(kriter);

        public MedyaOgesi Getir(int id)
            => _medyalar.Getir(id) ?? throw new GecersizMedyaException("Medya bulunamadı.");

        public void Guncelle(MedyaOgesi medya) => _medyalar.Guncelle(medya);

        public void Sil(int id) => _medyalar.Sil(Getir(id));

        public void EtiketEkle(int medyaId, string etiketAdi, bool yapayZekaMi = false)
        {
            string ad = EtiketAdiniDuzenle(etiketAdi);
            MedyaOgesi medya = Getir(medyaId);

            if (medya.Etiketler.Any(me => me.Etiket.Ad == ad))
                return; // zaten var, tekrar eklemiyoruz

            // Etiket daha önce oluşturulduysa onu kullan, yoksa yenisini oluştur
            Etiket etiket = _context.Etiketler.FirstOrDefault(e => e.Ad == ad)
                            ?? new Etiket { Ad = ad };

            medya.Etiketler.Add(new MedyaEtiket { Etiket = etiket, YapayZekaMi = yapayZekaMi });
            _context.SaveChanges();
        }

        public void EtiketCikar(int medyaId, string etiketAdi)
        {
            string ad = EtiketAdiniDuzenle(etiketAdi);
            MedyaOgesi medya = Getir(medyaId);

            MedyaEtiket? bag = medya.Etiketler.FirstOrDefault(me => me.Etiket.Ad == ad);
            if (bag == null) return;

            medya.Etiketler.Remove(bag);
            _context.SaveChanges();
        }

        public List<Etiket> TumEtiketler() => _etiketler.Listele().OrderBy(e => e.Ad).ToList();

        // "  Deniz " → "deniz" (Türkçe kurallarıyla: "IŞIK" → "ışık")
        private static string EtiketAdiniDuzenle(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new GecersizMedyaException("Etiket adı boş olamaz.");
            return ad.Trim().ToLower(_tr);
        }
    }
}