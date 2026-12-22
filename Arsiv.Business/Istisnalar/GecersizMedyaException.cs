namespace Arsiv.Business.Istisnalar
{
    // İş kuralı ihlal edildiğinde fırlatılır (dosya yok, uzantı desteklenmiyor...)
    public class GecersizMedyaException : Exception
    {
        public GecersizMedyaException(string mesaj) : base(mesaj) { }
    }
}