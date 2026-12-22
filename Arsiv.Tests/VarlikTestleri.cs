using Arsiv.Entities;

namespace Arsiv.Tests
{
    public class VarlikTestleri
    {
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Baslik_BosIse_HataFirlatir(string baslik)
        {
            var video = new Video();
            Assert.Throws<ArgumentException>(() => video.Baslik = baslik);
        }

        [Fact]
        public void Baslik_BastakiVeSondakiBosluklariAtar()
        {
            var video = new Video { Baslik = "  Tatil  " };
            Assert.Equal("Tatil", video.Baslik);
        }

        [Theory]
        [InlineData(500, "500 B")]
        [InlineData(2048, "KB")]
        [InlineData(3 * 1024 * 1024, "MB")]
        public void BoyutMetni_UygunBirimiSecer(long boyut, string beklenen)
        {
            var ses = new Ses { Boyut = boyut };
            Assert.EndsWith(beklenen, ses.BoyutMetni());
        }

        // Çok biçimlilik: aynı metot, nesnenin gerçek türüne göre farklı sonuç verir
        [Fact]
        public void BilgiOzeti_HerTurdeFarkliBaslar()
        {
            var medyalar = new List<MedyaOgesi>
            {
                new Fotograf { Baslik = "a" }, new Video { Baslik = "a" },
                new Belge { Baslik = "a" }, new Ses { Baslik = "a" }
            };

            string[] baslangiclar = medyalar.Select(m => m.BilgiOzeti().Split(':')[0]).ToArray();
            Assert.Equal(new[] { "Fotoğraf", "Video", "Belge", "Ses" }, baslangiclar);
        }
    }
}