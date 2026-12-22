namespace Arsiv.Business.YapayZeka
{
    internal static class JsonMetni
    {
        // Model bazen JSON'un önüne/arkasına açıklama ya da ``` ekler.
        // Metindeki ilk { ... } bloğunu, süslü parantezleri sayarak ayıklar.
        public static string IlkNesne(string metin)
        {
            int baslangic = metin.IndexOf('{');
            if (baslangic < 0) throw new FormatException("Yanıtta JSON bulunamadı.");

            int derinlik = 0;
            bool tirnakIcinde = false;
            for (int i = baslangic; i < metin.Length; i++)
            {
                char c = metin[i];
                if (tirnakIcinde)
                {
                    if (c == '\\') i++;                  // kaçış karakterini atla: \"
                    else if (c == '"') tirnakIcinde = false;
                }
                else if (c == '"') tirnakIcinde = true;
                else if (c == '{') derinlik++;
                else if (c == '}' && --derinlik == 0)
                    return metin.Substring(baslangic, i - baslangic + 1);
            }
            throw new FormatException("Yanıttaki JSON yarım kalmış.");
        }
    }
}
