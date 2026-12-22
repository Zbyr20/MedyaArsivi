namespace Arsiv.UI
{
    // Listelerde gösterilen "ad" ile arkasındaki değeri birlikte tutar.
    // Deger null ise "Tümü" anlamına gelir.
    public class SecimOgesi<T> where T : struct
    {
        public T? Deger { get; }
        public string Ad { get; }

        public SecimOgesi(T? deger, string ad)
        {
            Deger = deger;
            Ad = ad;
        }

        // Liste ve açılır kutular ekranda bunu gösterir
        public override string ToString() => Ad;
    }
}
