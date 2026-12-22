using Arsiv.Business.Istisnalar;
using Arsiv.Business.Servisler;
using Arsiv.Entities;

namespace Arsiv.Tests
{
    public class KoleksiyonServisiTestleri : TestVeritabani
    {
        private readonly KoleksiyonServisi _servis;

        public KoleksiyonServisiTestleri()
        {
            _servis = new KoleksiyonServisi(Context);
        }

        [Fact]
        public void Ekle_BosAdiReddeder()
            => Assert.Throws<GecersizMedyaException>(() => _servis.Ekle("  "));

        [Fact]
        public void Ekle_AyniAdiHarfFarkiOlsaDaReddeder()
        {
            _servis.Ekle("Tatil");
            Assert.Throws<GecersizMedyaException>(() => _servis.Ekle("tatil"));
        }

        [Fact]
        public void Sil_IcindekiMedyayiSilmezKoleksiyonsuzBirakir()
        {
            var medyaServisi = new MedyaServisi(Context);
            Koleksiyon koleksiyon = _servis.Ekle("Tatil");
            int medyaId = medyaServisi.DosyadanEkle(DosyaOlustur("a.jpg"), koleksiyon.Id).Id;

            _servis.Sil(koleksiyon.Id);

            Assert.Empty(_servis.Listele());
            Assert.Null(medyaServisi.Getir(medyaId).KoleksiyonId);
        }
    }
}