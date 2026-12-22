using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using Arsiv.Business.Istisnalar;

namespace Arsiv.Business.YapayZeka
{
    // "foundry" komut satırı aracını çalıştırır. Foundry Local her açılışta farklı
    // bir port kullandığı için adresi sabit yazamayız, ona sormamız gerekir.
    internal static class FoundryLocal
    {
        private static readonly TimeSpan _komutSuresi = TimeSpan.FromSeconds(90);

        // Sunucu kapalıysa başlatır, sonra adresini döndürür
        public static async Task<string> AdresBulAsync()
        {
            string? adres = await CalisanAdresAsync();
            if (adres == null)
            {
                await CalistirAsync("server", "start");
                adres = await CalisanAdresAsync();
            }

            return adres ?? throw new YapayZekaException(
                "Foundry Local başlatılamadı. Terminalde 'foundry server start' komutunu deneyin.");
        }

        public static Task ModelYukleAsync(string model) => CalistirAsync("model", "load", model);

        private static async Task<string?> CalisanAdresAsync()
        {
            string cikti = await CalistirAsync("server", "status", "-o", "json");
            try
            {
                using JsonDocument belge = JsonDocument.Parse(JsonMetni.IlkNesne(cikti));
                JsonElement kok = belge.RootElement;

                // Sunucu kapalıyken de eski adres yazıyor, o yüzden önce "running" kontrolü
                if (!kok.GetProperty("running").GetBoolean()) return null;
                return kok.GetProperty("webUrls").EnumerateArray().FirstOrDefault().GetString();
            }
            catch (Exception hata) when (hata is JsonException or InvalidOperationException
                                              or KeyNotFoundException or FormatException)
            {
                throw new YapayZekaException("Foundry Local'in durumu okunamadı.", hata);
            }
        }

        private static async Task<string> CalistirAsync(params string[] argumanlar)
        {
            var bilgi = new ProcessStartInfo("foundry")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            foreach (string arguman in argumanlar) bilgi.ArgumentList.Add(arguman);

            try
            {
                using Process surec = Process.Start(bilgi)
                    ?? throw new YapayZekaException("Foundry Local çalıştırılamadı.");
                using var zamanlayici = new CancellationTokenSource(_komutSuresi);

                // İki çıktıyı da okuyoruz; okunmayan çıktı dolarsa süreç kilitlenir
                Task<string> cikti = surec.StandardOutput.ReadToEndAsync(zamanlayici.Token);
                Task<string> hataMetni = surec.StandardError.ReadToEndAsync(zamanlayici.Token);
                await surec.WaitForExitAsync(zamanlayici.Token);

                string sonuc = await cikti;
                if (surec.ExitCode != 0)
                    throw new YapayZekaException(
                        $"'foundry {string.Join(' ', argumanlar)}' başarısız oldu: {(await hataMetni + sonuc).Trim()}");
                return sonuc;
            }
            catch (Win32Exception hata)
            {
                throw new YapayZekaException("Foundry Local bu bilgisayarda kurulu değil.", hata);
            }
            catch (OperationCanceledException hata)
            {
                throw new YapayZekaException("Foundry Local zamanında yanıt vermedi.", hata);
            }
        }
    }
}
