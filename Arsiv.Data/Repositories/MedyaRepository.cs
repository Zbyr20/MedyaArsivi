using Arsiv.Entities;
using Microsoft.EntityFrameworkCore;

namespace Arsiv.Data.Repositories
{
    public class MedyaRepository : Repository<MedyaOgesi>
    {
        public MedyaRepository(ArsivDbContext context) : base(context) { }

        // Koleksiyon ve etiketleri de birlikte yükleyen temel sorgu
        private IQueryable<MedyaOgesi> DetayliSorgu()
            => _set.Include(m => m.Koleksiyon)
                   .Include(m => m.Etiketler)
                       .ThenInclude(me => me.Etiket);

        public override List<MedyaOgesi> Listele()
            => DetayliSorgu().OrderByDescending(m => m.EklenmeTarihi).ToList();

        public override MedyaOgesi? Getir(int id)
            => DetayliSorgu().FirstOrDefault(m => m.Id == id);

        public List<MedyaOgesi> Ara(AramaKriteri kriter)
        {
            IQueryable<MedyaOgesi> sorgu = DetayliSorgu();

            if (!string.IsNullOrWhiteSpace(kriter.BaslikMetni))
                sorgu = sorgu.Where(m => EF.Functions.Like(m.Baslik, $"%{kriter.BaslikMetni}%"));

            if (kriter.Tur != null)
            {
                string turAdi = kriter.Tur.Value.ToString();
                sorgu = sorgu.Where(m => EF.Property<string>(m, "MedyaTipi") == turAdi);
            }

            // Her etiket için ayrı Where: medya TÜM etiketlere sahip olmalı
            foreach (string etiket in kriter.Etiketler)
                sorgu = sorgu.Where(m => m.Etiketler.Any(me => me.Etiket.Ad == etiket));

            if (kriter.Baslangic != null)
                sorgu = sorgu.Where(m => m.EklenmeTarihi >= kriter.Baslangic);

            if (kriter.Bitis != null)
                sorgu = sorgu.Where(m => m.EklenmeTarihi <= kriter.Bitis);

            if (kriter.KoleksiyonId != null)
                sorgu = sorgu.Where(m => m.KoleksiyonId == kriter.KoleksiyonId);

            return sorgu.OrderByDescending(m => m.EklenmeTarihi).ToList();
        }
    }
}