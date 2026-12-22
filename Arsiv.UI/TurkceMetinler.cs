using DevExpress.XtraEditors.Controls;

namespace Arsiv.UI
{
    // DevExpress'in Türkçe dil paketi yok; mesaj kutusu düğmelerini burada çeviriyoruz
    public class TurkceMetinler : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            _ => base.GetLocalizedString(id)
        };
    }
}
