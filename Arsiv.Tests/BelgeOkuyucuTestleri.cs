using System.IO.Compression;
using Arsiv.Business.Istisnalar;
using Arsiv.Business.Servisler;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace Arsiv.Tests
{
    public class BelgeOkuyucuTestleri : TestVeritabani
    {
        [Fact]
        public void MetinOku_WordBelgesindekiParagraflariOkur()
        {
            string yol = DosyaOlustur("odev.docx", 0);
            File.Delete(yol);
            using (ZipArchive paket = ZipFile.Open(yol, ZipArchiveMode.Create))
            using (var yazar = new StreamWriter(paket.CreateEntry("word/document.xml").Open()))
                yazar.Write("""
                    <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body>
                    <w:p><w:r><w:t>Çok </w:t></w:r><w:r><w:t>biçimlilik</w:t></w:r></w:p>
                    <w:p><w:r><w:t>Kalıtım</w:t></w:r></w:p>
                    </w:body></w:document>
                    """);

            string[] satirlar = BelgeOkuyucu.MetinOku(yol, 1000).Trim().Split(Environment.NewLine);
            Assert.Equal(new[] { "Çok biçimlilik", "Kalıtım" }, satirlar);
        }

        [Fact]
        public void MetinOku_PdfSayfasiniOkur()
        {
            var pdf = new PdfDocumentBuilder();
            var yaziTipi = pdf.AddStandard14Font(Standard14Font.Helvetica);
            pdf.AddPage(PageSize.A4).AddText("Merhaba PDF", 12, new PdfPoint(50, 700), yaziTipi);
            string yol = DosyaOlustur("a.pdf");
            File.WriteAllBytes(yol, pdf.Build());

            Assert.Contains("Merhaba PDF", BelgeOkuyucu.MetinOku(yol, 1000));
        }

        [Theory]
        [InlineData("bozuk.pdf")]
        [InlineData("bozuk.docx")]
        [InlineData("tablo.xlsx")]
        public void MetinOku_BozukVeyaDesteklenmeyenBelgedeAnlasilirHataVerir(string ad)
            => Assert.Throws<GecersizMedyaException>(() => BelgeOkuyucu.MetinOku(DosyaOlustur(ad), 1000));

        [Fact]
        public void MetinOku_BosBelgedeHataVerir()
            => Assert.Throws<GecersizMedyaException>(() => BelgeOkuyucu.MetinOku(DosyaOlustur("bos.txt", 0), 1000));
    }
}