namespace Arsiv.Business.Istisnalar
{
    // Yapay zeka servisine ulaşılamadığında ya da yanıt bozuk geldiğinde fırlatılır
    public class YapayZekaException : Exception
    {
        public YapayZekaException(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
    }
}