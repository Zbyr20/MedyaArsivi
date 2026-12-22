using Arsiv.Business.Istisnalar;
using Arsiv.Business.Servisler;
using Arsiv.Entities;

namespace Arsiv.Tests
{
    public class MedyaServisiTestleri : TestVeritabani
    {
        private readonly MedyaServisi _servis;

        public MedyaServisiTestleri()
        {
            _servis = new MedyaServisi(Context);
        }

        [Fact]
        public void DosyadanEkle_BilgileriDosyadanDoldurur()
        {
            MedyaOgesi medya = _servis.DosyadanEkle(DosyaOlustur("Antalya.jpg", 123));

            Assert.IsType<Fotograf>(medya);
            Assert.Equal("Antalya", medya.Baslik);
            Assert.Equal(123, medya.Boyut);
            Assert.Single(_servis.Listele());
        }

        [Fact]
        public void DosyadanEkle_AyniDosyaIkinciKezEklenemez()
        {
            string yol = DosyaOlustur("a.jpg");
            _servis.DosyadanEkle(yol);
            Assert.Throws<GecersizMedyaException>(() => _servis.DosyadanEkle(yol));
        }

        [Fact]
        public void DosyadanEkle_OlmayanVeDesteklenmeyenDosyayiReddeder()
        {
            Assert.Throws<GecersizMedyaException>(() => _servis.DosyadanEkle("olmayan.jpg"));
            Assert.Throws<GecersizMedyaException>(() => _servis.DosyadanEkle(DosyaOlustur("a.exe")));
        }

        [Fact]
        public void Sil_KaydiSilerDosyayaDokunmaz()
        {
            string yol = DosyaOlustur("a.mp3");
            _servis.Sil(_servis.DosyadanEkle(yol).Id);

            Assert.Empty(_servis.Listele());
            Assert.True(File.Exists(yol));
        }

        [Fact]
        public void EtiketEkle_KucukHarfeCevirirVeTekrarEklemez()
        {
            int id = _servis.DosyadanEkle(DosyaOlustur("a.jpg")).Id;
            _servis.EtiketEkle(id, "  IŞIK ");
            _servis.EtiketEkle(id, "ışık");

            MedyaEtiket bag = Assert.Single(_servis.Getir(id).Etiketler);
            Assert.Equal("ışık", bag.Etiket.Ad);   // Türkçe kuralı: I → ı
        }

        [Fact]
        public void EtiketEkle_AyniEtiketIkiMedyadaOrtakKullanilir()
        {
            _servis.EtiketEkle(_servis.DosyadanEkle(DosyaOlustur("a.jpg")).Id, "tatil");
            _servis.EtiketEkle(_servis.DosyadanEkle(DosyaOlustur("b.jpg")).Id, "tatil");
            Assert.Single(_servis.TumEtiketler());
        }

        [Fact]
        public void EtiketCikar_YalnizcaOEtiketiKaldirir()
        {
            int id = _servis.DosyadanEkle(DosyaOlustur("a.jpg")).Id;
            _servis.EtiketEkle(id, "deniz");
            _servis.EtiketEkle(id, "tatil");
            _servis.EtiketCikar(id, "deniz");
            Assert.Equal("tatil", Assert.Single(_servis.Getir(id).Etiketler).Etiket.Ad);
        }

        [Fact]
        public void Ara_TurVeBasligaGoreSuzer()
        {
            _servis.DosyadanEkle(DosyaOlustur("tatil foto.jpg"));
            _servis.DosyadanEkle(DosyaOlustur("tatil video.mp4"));
            _servis.DosyadanEkle(DosyaOlustur("ders.jpg"));

            var sonuc = _servis.Ara(new AramaKriteri { BaslikMetni = "tatil", Tur = MedyaTuru.Fotograf });
            Assert.Equal("tatil foto", Assert.Single(sonuc).Baslik);
        }

        [Fact]
        public void Ara_BirdenFazlaEtikettenHepsiniArar()
        {
            int ikisi = _servis.DosyadanEkle(DosyaOlustur("a.jpg")).Id;
            int biri = _servis.DosyadanEkle(DosyaOlustur("b.jpg")).Id;
            _servis.EtiketEkle(ikisi, "deniz");
            _servis.EtiketEkle(ikisi, "tatil");
            _servis.EtiketEkle(biri, "deniz");

            var sonuc = _servis.Ara(new AramaKriteri { Etiketler = { "deniz", "tatil" } });
            Assert.Equal(ikisi, Assert.Single(sonuc).Id);
        }

        [Fact]
        public void Ara_TarihAraligininDisindakileriGetirmez()
        {
            MedyaOgesi eski = _servis.DosyadanEkle(DosyaOlustur("eski.jpg"));
            eski.EklenmeTarihi = new DateTime(2020, 5, 1);
            _servis.Guncelle(eski);
            _servis.DosyadanEkle(DosyaOlustur("yeni.jpg"));

            var sonuc = _servis.Ara(new AramaKriteri
            {
                Baslangic = new DateTime(2020, 1, 1),
                Bitis = new DateTime(2020, 12, 31)
            });
            Assert.Equal("eski", Assert.Single(sonuc).Baslik);
        }
    }
}