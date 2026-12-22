using System.IO;
using Arsiv.Business.Istisnalar;
using Arsiv.Business.Servisler;
using Arsiv.Business.YapayZeka;
using Arsiv.Data;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Microsoft.EntityFrameworkCore;

namespace Arsiv.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Localizer.Active = new TurkceMetinler();
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            // Beklenmeyen bir hata programı kapatmasın, mesaj olarak gösterilsin
            Application.ThreadException += (_, e) => HataGoster(e.Exception.Message);

            try
            {
                using ArsivDbContext context = VeritabaniniHazirla();
                Application.Run(new AnaForm(
                    new MedyaServisi(context),
                    new KoleksiyonServisi(context),
                    YapayZekayiHazirla()));
            }
            catch (Exception hata)
            {
                HataGoster($"Program başlatılamadı: {hata.Message}");
            }
        }

        // arsiv.db her zaman exe'nin yanında durur; yoksa oluşturulur, eskiyse güncellenir
        private static ArsivDbContext VeritabaniniHazirla()
        {
            string yol = Path.Combine(AppContext.BaseDirectory, "arsiv.db");
            var secenekler = new DbContextOptionsBuilder<ArsivDbContext>()
                .UseSqlite($"Data Source={yol}")
                .Options;

            var context = new ArsivDbContext(secenekler);
            context.Database.Migrate();
            return context;
        }

        private static IYapayZekaServisi YapayZekayiHazirla()
        {
            YapayZekaAyarlari ayarlar;
            try
            {
                ayarlar = YapayZekaAyarlari.Yukle(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
            }
            catch (YapayZekaException hata)
            {
                HataGoster(hata.Message + "\nVarsayılan ayarlar kullanılacak.");
                ayarlar = new YapayZekaAyarlari();
            }
            return new YerelYapayZekaServisi(ayarlar);
        }

        private static void HataGoster(string mesaj)
            => XtraMessageBox.Show(mesaj, "Medya Arşivi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
