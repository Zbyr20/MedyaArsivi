namespace Arsiv.UI
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnDosyaEkle = new DevExpress.XtraBars.BarButtonItem();
            btnSil = new DevExpress.XtraBars.BarButtonItem();
            btnYenile = new DevExpress.XtraBars.BarButtonItem();
            btnTemizle = new DevExpress.XtraBars.BarButtonItem();
            btnYeniKoleksiyon = new DevExpress.XtraBars.BarButtonItem();
            btnKoleksiyonSil = new DevExpress.XtraBars.BarButtonItem();
            btnDogalAra = new DevExpress.XtraBars.BarButtonItem();
            btnEtiketOner = new DevExpress.XtraBars.BarButtonItem();
            btnBelgeOzeti = new DevExpress.XtraBars.BarButtonItem();
            btnPdfRaporu = new DevExpress.XtraBars.BarButtonItem();
            grupRapor = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            tarihBaslangic = new DevExpress.XtraEditors.DateEdit();
            tarihBitis = new DevExpress.XtraEditors.DateEdit();
            lblSayi = new DevExpress.XtraBars.BarStaticItem();
            lblKriter = new DevExpress.XtraBars.BarStaticItem();
            ilerleme = new DevExpress.XtraBars.BarEditItem();
            ilerlemeCubugu = new DevExpress.XtraEditors.Repository.RepositoryItemMarqueeProgressBar();
            sayfaArsiv = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grupDosya = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grupGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            sayfaKoleksiyon = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grupKoleksiyon = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            sayfaYapayZeka = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grupYapayZeka = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            durumCubugu = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            grupKoleksiyonlar = new DevExpress.XtraEditors.GroupControl();
            lstKoleksiyonlar = new DevExpress.XtraEditors.ListBoxControl();
            ayiriciSol = new DevExpress.XtraEditors.SplitterControl();
            panelOrta = new DevExpress.XtraEditors.PanelControl();
            gridMedya = new DevExpress.XtraGrid.GridControl();
            gorunum = new DevExpress.XtraGrid.Views.Grid.GridView();
            kolBaslik = new DevExpress.XtraGrid.Columns.GridColumn();
            kolTur = new DevExpress.XtraGrid.Columns.GridColumn();
            kolBoyut = new DevExpress.XtraGrid.Columns.GridColumn();
            kolTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            kolKoleksiyon = new DevExpress.XtraGrid.Columns.GridColumn();
            kolEtiketler = new DevExpress.XtraGrid.Columns.GridColumn();
            panelFiltre = new DevExpress.XtraEditors.PanelControl();
            txtArama = new DevExpress.XtraEditors.TextEdit();
            cmbTur = new DevExpress.XtraEditors.ComboBoxEdit();
            cmbEtiket = new DevExpress.XtraEditors.ComboBoxEdit();
            ayiriciSag = new DevExpress.XtraEditors.SplitterControl();
            grupAyrinti = new DevExpress.XtraEditors.GroupControl();
            resimOnizleme = new DevExpress.XtraEditors.PictureEdit();
            lblOzet = new DevExpress.XtraEditors.LabelControl();
            lblEtiketler = new DevExpress.XtraEditors.LabelControl();
            lstEtiketler = new DevExpress.XtraEditors.ListBoxControl();
            panelEtiket = new DevExpress.XtraEditors.PanelControl();
            txtYeniEtiket = new DevExpress.XtraEditors.TextEdit();
            btnEtiketEkle = new DevExpress.XtraEditors.SimpleButton();
            btnEtiketCikar = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ilerlemeCubugu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grupKoleksiyonlar).BeginInit();
            grupKoleksiyonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lstKoleksiyonlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelOrta).BeginInit();
            panelOrta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridMedya).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gorunum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelFiltre).BeginInit();
            panelFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtArama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbEtiket.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tarihBaslangic.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tarihBitis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grupAyrinti).BeginInit();
            grupAyrinti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)resimOnizleme.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lstEtiketler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelEtiket).BeginInit();
            panelEtiket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtYeniEtiket.Properties).BeginInit();
            SuspendLayout();
            //
            // ribbon
            //
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, btnDosyaEkle, btnSil, btnYenile, btnTemizle, btnYeniKoleksiyon, btnKoleksiyonSil, btnDogalAra, lblSayi, lblKriter, ilerleme, btnEtiketOner, btnBelgeOzeti, btnPdfRaporu });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 14;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { sayfaArsiv, sayfaKoleksiyon, sayfaYapayZeka });
            ribbon.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { ilerlemeCubugu });
            ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.ShowToolbarCustomizeItem = false;
            ribbon.StatusBar = durumCubugu;
            ribbon.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            //
            // btnDosyaEkle
            //
            btnDosyaEkle.Caption = "Dosya Ekle";
            btnDosyaEkle.Id = 1;
            btnDosyaEkle.ImageOptions.ImageUri.Uri = "Add;Size32x32;Svg";
            btnDosyaEkle.Name = "btnDosyaEkle";
            btnDosyaEkle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnDosyaEkle.ItemClick += btnDosyaEkle_ItemClick;
            //
            // btnSil
            //
            btnSil.Caption = "Sil";
            btnSil.Id = 2;
            btnSil.ImageOptions.ImageUri.Uri = "Delete;Size32x32;Svg";
            btnSil.Name = "btnSil";
            btnSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSil.ItemClick += btnSil_ItemClick;
            //
            // btnYenile
            //
            btnYenile.Caption = "Yenile";
            btnYenile.Id = 3;
            btnYenile.ImageOptions.ImageUri.Uri = "Refresh;Size32x32;Svg";
            btnYenile.Name = "btnYenile";
            btnYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYenile.ItemClick += btnYenile_ItemClick;
            //
            // btnTemizle
            //
            btnTemizle.Caption = "Filtreyi Temizle";
            btnTemizle.Id = 4;
            btnTemizle.ImageOptions.ImageUri.Uri = "Clear;Size32x32;Svg";
            btnTemizle.Name = "btnTemizle";
            btnTemizle.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnTemizle.ItemClick += btnTemizle_ItemClick;
            //
            // btnYeniKoleksiyon
            //
            btnYeniKoleksiyon.Caption = "Yeni Koleksiyon";
            btnYeniKoleksiyon.Id = 5;
            btnYeniKoleksiyon.ImageOptions.ImageUri.Uri = "New;Size32x32;Svg";
            btnYeniKoleksiyon.Name = "btnYeniKoleksiyon";
            btnYeniKoleksiyon.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYeniKoleksiyon.ItemClick += btnYeniKoleksiyon_ItemClick;
            //
            // btnKoleksiyonSil
            //
            btnKoleksiyonSil.Caption = "Koleksiyonu Sil";
            btnKoleksiyonSil.Id = 6;
            btnKoleksiyonSil.ImageOptions.ImageUri.Uri = "Delete;Size32x32;Svg";
            btnKoleksiyonSil.Name = "btnKoleksiyonSil";
            btnKoleksiyonSil.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnKoleksiyonSil.ItemClick += btnKoleksiyonSil_ItemClick;
            //
            // btnDogalAra
            //
            btnDogalAra.Caption = "Doğal Dille Ara";
            btnDogalAra.Id = 7;
            btnDogalAra.ImageOptions.ImageUri.Uri = "Find;Size32x32;Svg";
            btnDogalAra.Name = "btnDogalAra";
            btnDogalAra.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnDogalAra.ItemClick += btnDogalAra_ItemClick;
            //
            // btnEtiketOner
            //
            btnEtiketOner.Caption = "Etiket Öner";
            btnEtiketOner.Id = 11;
            btnEtiketOner.ImageOptions.ImageUri.Uri = "Edit;Size32x32;Svg";
            btnEtiketOner.Name = "btnEtiketOner";
            btnEtiketOner.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnEtiketOner.ItemClick += btnEtiketOner_ItemClick;
            //
            // btnBelgeOzeti
            //
            btnBelgeOzeti.Caption = "Belge Özeti";
            btnBelgeOzeti.Id = 12;
            btnBelgeOzeti.ImageOptions.ImageUri.Uri = "Preview;Size32x32;Svg";
            btnBelgeOzeti.Name = "btnBelgeOzeti";
            btnBelgeOzeti.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnBelgeOzeti.ItemClick += btnBelgeOzeti_ItemClick;
            //
            // btnPdfRaporu
            //
            btnPdfRaporu.Caption = "PDF Raporu";
            btnPdfRaporu.Id = 13;
            btnPdfRaporu.ImageOptions.ImageUri.Uri = "ExportToPDF;Size32x32;Svg";
            btnPdfRaporu.Name = "btnPdfRaporu";
            btnPdfRaporu.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPdfRaporu.ItemClick += btnPdfRaporu_ItemClick;
            //
            // grupRapor
            //
            grupRapor.ItemLinks.Add(btnPdfRaporu);
            grupRapor.Name = "grupRapor";
            grupRapor.Text = "Rapor";
            //
            // lblSayi
            //
            lblSayi.Caption = "Medya sayısı: 0";
            lblSayi.Id = 8;
            lblSayi.Name = "lblSayi";
            //
            // lblKriter
            //
            lblKriter.Id = 9;
            lblKriter.Name = "lblKriter";
            //
            // ilerleme
            //
            ilerleme.Edit = ilerlemeCubugu;
            ilerleme.EditWidth = 140;
            ilerleme.Id = 10;
            ilerleme.Name = "ilerleme";
            ilerleme.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            //
            // ilerlemeCubugu
            //
            ilerlemeCubugu.Name = "ilerlemeCubugu";
            //
            // sayfaArsiv
            //
            sayfaArsiv.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grupDosya, grupGorunum, grupRapor });
            sayfaArsiv.Name = "sayfaArsiv";
            sayfaArsiv.Text = "Arşiv";
            //
            // grupDosya
            //
            grupDosya.ItemLinks.Add(btnDosyaEkle);
            grupDosya.ItemLinks.Add(btnSil);
            grupDosya.Name = "grupDosya";
            grupDosya.Text = "Medya";
            //
            // grupGorunum
            //
            grupGorunum.ItemLinks.Add(btnYenile);
            grupGorunum.ItemLinks.Add(btnTemizle);
            grupGorunum.Name = "grupGorunum";
            grupGorunum.Text = "Liste";
            //
            // sayfaKoleksiyon
            //
            sayfaKoleksiyon.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grupKoleksiyon });
            sayfaKoleksiyon.Name = "sayfaKoleksiyon";
            sayfaKoleksiyon.Text = "Koleksiyon";
            //
            // grupKoleksiyon
            //
            grupKoleksiyon.ItemLinks.Add(btnYeniKoleksiyon);
            grupKoleksiyon.ItemLinks.Add(btnKoleksiyonSil);
            grupKoleksiyon.Name = "grupKoleksiyon";
            grupKoleksiyon.Text = "Koleksiyonlar";
            //
            // sayfaYapayZeka
            //
            sayfaYapayZeka.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grupYapayZeka });
            sayfaYapayZeka.Name = "sayfaYapayZeka";
            sayfaYapayZeka.Text = "Yapay Zeka";
            //
            // grupYapayZeka
            //
            grupYapayZeka.ItemLinks.Add(btnDogalAra);
            grupYapayZeka.ItemLinks.Add(btnEtiketOner);
            grupYapayZeka.ItemLinks.Add(btnBelgeOzeti);
            grupYapayZeka.Name = "grupYapayZeka";
            grupYapayZeka.Text = "Yapay Zeka";
            //
            // durumCubugu
            //
            durumCubugu.ItemLinks.Add(lblSayi);
            durumCubugu.ItemLinks.Add(ilerleme);
            durumCubugu.ItemLinks.Add(lblKriter);
            durumCubugu.Name = "durumCubugu";
            durumCubugu.Ribbon = ribbon;
            //
            // grupKoleksiyonlar
            //
            grupKoleksiyonlar.Controls.Add(lstKoleksiyonlar);
            grupKoleksiyonlar.Dock = DockStyle.Left;
            grupKoleksiyonlar.Name = "grupKoleksiyonlar";
            grupKoleksiyonlar.Size = new Size(210, 500);
            grupKoleksiyonlar.TabIndex = 0;
            grupKoleksiyonlar.Text = "Koleksiyonlar";
            //
            // lstKoleksiyonlar
            //
            lstKoleksiyonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            lstKoleksiyonlar.Dock = DockStyle.Fill;
            lstKoleksiyonlar.Name = "lstKoleksiyonlar";
            lstKoleksiyonlar.TabIndex = 0;
            lstKoleksiyonlar.SelectedIndexChanged += lstKoleksiyonlar_SelectedIndexChanged;
            //
            // ayiriciSol
            //
            ayiriciSol.Dock = DockStyle.Left;
            ayiriciSol.Name = "ayiriciSol";
            ayiriciSol.TabStop = false;
            //
            // panelOrta
            //
            panelOrta.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            panelOrta.Controls.Add(gridMedya);
            panelOrta.Controls.Add(panelFiltre);
            panelOrta.Dock = DockStyle.Fill;
            panelOrta.Name = "panelOrta";
            panelOrta.TabIndex = 1;
            //
            // gridMedya
            //
            gridMedya.Dock = DockStyle.Fill;
            gridMedya.MainView = gorunum;
            gridMedya.Name = "gridMedya";
            gridMedya.TabIndex = 1;
            gridMedya.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gorunum });
            //
            // gorunum
            //
            gorunum.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { kolBaslik, kolTur, kolBoyut, kolTarih, kolKoleksiyon, kolEtiketler });
            gorunum.GridControl = gridMedya;
            gorunum.Name = "gorunum";
            gorunum.OptionsBehavior.Editable = false;
            gorunum.OptionsMenu.EnableColumnMenu = false;
            gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
            gorunum.OptionsSelection.MultiSelect = true;
            gorunum.OptionsView.ShowGroupPanel = false;
            gorunum.OptionsView.ShowIndicator = false;
            gorunum.FocusedRowChanged += gorunum_FocusedRowChanged;
            gorunum.RowClick += gorunum_RowClick;
            //
            // kolBaslik
            //
            kolBaslik.Caption = "Başlık";
            kolBaslik.FieldName = "Baslik";
            kolBaslik.Name = "kolBaslik";
            kolBaslik.Visible = true;
            kolBaslik.VisibleIndex = 0;
            kolBaslik.Width = 200;
            //
            // kolTur
            //
            kolTur.Caption = "Tür";
            kolTur.FieldName = "Tur";
            kolTur.Name = "kolTur";
            kolTur.Visible = true;
            kolTur.VisibleIndex = 1;
            kolTur.Width = 80;
            //
            // kolBoyut
            //
            kolBoyut.Caption = "Boyut";
            kolBoyut.FieldName = "Boyut";
            kolBoyut.Name = "kolBoyut";
            kolBoyut.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            kolBoyut.Visible = true;
            kolBoyut.VisibleIndex = 2;
            kolBoyut.Width = 75;
            //
            // kolTarih
            //
            kolTarih.Caption = "Eklenme Tarihi";
            kolTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            kolTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            kolTarih.FieldName = "EklenmeTarihi";
            kolTarih.Name = "kolTarih";
            kolTarih.Visible = true;
            kolTarih.VisibleIndex = 3;
            kolTarih.Width = 130;
            //
            // kolKoleksiyon
            //
            kolKoleksiyon.Caption = "Koleksiyon";
            kolKoleksiyon.FieldName = "Koleksiyon";
            kolKoleksiyon.Name = "kolKoleksiyon";
            kolKoleksiyon.Visible = true;
            kolKoleksiyon.VisibleIndex = 4;
            kolKoleksiyon.Width = 110;
            //
            // kolEtiketler
            //
            kolEtiketler.Caption = "Etiketler";
            kolEtiketler.FieldName = "Etiketler";
            kolEtiketler.Name = "kolEtiketler";
            kolEtiketler.Visible = true;
            kolEtiketler.VisibleIndex = 5;
            kolEtiketler.Width = 150;
            //
            // panelFiltre
            //
            panelFiltre.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            panelFiltre.Controls.Add(txtArama);
            panelFiltre.Controls.Add(cmbTur);
            panelFiltre.Controls.Add(cmbEtiket);
            panelFiltre.Controls.Add(lblTarih);
            panelFiltre.Controls.Add(tarihBaslangic);
            panelFiltre.Controls.Add(tarihBitis);
            panelFiltre.Dock = DockStyle.Top;
            panelFiltre.Name = "panelFiltre";
            panelFiltre.Size = new Size(700, 84);
            panelFiltre.TabIndex = 0;
            //
            // txtArama
            //
            txtArama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtArama.Location = new Point(6, 10);
            txtArama.Name = "txtArama";
            txtArama.Properties.NullValuePrompt = "Başlıkta ara...";
            txtArama.Size = new Size(368, 28);
            txtArama.TabIndex = 0;
            txtArama.EditValueChanged += Filtre_Degisti;
            //
            // cmbTur
            //
            cmbTur.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbTur.Location = new Point(382, 10);
            cmbTur.Name = "cmbTur";
            cmbTur.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbTur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbTur.Size = new Size(140, 28);
            cmbTur.TabIndex = 1;
            cmbTur.SelectedIndexChanged += Filtre_Degisti;
            //
            // cmbEtiket
            //
            cmbEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbEtiket.Location = new Point(530, 10);
            cmbEtiket.Name = "cmbEtiket";
            cmbEtiket.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbEtiket.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbEtiket.Size = new Size(164, 28);
            cmbEtiket.TabIndex = 2;
            cmbEtiket.SelectedIndexChanged += Filtre_Degisti;
            //
            // lblTarih
            //
            lblTarih.Location = new Point(8, 51);
            lblTarih.Name = "lblTarih";
            lblTarih.Text = "Eklenme tarihi:";
            //
            // tarihBaslangic
            //
            tarihBaslangic.EditValue = null;
            tarihBaslangic.Location = new Point(110, 46);
            tarihBaslangic.Name = "tarihBaslangic";
            tarihBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            tarihBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            tarihBaslangic.Properties.NullValuePrompt = "Başlangıç";
            tarihBaslangic.Size = new Size(140, 28);
            tarihBaslangic.TabIndex = 3;
            tarihBaslangic.EditValueChanged += Filtre_Degisti;
            //
            // tarihBitis
            //
            tarihBitis.EditValue = null;
            tarihBitis.Location = new Point(258, 46);
            tarihBitis.Name = "tarihBitis";
            tarihBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            tarihBitis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            tarihBitis.Properties.NullValuePrompt = "Bitiş";
            tarihBitis.Size = new Size(140, 28);
            tarihBitis.TabIndex = 4;
            tarihBitis.EditValueChanged += Filtre_Degisti;
            //
            // ayiriciSag
            //
            ayiriciSag.Dock = DockStyle.Right;
            ayiriciSag.Name = "ayiriciSag";
            ayiriciSag.TabStop = false;
            //
            // grupAyrinti
            //
            grupAyrinti.Controls.Add(lstEtiketler);
            grupAyrinti.Controls.Add(lblEtiketler);
            grupAyrinti.Controls.Add(lblOzet);
            grupAyrinti.Controls.Add(resimOnizleme);
            grupAyrinti.Controls.Add(panelEtiket);
            grupAyrinti.Dock = DockStyle.Right;
            grupAyrinti.Name = "grupAyrinti";
            grupAyrinti.Size = new Size(320, 500);
            grupAyrinti.TabIndex = 2;
            grupAyrinti.Text = "Ayrıntılar";
            //
            // resimOnizleme
            //
            resimOnizleme.Dock = DockStyle.Top;
            resimOnizleme.Name = "resimOnizleme";
            resimOnizleme.Properties.NullText = "Önizleme yok";
            resimOnizleme.Properties.ShowMenu = false;
            resimOnizleme.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            resimOnizleme.Size = new Size(316, 210);
            resimOnizleme.TabStop = false;
            //
            // lblOzet
            //
            lblOzet.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblOzet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            lblOzet.Dock = DockStyle.Top;
            lblOzet.Name = "lblOzet";
            lblOzet.Padding = new Padding(8);
            lblOzet.Text = "Listeden bir medya seçin.";
            //
            // lblEtiketler
            //
            lblEtiketler.Appearance.FontStyleDelta = FontStyle.Bold;
            lblEtiketler.Appearance.Options.UseFont = true;
            lblEtiketler.Dock = DockStyle.Top;
            lblEtiketler.Name = "lblEtiketler";
            lblEtiketler.Padding = new Padding(8, 8, 8, 4);
            lblEtiketler.Text = "Etiketler";
            //
            // lstEtiketler
            //
            lstEtiketler.Dock = DockStyle.Fill;
            lstEtiketler.Name = "lstEtiketler";
            lstEtiketler.TabIndex = 0;
            //
            // panelEtiket
            //
            panelEtiket.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            panelEtiket.Controls.Add(txtYeniEtiket);
            panelEtiket.Controls.Add(btnEtiketEkle);
            panelEtiket.Controls.Add(btnEtiketCikar);
            panelEtiket.Dock = DockStyle.Bottom;
            panelEtiket.Name = "panelEtiket";
            panelEtiket.Size = new Size(316, 48);
            panelEtiket.TabIndex = 1;
            //
            // txtYeniEtiket
            //
            txtYeniEtiket.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtYeniEtiket.Location = new Point(6, 10);
            txtYeniEtiket.Name = "txtYeniEtiket";
            txtYeniEtiket.Properties.MaxLength = 50;
            txtYeniEtiket.Properties.NullValuePrompt = "Yeni etiket...";
            txtYeniEtiket.Size = new Size(144, 28);
            txtYeniEtiket.TabIndex = 0;
            txtYeniEtiket.KeyDown += txtYeniEtiket_KeyDown;
            //
            // btnEtiketEkle
            //
            btnEtiketEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEtiketEkle.Location = new Point(156, 9);
            btnEtiketEkle.Name = "btnEtiketEkle";
            btnEtiketEkle.Size = new Size(74, 30);
            btnEtiketEkle.TabIndex = 1;
            btnEtiketEkle.Text = "Ekle";
            btnEtiketEkle.Click += btnEtiketEkle_Click;
            //
            // btnEtiketCikar
            //
            btnEtiketCikar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEtiketCikar.Location = new Point(236, 9);
            btnEtiketCikar.Name = "btnEtiketCikar";
            btnEtiketCikar.Size = new Size(74, 30);
            btnEtiketCikar.TabIndex = 2;
            btnEtiketCikar.Text = "Çıkar";
            btnEtiketCikar.Click += btnEtiketCikar_Click;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1280, 760);
            Controls.Add(panelOrta);
            Controls.Add(ayiriciSag);
            Controls.Add(grupAyrinti);
            Controls.Add(ayiriciSol);
            Controls.Add(grupKoleksiyonlar);
            Controls.Add(durumCubugu);
            Controls.Add(ribbon);
            MinimumSize = new Size(1000, 640);
            Name = "AnaForm";
            Ribbon = ribbon;
            StartPosition = FormStartPosition.CenterScreen;
            StatusBar = durumCubugu;
            Text = "Medya Arşivi";
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)ilerlemeCubugu).EndInit();
            ((System.ComponentModel.ISupportInitialize)grupKoleksiyonlar).EndInit();
            grupKoleksiyonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lstKoleksiyonlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelOrta).EndInit();
            panelOrta.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridMedya).EndInit();
            ((System.ComponentModel.ISupportInitialize)gorunum).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelFiltre).EndInit();
            panelFiltre.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtArama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbEtiket.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)tarihBaslangic.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)tarihBitis.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grupAyrinti).EndInit();
            grupAyrinti.ResumeLayout(false);
            grupAyrinti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)resimOnizleme.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lstEtiketler).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelEtiket).EndInit();
            panelEtiket.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtYeniEtiket.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.BarButtonItem btnDosyaEkle;
        private DevExpress.XtraBars.BarButtonItem btnSil;
        private DevExpress.XtraBars.BarButtonItem btnYenile;
        private DevExpress.XtraBars.BarButtonItem btnTemizle;
        private DevExpress.XtraBars.BarButtonItem btnYeniKoleksiyon;
        private DevExpress.XtraBars.BarButtonItem btnKoleksiyonSil;
        private DevExpress.XtraBars.BarButtonItem btnDogalAra;
        private DevExpress.XtraBars.BarButtonItem btnEtiketOner;
        private DevExpress.XtraBars.BarButtonItem btnBelgeOzeti;
        private DevExpress.XtraBars.BarButtonItem btnPdfRaporu;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupRapor;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.DateEdit tarihBaslangic;
        private DevExpress.XtraEditors.DateEdit tarihBitis;
        private DevExpress.XtraBars.BarStaticItem lblSayi;
        private DevExpress.XtraBars.BarStaticItem lblKriter;
        private DevExpress.XtraBars.BarEditItem ilerleme;
        private DevExpress.XtraEditors.Repository.RepositoryItemMarqueeProgressBar ilerlemeCubugu;
        private DevExpress.XtraBars.Ribbon.RibbonPage sayfaArsiv;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupDosya;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupGorunum;
        private DevExpress.XtraBars.Ribbon.RibbonPage sayfaKoleksiyon;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupKoleksiyon;
        private DevExpress.XtraBars.Ribbon.RibbonPage sayfaYapayZeka;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupYapayZeka;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar durumCubugu;
        private DevExpress.XtraEditors.GroupControl grupKoleksiyonlar;
        private DevExpress.XtraEditors.ListBoxControl lstKoleksiyonlar;
        private DevExpress.XtraEditors.SplitterControl ayiriciSol;
        private DevExpress.XtraEditors.PanelControl panelOrta;
        private DevExpress.XtraGrid.GridControl gridMedya;
        private DevExpress.XtraGrid.Views.Grid.GridView gorunum;
        private DevExpress.XtraGrid.Columns.GridColumn kolBaslik;
        private DevExpress.XtraGrid.Columns.GridColumn kolTur;
        private DevExpress.XtraGrid.Columns.GridColumn kolBoyut;
        private DevExpress.XtraGrid.Columns.GridColumn kolTarih;
        private DevExpress.XtraGrid.Columns.GridColumn kolKoleksiyon;
        private DevExpress.XtraGrid.Columns.GridColumn kolEtiketler;
        private DevExpress.XtraEditors.PanelControl panelFiltre;
        private DevExpress.XtraEditors.TextEdit txtArama;
        private DevExpress.XtraEditors.ComboBoxEdit cmbTur;
        private DevExpress.XtraEditors.ComboBoxEdit cmbEtiket;
        private DevExpress.XtraEditors.SplitterControl ayiriciSag;
        private DevExpress.XtraEditors.GroupControl grupAyrinti;
        private DevExpress.XtraEditors.PictureEdit resimOnizleme;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraEditors.LabelControl lblEtiketler;
        private DevExpress.XtraEditors.ListBoxControl lstEtiketler;
        private DevExpress.XtraEditors.PanelControl panelEtiket;
        private DevExpress.XtraEditors.TextEdit txtYeniEtiket;
        private DevExpress.XtraEditors.SimpleButton btnEtiketEkle;
        private DevExpress.XtraEditors.SimpleButton btnEtiketCikar;
    }
}
