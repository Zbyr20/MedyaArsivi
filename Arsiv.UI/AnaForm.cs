using System.Diagnostics;
using System.IO;
using System.Text;
using Arsiv.Business.Istisnalar;
using Arsiv.Business.Servisler;
using Arsiv.Business.YapayZeka;
using Arsiv.Entities;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace Arsiv.UI
{
    public partial class AnaForm : RibbonForm
    {
        private const string TumEtiketler = "Tüm etiketler";

        private readonly MedyaServisi _medyaServisi;
        private readonly KoleksiyonServisi _koleksiyonServisi;
        private readonly IYapayZekaServisi _yapayZeka;

        // Doğal dille arama yapıldıysa onun ölçütleri; null ise üstteki kutular geçerli
        private AramaKriteri? _yapayZekaKriteri;
        private MedyaOgesi? _seciliMedya;

        // Kutuları kod değiştirirken her değişiklikte yeniden arama yapılmasın
        private bool _kutularDolduruluyor;

        public AnaForm(MedyaServisi medyaServisi, KoleksiyonServisi koleksiyonServisi, IYapayZekaServisi yapayZeka)
        {
            InitializeComponent();
            _medyaServisi = medyaServisi;
            _koleksiyonServisi = koleksiyonServisi;
            _yapayZeka = yapayZeka;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _kutularDolduruluyor = true;
            cmbTur.Properties.Items.Add(new SecimOgesi<MedyaTuru>(null, "Tüm türler"));
            foreach (MedyaTuru tur in Enum.GetValues<MedyaTuru>())
                cmbTur.Properties.Items.Add(new SecimOgesi<MedyaTuru>(tur, MedyaSatiri.TurAdi(tur)));
            cmbTur.SelectedIndex = 0;
            _kutularDolduruluyor = false;

            HerSeyiYenile();
        }

        // ---------- Listeleme ve arama ----------

        private void HerSeyiYenile()
        {
            KoleksiyonlariDoldur(SeciliKoleksiyon?.Deger);
            EtiketFiltresiniDoldur();
            MedyalariListele();
        }

        private SecimOgesi<int>? SeciliKoleksiyon => lstKoleksiyonlar.SelectedItem as SecimOgesi<int>;

        private void KoleksiyonlariDoldur(int? secilecekId)
        {
            _kutularDolduruluyor = true;
            lstKoleksiyonlar.Items.Clear();
            lstKoleksiyonlar.Items.Add(new SecimOgesi<int>(null, "Tümü"));
            foreach (Koleksiyon koleksiyon in _koleksiyonServisi.Listele())
                lstKoleksiyonlar.Items.Add(new SecimOgesi<int>(koleksiyon.Id, koleksiyon.Ad));

            int sira = lstKoleksiyonlar.Items.Cast<SecimOgesi<int>>().ToList().FindIndex(k => k.Deger == secilecekId);
            lstKoleksiyonlar.SelectedIndex = Math.Max(sira, 0);
            _kutularDolduruluyor = false;
        }

        private void EtiketFiltresiniDoldur()
        {
            string onceki = cmbEtiket.Text;
            _kutularDolduruluyor = true;
            cmbEtiket.Properties.Items.Clear();
            cmbEtiket.Properties.Items.Add(TumEtiketler);
            foreach (Etiket etiket in _medyaServisi.TumEtiketler())
                cmbEtiket.Properties.Items.Add(etiket.Ad);
            cmbEtiket.SelectedIndex = Math.Max(cmbEtiket.Properties.Items.IndexOf(onceki), 0);
            _kutularDolduruluyor = false;
        }

        private void MedyalariListele()
        {
            int? seciliId = _seciliMedya?.Id;

            AramaKriteri kriter = _yapayZekaKriteri ?? KutulardanKriterOlustur();
            kriter.KoleksiyonId = SeciliKoleksiyon?.Deger;
            List<MedyaSatiri> satirlar = _medyaServisi.Ara(kriter).Select(m => new MedyaSatiri(m)).ToList();

            gridMedya.DataSource = satirlar;
            lblSayi.Caption = $"Medya sayısı: {satirlar.Count}";

            // Yenilemeden önce seçili olan satırı yeniden seç
            int sira = satirlar.FindIndex(s => s.Id == seciliId);
            if (sira >= 0) gorunum.FocusedRowHandle = gorunum.GetRowHandle(sira);
            gorunum.ClearSelection();
            gorunum.SelectRow(gorunum.FocusedRowHandle);
            AyrintilariGoster();
        }

        private AramaKriteri KutulardanKriterOlustur()
        {
            var kriter = new AramaKriteri
            {
                BaslikMetni = txtArama.Text.Trim(),
                Tur = (cmbTur.SelectedItem as SecimOgesi<MedyaTuru>)?.Deger,
                Baslangic = (tarihBaslangic.EditValue as DateTime?)?.Date,
                // Bitiş günü de dahil olsun: 23:59:59
                Bitis = (tarihBitis.EditValue as DateTime?)?.Date.AddDays(1).AddTicks(-1)
            };
            if (cmbEtiket.SelectedIndex > 0) kriter.Etiketler.Add(cmbEtiket.Text);
            return kriter;
        }

        // Arama, tür, etiket ve tarih kutularının ortak olayı
        private void Filtre_Degisti(object? sender, EventArgs e)
        {
            if (_kutularDolduruluyor) return;
            _yapayZekaKriteri = null;
            lblKriter.Caption = string.Empty;
            MedyalariListele();
        }

        private void lstKoleksiyonlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_kutularDolduruluyor) MedyalariListele();
        }

        private void btnTemizle_ItemClick(object? sender, ItemClickEventArgs e)
        {
            FiltreKutulariniSifirla();
            _yapayZekaKriteri = null;
            lblKriter.Caption = string.Empty;
            MedyalariListele();
        }

        private void FiltreKutulariniSifirla()
        {
            _kutularDolduruluyor = true;
            txtArama.Text = string.Empty;
            cmbTur.SelectedIndex = 0;
            cmbEtiket.SelectedIndex = 0;
            tarihBaslangic.EditValue = null;
            tarihBitis.EditValue = null;
            _kutularDolduruluyor = false;
        }

        // ---------- Arşiv sekmesi ----------

        private void btnDosyaEkle_ItemClick(object? sender, ItemClickEventArgs e)
        {
            string uzantilar = string.Join(";", DosyaTuruBelirleyici.DesteklenenUzantilar.Select(u => "*" + u));
            using var pencere = new OpenFileDialog
            {
                Title = "Arşive eklenecek dosyaları seçin",
                Filter = $"Desteklenen dosyalar|{uzantilar}",
                Multiselect = true
            };
            if (pencere.ShowDialog(this) == DialogResult.OK) DosyalariEkle(pencere.FileNames);
        }

        private void DosyalariEkle(IEnumerable<string> dosyalar)
        {
            var hatalar = new StringBuilder();
            foreach (string dosya in dosyalar)
            {
                try
                {
                    // Solda bir koleksiyon seçiliyse dosya ona eklenir
                    MedyaOgesi medya = _medyaServisi.DosyadanEkle(dosya, SeciliKoleksiyon?.Deger);
                    if (medya is Fotograf fotograf) FotografBoyutunuKaydet(fotograf);
                }
                catch (GecersizMedyaException hata)
                {
                    hatalar.AppendLine($"• {Path.GetFileName(dosya)}: {hata.Message}");
                }
            }

            MedyalariListele();
            if (hatalar.Length > 0) Uyar("Bazı dosyalar eklenemedi:\n\n" + hatalar);
        }

        // Genişlik ve yüksekliği okumak görüntü kütüphanesi ister, o yüzden arayüz katmanında
        private void FotografBoyutunuKaydet(Fotograf fotograf)
        {
            using Image? resim = ResimYukle(fotograf.DosyaYolu);
            if (resim == null) return;

            fotograf.Genislik = resim.Width;
            fotograf.Yukseklik = resim.Height;
            _medyaServisi.Guncelle(fotograf);
        }

        private void btnSil_ItemClick(object? sender, ItemClickEventArgs e)
        {
            List<MedyaSatiri> secililer = gorunum.GetSelectedRows()
                .Select(r => gorunum.GetRow(r)).OfType<MedyaSatiri>().ToList();
            if (secililer.Count == 0)
            {
                Uyar("Önce listeden bir medya seçin.");
                return;
            }

            string neyi = secililer.Count == 1 ? $"'{secililer[0].Baslik}'" : $"{secililer.Count} medya";
            if (!Onayla($"{neyi} arşivden silinsin mi?\n\nBilgisayarındaki dosya silinmez.")) return;

            foreach (MedyaSatiri satir in secililer)
            {
                try
                {
                    _medyaServisi.Sil(satir.Id);
                }
                catch (GecersizMedyaException hata)
                {
                    Uyar(hata.Message);
                }
            }
            MedyalariListele();
        }

        private void btnYenile_ItemClick(object? sender, ItemClickEventArgs e) => HerSeyiYenile();

        private void gorunum_RowClick(object? sender, RowClickEventArgs e)
        {
            if (e.Clicks != 2 || e.Button != MouseButtons.Left || _seciliMedya == null) return;

            using var form = new MedyaDuzenleForm(_medyaServisi, _koleksiyonServisi, _seciliMedya);
            if (form.ShowDialog(this) == DialogResult.OK) MedyalariListele();
        }

        private void btnPdfRaporu_ItemClick(object? sender, ItemClickEventArgs e)
        {
            using var pencere = new SaveFileDialog
            {
                Title = "Arşiv raporunu kaydet",
                Filter = "PDF dosyası|*.pdf",
                FileName = $"Arsiv Raporu {DateTime.Today:yyyy-MM-dd}.pdf"
            };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                ArsivRaporu.PdfKaydet(gridMedya, gorunum.RowCount, pencere.FileName);
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
            {
                Uyar("Rapor kaydedilemedi. Aynı adlı PDF açıksa kapatıp tekrar deneyin.\n\n" + hata.Message);
                return;
            }

            if (Onayla("Rapor kaydedildi. Şimdi açılsın mı?"))
                Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
        }

        // ---------- Koleksiyon sekmesi ----------

        private void btnYeniKoleksiyon_ItemClick(object? sender, ItemClickEventArgs e)
        {
            string? ad = XtraInputBox.Show(this, "Koleksiyonun adı:", "Yeni Koleksiyon", string.Empty);
            if (string.IsNullOrWhiteSpace(ad)) return;   // İptal'e basıldı ya da boş bırakıldı

            try
            {
                Koleksiyon yeni = _koleksiyonServisi.Ekle(ad);
                KoleksiyonlariDoldur(yeni.Id);
                MedyalariListele();
            }
            catch (GecersizMedyaException hata)
            {
                Uyar(hata.Message);
            }
        }

        private void btnKoleksiyonSil_ItemClick(object? sender, ItemClickEventArgs e)
        {
            if (SeciliKoleksiyon?.Deger is not int id)
            {
                Uyar("Önce soldan silinecek koleksiyonu seçin.");
                return;
            }
            if (!Onayla($"'{SeciliKoleksiyon.Ad}' koleksiyonu silinsin mi?\n\nİçindeki medyalar arşivde kalır.")) return;

            try
            {
                _koleksiyonServisi.Sil(id);
            }
            catch (GecersizMedyaException hata)
            {
                Uyar(hata.Message);
            }
            HerSeyiYenile();
        }

        // ---------- Ayrıntı paneli ve etiketler ----------

        private void gorunum_FocusedRowChanged(object? sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) => AyrintilariGoster();

        private void AyrintilariGoster()
        {
            _seciliMedya = gorunum.GetFocusedRow() is MedyaSatiri satir ? _medyaServisi.Getir(satir.Id) : null;

            Image? eskiResim = resimOnizleme.Image;
            resimOnizleme.Image = _seciliMedya is Fotograf ? ResimYukle(_seciliMedya.DosyaYolu) : null;
            eskiResim?.Dispose();

            lblOzet.Text = _seciliMedya == null ? "Listeden bir medya seçin." : OzetMetni(_seciliMedya);
            lstEtiketler.Items.Clear();
            if (_seciliMedya != null)
                foreach (string ad in _seciliMedya.Etiketler.Select(me => me.Etiket.Ad).Order())
                    lstEtiketler.Items.Add(ad);

            txtYeniEtiket.Enabled = btnEtiketEkle.Enabled = btnEtiketCikar.Enabled = _seciliMedya != null;
        }

        private static string OzetMetni(MedyaOgesi medya)
        {
            string metin = medya.BilgiOzeti();
            if (!string.IsNullOrWhiteSpace(medya.Aciklama)) metin += "\n\n" + medya.Aciklama;
            if (!File.Exists(medya.DosyaYolu)) metin += "\n\n⚠ Dosya eski yerinde bulunamadı.";
            return metin;
        }

        // Dosyayı belleğe alıp kapatır; böylece resim ekrandayken dosya kilitli kalmaz
        private static Image? ResimYukle(string yol)
        {
            try
            {
                using var bellek = new MemoryStream(File.ReadAllBytes(yol));
                using Image gecici = Image.FromStream(bellek);
                return new Bitmap(gecici);
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException
                                              or ArgumentException or OutOfMemoryException)
            {
                return null;   // dosya yok, bozuk ya da biçimi desteklenmiyor (.webp gibi)
            }
        }

        private void btnEtiketEkle_Click(object? sender, EventArgs e)
        {
            if (_seciliMedya == null) return;
            try
            {
                _medyaServisi.EtiketEkle(_seciliMedya.Id, txtYeniEtiket.Text);
                txtYeniEtiket.Text = string.Empty;
                EtiketFiltresiniDoldur();
                MedyalariListele();
            }
            catch (GecersizMedyaException hata)
            {
                Uyar(hata.Message);
            }
        }

        private void txtYeniEtiket_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnEtiketEkle_Click(sender, e);
        }

        private void btnEtiketCikar_Click(object? sender, EventArgs e)
        {
            if (_seciliMedya == null || lstEtiketler.SelectedItem is not string ad) return;
            _medyaServisi.EtiketCikar(_seciliMedya.Id, ad);
            MedyalariListele();
        }

        // ---------- Yapay Zeka sekmesi ----------

        private async void btnDogalAra_ItemClick(object? sender, ItemClickEventArgs e)
        {
            string? cumle = XtraInputBox.Show(this,
                "Ne arıyorsunuz? (örnek: bu ay eklediğim deniz fotoğrafları)", "Doğal Dille Ara", string.Empty);
            if (!string.IsNullOrWhiteSpace(cumle)) await DogalDilleAraAsync(cumle);
        }

        private async Task DogalDilleAraAsync(string cumle)
        {
            AramaKriteri? kriter = await YapayZekayaSorAsync(
                () => _yapayZeka.AramayiYorumlaAsync(cumle), "Doğal dille arama yapılamadı.");
            if (kriter == null) return;

            FiltreKutulariniSifirla();
            _yapayZekaKriteri = kriter;
            lblKriter.Caption = "Yapay zeka: " + KriterMetni(kriter);
            MedyalariListele();
        }

        private async void btnEtiketOner_ItemClick(object? sender, ItemClickEventArgs e) => await EtiketOnerAsync();

        private async Task EtiketOnerAsync()
        {
            if (_seciliMedya is not Fotograf fotograf)
            {
                Uyar("Önce listeden bir fotoğraf seçin.");
                return;
            }

            string? kucukKopya = KucukKopyaOlustur(fotograf.DosyaYolu);
            EtiketOnerisi? oneri = await YapayZekayaSorAsync(
                () => _yapayZeka.EtiketOnerAsync(kucukKopya ?? fotograf.DosyaYolu), "Etiket önerisi alınamadı.");
            if (kucukKopya != null) File.Delete(kucukKopya);

            if (oneri != null) OneriyiKaydet(fotograf.Id, oneri);
        }

        private async void btnBelgeOzeti_ItemClick(object? sender, ItemClickEventArgs e) => await BelgeyiOzetleAsync();

        private async Task BelgeyiOzetleAsync()
        {
            if (_seciliMedya is not Belge belge || !BelgeOkuyucu.OkunabilirMi(belge.DosyaYolu))
            {
                Uyar("Önce listeden .pdf, .docx ya da .txt uzantılı bir belge seçin.");
                return;
            }

            const int enFazla = YerelYapayZekaServisi.EnFazlaMetin;
            string metin = string.Empty;
            string? ozet = await YapayZekayaSorAsync(async () =>
            {
                // Büyük bir PDF'i okumak saniyeler sürebilir; arka planda yapılır ki pencere donmasın
                metin = await Task.Run(() => BelgeOkuyucu.MetinOku(belge.DosyaYolu, enFazla));
                return await _yapayZeka.OzetCikarAsync(metin);
            }, "Özet çıkarılamadı.");
            if (ozet == null) return;

            string not = metin.Length > enFazla ? "\n\nNot: Belge uzun olduğu için yalnızca baş kısmı özetlendi." : "";
            if (!Onayla($"{ozet}{not}\n\nBu özet belgenin açıklaması olarak kaydedilsin mi?")) return;

            try
            {
                AciklamayiKaydet(belge.Id, ozet);
            }
            catch (GecersizMedyaException hata)
            {
                Uyar(hata.Message);   // yanıt beklenirken belge silinmiş olabilir
            }
            MedyalariListele();
        }

        // Bütün yapay zeka isteklerinin ortak yolu: ilerlemeyi gösterir, hatayı mesaja çevirir.
        // await sayesinde yanıt beklenirken pencere donmaz. Yanıt alınamazsa null döner.
        private async Task<T?> YapayZekayaSorAsync<T>(Func<Task<T>> istek, string hataBasligi) where T : class
        {
            string oncekiYazi = lblKriter.Caption;
            BeklemeyiGoster(true);
            lblKriter.Caption = "Yapay zeka düşünüyor...";

            T? yanit = null;
            string? hataMesaji = null;
            try
            {
                yanit = await istek();
            }
            catch (Exception hata) when (hata is YapayZekaException or GecersizMedyaException)
            {
                hataMesaji = hata.Message;
            }
            finally
            {
                if (!IsDisposed)
                {
                    BeklemeyiGoster(false);
                    lblKriter.Caption = oncekiYazi;
                }
            }

            if (IsDisposed) return null;   // beklerken program kapatıldı
            if (hataMesaji != null) Uyar($"{hataBasligi}\n\n{hataMesaji}");
            return yanit;
        }

        // Yanıt beklenirken durum çubuğunda ilerleme gösterir, yapay zeka düğmelerini kapatır
        private void BeklemeyiGoster(bool bekleniyor)
        {
            btnDogalAra.Enabled = btnEtiketOner.Enabled = btnBelgeOzeti.Enabled = !bekleniyor;
            ilerleme.Visibility = bekleniyor ? BarItemVisibility.Always : BarItemVisibility.Never;
        }
        // Büyük fotoğrafı model dakikalarca inceliyor. En uzun kenarı 1024 piksel olan
        // geçici bir kopya gönderiyoruz; fotoğrafın aslına dokunulmaz.
        private static string? KucukKopyaOlustur(string yol)
        {
            const int EnUzunKenar = 1024;
            using Image? resim = ResimYukle(yol);
            if (resim == null || Math.Max(resim.Width, resim.Height) <= EnUzunKenar) return null;

            double oran = (double)EnUzunKenar / Math.Max(resim.Width, resim.Height);
            using var kucuk = new Bitmap(resim,
                Math.Max(1, (int)(resim.Width * oran)), Math.Max(1, (int)(resim.Height * oran)));
            string geciciYol = Path.Combine(Path.GetTempPath(), $"arsiv-{Guid.NewGuid():N}.jpg");
            kucuk.Save(geciciYol, System.Drawing.Imaging.ImageFormat.Jpeg);
            return geciciYol;
        }

        // Yapay zekanın önerdiği hiçbir şey kullanıcı onaylamadan kaydedilmez
        private void OneriyiKaydet(int medyaId, EtiketOnerisi oneri)
        {
            using var form = new EtiketOneriForm(oneri);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                foreach (string etiket in form.SecilenEtiketler)
                    _medyaServisi.EtiketEkle(medyaId, etiket, yapayZekaMi: true);

                if (form.SecilenAciklama != null) AciklamayiKaydet(medyaId, form.SecilenAciklama);
            }
            catch (GecersizMedyaException hata)
            {
                Uyar(hata.Message);   // yanıt beklenirken medya silinmiş olabilir
            }
            EtiketFiltresiniDoldur();
            MedyalariListele();
        }

        private void AciklamayiKaydet(int medyaId, string aciklama)
        {
            MedyaOgesi medya = _medyaServisi.Getir(medyaId);
            medya.Aciklama = aciklama;
            _medyaServisi.Guncelle(medya);
        }
        private static string KriterMetni(AramaKriteri kriter)
        {
            var parcalar = new List<string>();
            if (kriter.BaslikMetni != null) parcalar.Add($"başlık = {kriter.BaslikMetni}");
            if (kriter.Tur != null) parcalar.Add($"tür = {MedyaSatiri.TurAdi(kriter.Tur.Value)}");
            if (kriter.Etiketler.Count > 0) parcalar.Add($"etiket = {string.Join(", ", kriter.Etiketler)}");
            if (kriter.Baslangic != null) parcalar.Add($"başlangıç = {kriter.Baslangic:dd.MM.yyyy}");
            if (kriter.Bitis != null) parcalar.Add($"bitiş = {kriter.Bitis:dd.MM.yyyy}");
            return parcalar.Count == 0 ? "ölçüt bulunamadı, tüm medyalar" : string.Join(" | ", parcalar);
        }

        // ---------- Yardımcılar ----------

        private void Uyar(string mesaj)
            => XtraMessageBox.Show(this, mesaj, "Medya Arşivi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private bool Onayla(string soru)
            => XtraMessageBox.Show(this, soru, "Medya Arşivi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }
}
