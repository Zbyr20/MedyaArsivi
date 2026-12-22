using Arsiv.Business.Istisnalar;
using Arsiv.Data;
using Arsiv.Data.Repositories;
using Arsiv.Entities;

namespace Arsiv.Business.Servisler
{
    public class KoleksiyonServisi
    {
        private readonly Repository<Koleksiyon> _koleksiyonlar;

        public KoleksiyonServisi(ArsivDbContext context)
        {
            _koleksiyonlar = new Repository<Koleksiyon>(context);
        }

        public Koleksiyon Ekle(string ad, string? aciklama = null)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new GecersizMedyaException("Koleksiyon adı boş olamaz.");

            ad = ad.Trim();
            if (_koleksiyonlar.Listele().Any(k => k.Ad.Equals(ad, StringComparison.OrdinalIgnoreCase)))
                throw new GecersizMedyaException($"'{ad}' adında bir koleksiyon zaten var.");

            var koleksiyon = new Koleksiyon { Ad = ad, Aciklama = aciklama };
            _koleksiyonlar.Ekle(koleksiyon);
            return koleksiyon;
        }

        public List<Koleksiyon> Listele() => _koleksiyonlar.Listele().OrderBy(k => k.Ad).ToList();

        public void Sil(int id)
        {
            Koleksiyon koleksiyon = _koleksiyonlar.Getir(id)
                ?? throw new GecersizMedyaException("Koleksiyon bulunamadı.");
            _koleksiyonlar.Sil(koleksiyon);   // medyalar silinmez, koleksiyonsuz kalır (SetNull)
        }
    }
}