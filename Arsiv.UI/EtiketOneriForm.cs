using Arsiv.Business.YapayZeka;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace Arsiv.UI
{
    // Yapay zekanın önerilerini gösterir; hangilerinin kaydedileceğine kullanıcı karar verir
    public partial class EtiketOneriForm : XtraForm
    {
        public EtiketOneriForm(EtiketOnerisi oneri)
        {
            InitializeComponent();
            foreach (string etiket in oneri.Etiketler)
                lstOneriler.Items.Add(etiket, isChecked: true);

            memoAciklama.Text = oneri.Aciklama;
            chkAciklama.Enabled = oneri.Aciklama.Length > 0;
        }

        public List<string> SecilenEtiketler => lstOneriler.Items.Cast<CheckedListBoxItem>()
            .Where(o => o.CheckState == CheckState.Checked)
            .Select(o => (string)o.Value)
            .ToList();

        // Kutu işaretli değilse null: medyanın açıklamasına dokunulmaz
        public string? SecilenAciklama
            => chkAciklama.Checked && !string.IsNullOrWhiteSpace(memoAciklama.Text) ? memoAciklama.Text.Trim() : null;
    }
}
