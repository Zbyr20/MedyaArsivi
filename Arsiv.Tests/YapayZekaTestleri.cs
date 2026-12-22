using Arsiv.Business.Istisnalar;
using Arsiv.Business.YapayZeka;
using Arsiv.Entities;

namespace Arsiv.Tests
{
    // Model çalıştırmadan, gelebilecek yanıtların doğru çözüldüğünü sınar
    public class YapayZekaTestleri
    {
        [Fact]
        public void KriteriCoz_TumAlanlariDoldurur()
        {
            AramaKriteri kriter = YerelYapayZekaServisi.KriteriCoz(
                """{"baslik":"rapor","tur":"Belge","etiketler":["Ders"],"baslangic":"2026-06-01","bitis":"2026-08-31"}""");

            Assert.Equal("rapor", kriter.BaslikMetni);
            Assert.Equal(MedyaTuru.Belge, kriter.Tur);
            Assert.Equal(new[] { "ders" }, kriter.Etiketler);
            Assert.Equal(new DateTime(2026, 6, 1), kriter.Baslangic);
            // Bitiş gününün tamamı aramaya dahil
            Assert.Equal(new DateTime(2026, 9, 1).AddTicks(-1), kriter.Bitis);
        }

        [Fact]
        public void KriteriCoz_JsonCevresindekiYaziyiYokSayar()
        {
            AramaKriteri kriter = YerelYapayZekaServisi.KriteriCoz(
                "İşte sonuç:\n```json\n{\"tur\":\"Fotoğraf\",\"etiketler\":[]}\n```\nUmarım yardımcı olur.");
            Assert.Equal(MedyaTuru.Fotograf, kriter.Tur);
        }

        [Fact]
        public void KriteriCoz_EtiketOlmayanSozcukleriEler()
        {
            AramaKriteri kriter = YerelYapayZekaServisi.KriteriCoz(
                """{"etiketler":["deniz","fotoğraflar","bu ay","2025","eklediğim"]}""");
            Assert.Equal(new[] { "deniz" }, kriter.Etiketler);
        }

        [Theory]
        [InlineData("Üzgünüm, anlayamadım.")]
        [InlineData("{\"tur\":\"Video\"")]
        [InlineData("")]
        public void KriteriCoz_BozukYanittaAnlasilirHataVerir(string yanit)
            => Assert.Throws<YapayZekaException>(() => YerelYapayZekaServisi.KriteriCoz(yanit));

        [Fact]
        public async Task EtiketOner_GorselDesteklenmiyorsaHataVerir()
        {
            var servis = new YerelYapayZekaServisi(new YapayZekaAyarlari { GorselDestekli = false });
            await Assert.ThrowsAsync<YapayZekaException>(() => servis.EtiketOnerAsync("a.jpg"));
        }
    }
}