using Arsiv.Business.Servisler;
using Arsiv.Entities;

namespace Arsiv.Tests
{
    public class DosyaTuruBelirleyiciTestleri
    {
        [Theory]
        [InlineData("deniz.jpg", MedyaTuru.Fotograf)]
        [InlineData("DENIZ.JPG", MedyaTuru.Fotograf)]
        [InlineData("film.mp4", MedyaTuru.Video)]
        [InlineData("odev.pdf", MedyaTuru.Belge)]
        [InlineData("sarki.mp3", MedyaTuru.Ses)]
        public void TurBelirle_UzantiyaGoreTuruBulur(string dosya, MedyaTuru beklenen)
            => Assert.Equal(beklenen, DosyaTuruBelirleyici.TurBelirle(dosya));

        [Theory]
        [InlineData("program.exe")]
        [InlineData("uzantisiz")]
        public void TurBelirle_DesteklenmeyenUzantidaNullDoner(string dosya)
            => Assert.Null(DosyaTuruBelirleyici.TurBelirle(dosya));

        [Theory]
        [InlineData(MedyaTuru.Fotograf, typeof(Fotograf))]
        [InlineData(MedyaTuru.Video, typeof(Video))]
        [InlineData(MedyaTuru.Belge, typeof(Belge))]
        [InlineData(MedyaTuru.Ses, typeof(Ses))]
        public void Olustur_TureUygunSinifiUretir(MedyaTuru tur, Type beklenen)
            => Assert.IsType(beklenen, DosyaTuruBelirleyici.Olustur(tur));
    }
}