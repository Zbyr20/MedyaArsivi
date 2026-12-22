using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Arsiv.Business.Istisnalar;
using Arsiv.Entities;

namespace Arsiv.Business.YapayZeka
{
    // OpenAI uyumlu yerel bir sunucuyla (Foundry Local, Ollama...) konuşur.
    // Veriler bilgisayardan dışarı çıkmaz.
    public class YerelYapayZekaServisi : IYapayZekaServisi
    {
        private const int EnFazlaMetin = 6000;   // modele gönderilecek en uzun metin (karakter)
        private static readonly CultureInfo _tr = new CultureInfo("tr-TR");
        // İlk istekte model belleğe yüklendiği için süre uzun tutuldu
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };

        // Etiket olamayacak sözcükler: tür adları, zaman sözcükleri, yıllar ve sık geçen fiiller
        private static readonly Regex _etiketOlmayanlar = new Regex(
            @"^((fotoğraf|resim|resimler|video|film|belge|dosya|müzik|şarkı)(lar|ler)?(ı|i)?|ses(ler|leri)?|" +
            @"(bu|geçen|son)( \S+)?|gün|bugün|dün|hafta|ay|yıl|\d{4}|(ekle|çek|kaydet)\S*)$");

        private readonly YapayZekaAyarlari _ayarlar;
        private string? _adres;      // ilk istekte bulunur, sonra tekrar kullanılır
        private string? _modelId;

        public YerelYapayZekaServisi(YapayZekaAyarlari ayarlar)
        {
            _ayarlar = ayarlar;
        }

        public bool GorselDestekli => _ayarlar.GorselDestekli;

        private bool OtomatikMi => _ayarlar.Adres.Equals(
            YapayZekaAyarlari.OtomatikAdres, StringComparison.OrdinalIgnoreCase);

        public async Task<AramaKriteri> AramayiYorumlaAsync(string cumle)
        {
            if (string.IsNullOrWhiteSpace(cumle))
                throw new YapayZekaException("Arama cümlesi boş olamaz.");

            string sistem = $$"""
                Sen bir medya arşivinin arama yardımcısısın. Kullanıcının Türkçe cümlesini arama ölçütlerine çevir.
                YALNIZCA şu biçimde JSON döndür, başka hiçbir şey yazma:
                {"baslik":string|null,"tur":"Fotograf"|"Video"|"Belge"|"Ses"|null,"etiketler":[string],"baslangic":"yyyy-MM-dd"|null,"bitis":"yyyy-MM-dd"|null}
                Kurallar:
                - tur: fotoğraf/resim=Fotograf, video/film=Video, belge/pdf/ödev=Belge, ses/müzik/şarkı=Ses. Tür söylenmediyse null.
                - etiketler: yalnızca aranan konular, küçük harfle ve yalın halde (deniz, tatil). Tür adı, zaman sözcüğü ve fiil etiket DEĞİLDİR. Konu yoksa [].
                - baslik: yalnızca "adı", "adında" ya da "başlığı" denerek bir isim verildiyse doldur, yoksa null.
                - baslangic/bitis: cümlede zaman ifadesi varsa aşağıdaki tablodan doldur, yoksa ikisi de null.
                {{TarihTablosu(DateTime.Today)}}
                Örnekler:
                "deniz fotoğrafları" -> {"baslik":null,"tur":"Fotograf","etiketler":["deniz"],"baslangic":null,"bitis":null}
                "adı rapor olan belgeler" -> {"baslik":"rapor","tur":"Belge","etiketler":[],"baslangic":null,"bitis":null}
                "bugün eklediğim müzikler" -> {"baslik":null,"tur":"Ses","etiketler":[],"baslangic":"{{DateTime.Today:yyyy-MM-dd}}","bitis":"{{DateTime.Today:yyyy-MM-dd}}"}
                "2020 yılındaki düğün videoları" -> {"baslik":null,"tur":"Video","etiketler":["düğün"],"baslangic":"2020-01-01","bitis":"2020-12-31"}
                "spor ile ilgili her şey" -> {"baslik":null,"tur":null,"etiketler":["spor"],"baslangic":null,"bitis":null}
                """;

            return KriteriCoz(await SorAsync(sistem, cumle.Trim() + " /no_think"));
        }

        public async Task<string> OzetCikarAsync(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new YapayZekaException("Özetlenecek metin boş.");

            if (metin.Length > EnFazlaMetin) metin = metin.Substring(0, EnFazlaMetin);
            return await SorAsync(
                "Verilen metni Türkçe olarak en fazla 3 cümleyle özetle. Yalnızca özeti yaz.",
                metin + " /no_think");
        }

        public async Task<EtiketOnerisi> EtiketOnerAsync(string resimYolu)
        {
            if (!GorselDestekli)
                throw new YapayZekaException("Bu model fotoğraf desteklemiyor");

            byte[] resim;
            try
            {
                resim = await File.ReadAllBytesAsync(resimYolu);
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
            {
                throw new YapayZekaException("Fotoğraf okunamadı.", hata);
            }

            string uzanti = Path.GetExtension(resimYolu).TrimStart('.').ToLowerInvariant();
            string mime = uzanti == "jpg" ? "jpeg" : uzanti;
            object[] icerik =
            {
                new { type = "text", text = "Bu fotoğrafı incele. /no_think" },
                new { type = "image_url", image_url = new { url = $"data:image/{mime};base64,{Convert.ToBase64String(resim)}" } }
            };

            string yanit = await SorAsync(
                "Fotoğrafı Türkçe tanımla. YALNIZCA şu JSON'u döndür: " +
                "{\"etiketler\":[en fazla 5 kısa, küçük harfli etiket],\"aciklama\":\"tek cümle\"}", icerik);

            return JsonOku(yanit, kok => new EtiketOnerisi
            {
                Etiketler = MetinListesi(kok, "etiketler"),
                Aciklama = Metin(kok, "aciklama") ?? string.Empty
            });
        }

        // Modelin yanıtını AramaKriteri'ne çevirir. Ağ gerektirmez, tek başına test edilebilir.
        public static AramaKriteri KriteriCoz(string yanit) => JsonOku(yanit, kok =>
        {
            var kriter = new AramaKriteri
            {
                BaslikMetni = Metin(kok, "baslik"),
                Etiketler = MetinListesi(kok, "etiketler"),
                Baslangic = Tarih(kok, "baslangic"),
                // Bitiş günü de aramaya dahil olsun: 23:59:59
                Bitis = Tarih(kok, "bitis")?.AddDays(1).AddTicks(-1)
            };

            string? tur = Metin(kok, "tur")?.Replace("ğ", "g");   // "Fotoğraf" yazarsa da kabul et
            if (Enum.TryParse(tur, ignoreCase: true, out MedyaTuru deger) && Enum.IsDefined(deger))
                kriter.Tur = deger;

            // Küçük modeller tür adını ya da "eklediğim" gibi sözcükleri de etiket sanabiliyor
            kriter.Etiketler.RemoveAll(e => _etiketOlmayanlar.IsMatch(e)
                || e.Equals(kriter.BaslikMetni, StringComparison.OrdinalIgnoreCase));

            return kriter;
        });

        // Küçük modeller tarih hesabında zorlanır; sık kullanılan aralıkları hazır veriyoruz
        private static string TarihTablosu(DateTime bugun)
        {
            var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
            DateTime haftaBasi = bugun.AddDays(-(((int)bugun.DayOfWeek + 6) % 7));   // pazartesi
            // En son yaşanan yaz: haziran gelmediyse geçen yılınki
            int yazYili = bugun.Month >= 6 ? bugun.Year : bugun.Year - 1;

            return string.Join("\n",
                Satir("bugün", bugun, bugun),
                Satir("dün", bugun.AddDays(-1), bugun.AddDays(-1)),
                Satir("bu hafta", haftaBasi, bugun),
                Satir("geçen hafta", haftaBasi.AddDays(-7), haftaBasi.AddDays(-1)),
                Satir("bu ay", ayBasi, bugun),
                Satir("geçen ay", ayBasi.AddMonths(-1), ayBasi.AddDays(-1)),
                Satir("bu yıl", new DateTime(bugun.Year, 1, 1), bugun),
                Satir("geçen yıl", new DateTime(bugun.Year - 1, 1, 1), new DateTime(bugun.Year - 1, 12, 31)),
                Satir("geçen yaz", new DateTime(yazYili, 6, 1), new DateTime(yazYili, 8, 31)));

            static string Satir(string ad, DateTime ilk, DateTime son)
                => $"  {ad}: {ilk:yyyy-MM-dd} / {son:yyyy-MM-dd}";
        }

        // --- Sunucuyla iletişim ---

        private async Task<string> SorAsync(string sistem, object kullaniciIcerigi)
        {
            try
            {
                _adres ??= OtomatikMi ? await FoundryLocal.AdresBulAsync() : _ayarlar.Adres.TrimEnd('/');
                _modelId ??= await ModelIdBulAsync();

                var istek = new
                {
                    model = _modelId,
                    temperature = 0,
                    max_tokens = 500,
                    messages = new object[]
                    {
                        new { role = "system", content = sistem },
                        new { role = "user", content = kullaniciIcerigi }
                    }
                };

                (bool basarili, string govde) = await GonderAsync(istek);
                if (!basarili && OtomatikMi && govde.Contains("not loaded"))
                {
                    // Model indirilmiş ama belleğe alınmamış: yükleyip bir kez daha dene
                    await FoundryLocal.ModelYukleAsync(_ayarlar.Model);
                    (basarili, govde) = await GonderAsync(istek);
                }
                if (!basarili)
                    throw new YapayZekaException($"Yapay zeka sunucusu hata döndürdü: {govde}");

                return JsonOku(govde, kok => DusunmeyiTemizle(
                    kok.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()));
            }
            catch (TaskCanceledException hata)
            {
                throw new YapayZekaException("Yapay zeka 2 dakika içinde yanıt vermedi.", hata);
            }
            catch (HttpRequestException hata)
            {
                // Sunucu yeniden başlamış olabilir; sonraki denemede adres yeniden aransın
                _adres = null;
                _modelId = null;
                throw new YapayZekaException("Yapay zeka sunucusuna ulaşılamadı.", hata);
            }
            catch (Exception hata) when (hata is UriFormatException or InvalidOperationException or NotSupportedException)
            {
                throw new YapayZekaException($"Yapay zeka isteği gönderilemedi: {hata.Message}", hata);
            }
        }

        private async Task<(bool Basarili, string Govde)> GonderAsync(object istek)
        {
            using HttpResponseMessage yanit =
                await _http.PostAsJsonAsync($"{_adres}/v1/chat/completions", istek);
            return (yanit.IsSuccessStatusCode, await yanit.Content.ReadAsStringAsync());
        }

        // Ayarda "qwen3-4b" yazar, sunucudaki gerçek ad "qwen3-4b-cuda-gpu" gibi olabilir
        private async Task<string> ModelIdBulAsync()
        {
            string govde = await _http.GetStringAsync($"{_adres}/v1/models");
            string? id = JsonOku(govde, kok => kok.GetProperty("data").EnumerateArray()
                .Select(m => m.GetProperty("id").GetString())
                .FirstOrDefault(ad => ad != null &&
                    ad.Contains(_ayarlar.Model, StringComparison.OrdinalIgnoreCase)));

            return id ?? throw new YapayZekaException(
                $"'{_ayarlar.Model}' modeli sunucuda bulunamadı. Önce modeli indirin.");
        }

        // --- Yanıt çözümleme ---

        private static string DusunmeyiTemizle(string? yanit)
            => Regex.Replace(yanit ?? string.Empty, "<think>.*?</think>", "", RegexOptions.Singleline).Trim();

        private static T JsonOku<T>(string metin, Func<JsonElement, T> oku)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(JsonMetni.IlkNesne(metin));
                return oku(belge.RootElement);
            }
            catch (Exception hata) when (hata is JsonException or FormatException or KeyNotFoundException
                                              or InvalidOperationException or IndexOutOfRangeException)
            {
                throw new YapayZekaException("Yapay zekanın yanıtı anlaşılamadı. Cümleyi değiştirip tekrar deneyin.", hata);
            }
        }

        private static string? Metin(JsonElement kok, string ad)
        {
            if (!kok.TryGetProperty(ad, out JsonElement deger) || deger.ValueKind != JsonValueKind.String)
                return null;

            string metin = deger.GetString()!.Trim();
            return metin.Length == 0 || metin.Equals("null", StringComparison.OrdinalIgnoreCase) ? null : metin;
        }

        private static List<string> MetinListesi(JsonElement kok, string ad)
        {
            if (!kok.TryGetProperty(ad, out JsonElement dizi) || dizi.ValueKind != JsonValueKind.Array)
                return new List<string>();

            return dizi.EnumerateArray()
                .Where(e => e.ValueKind == JsonValueKind.String)
                .Select(e => e.GetString()!.Trim().ToLower(_tr))   // etiketler veritabanında da küçük harf
                .Where(e => e.Length > 0)
                .Distinct()
                .ToList();
        }

        private static DateTime? Tarih(JsonElement kok, string ad)
            => DateTime.TryParseExact(Metin(kok, ad), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime tarih) ? tarih : null;
    }
}
