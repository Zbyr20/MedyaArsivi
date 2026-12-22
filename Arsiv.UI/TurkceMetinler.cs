using DevExpress.XtraEditors.Controls;

namespace Arsiv.UI
{
    // DevExpress'in Türkçe dil paketi yok; ekranda görünen düğmeleri burada çeviriyoruz
    public class TurkceMetinler : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            _ => base.GetLocalizedString(id)
        };
    }
}
