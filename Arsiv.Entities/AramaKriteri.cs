namespace Arsiv.Entities
{
    // Arama ekranı da, yapay zeka da bu sınıfı doldurur.
    public class AramaKriteri
    {
        public string? BaslikMetni { get; set; }
        public MedyaTuru? Tur { get; set; }              // null = tüm türler
        public List<string> Etiketler { get; set; } = new List<string>();
        public DateTime? Baslangic { get; set; }
        public DateTime? Bitis { get; set; }
        public int? KoleksiyonId { get; set; }
    }
}