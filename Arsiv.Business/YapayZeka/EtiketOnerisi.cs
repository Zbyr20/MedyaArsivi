namespace Arsiv.Business.YapayZeka
{
    // Yapay zekanın bir fotoğraf için önerdiği etiketler ve açıklama
    public class EtiketOnerisi
    {
        public List<string> Etiketler { get; set; } = new List<string>();
        public string Aciklama { get; set; } = string.Empty;
    }
}