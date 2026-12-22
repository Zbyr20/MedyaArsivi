using DevExpress.Drawing.Printing;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;

namespace Arsiv.UI
{
    // Tabloda o an görünen listeyi başlıklı bir PDF raporuna çevirir
    public static class ArsivRaporu
    {
        public static void PdfKaydet(GridControl tablo, int medyaSayisi, string dosyaYolu)
        {
            using var yazdirma = new PrintingSystem();
            using var rapor = new PrintableComponentLink(yazdirma)
            {
                Component = tablo,
                Landscape = true,
                PaperKind = DXPaperKind.A4
            };
            rapor.CreateReportHeaderArea += (_, e) =>
            {
                float genislik = e.Graph.ClientPageSize.Width;
                e.Graph.BackColor = Color.Transparent;

                e.Graph.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                e.Graph.DrawString("Medya Arşivi Raporu", Color.Black,
                    new RectangleF(0, 0, genislik, 34), BorderSide.None);

                e.Graph.Font = new Font("Segoe UI", 9);
                e.Graph.DrawString($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}    Medya sayısı: {medyaSayisi}",
                    Color.DimGray, new RectangleF(0, 36, genislik, 26), BorderSide.None);
            };
            rapor.ExportToPdf(dosyaYolu);
        }
    }
}