using Arsiv.Business.Istisnalar;
using Arsiv.Business.Servisler;
using Arsiv.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Microsoft.EntityFrameworkCore;

namespace Arsiv.UI
{
    public partial class MedyaDuzenleForm : XtraForm
    {
        private readonly MedyaServisi _medyaServisi;
        private readonly MedyaOgesi _medya;

        public MedyaDuzenleForm(MedyaServisi medyaServisi, KoleksiyonServisi koleksiyonServisi, MedyaOgesi medya)
        {
            InitializeComponent();
            _medyaServisi = medyaServisi;
            _medya = medya;

            lookKoleksiyon.Properties.DataSource = koleksiyonServisi.Listele();
            txtBaslik.Text = medya.Baslik;
            memoAciklama.Text = medya.Aciklama;
            lookKoleksiyon.EditValue = medya.KoleksiyonId;
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                // Başlık boşsa varlık sınıfı ArgumentException fırlatır, diğer alanlara hiç dokunulmaz
                _medya.Baslik = txtBaslik.Text;
                _medya.Aciklama = string.IsNullOrWhiteSpace(memoAciklama.Text) ? null : memoAciklama.Text.Trim();
                _medya.KoleksiyonId = lookKoleksiyon.EditValue as int?;
                _medyaServisi.Guncelle(_medya);

                DialogResult = DialogResult.OK;   // formu kapatır
            }
            catch (Exception hata) when (hata is GecersizMedyaException or ArgumentException or DbUpdateException)
            {
                XtraMessageBox.Show(this, hata.Message, "Kaydedilemedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Açılır kutudaki çarpı: medyayı koleksiyondan çıkarır
        private void lookKoleksiyon_ButtonClick(object? sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Clear) lookKoleksiyon.EditValue = null;
        }
    }
}
