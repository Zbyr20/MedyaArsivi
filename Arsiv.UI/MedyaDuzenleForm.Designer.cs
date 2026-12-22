namespace Arsiv.UI
{
    partial class MedyaDuzenleForm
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
            lblBaslik = new DevExpress.XtraEditors.LabelControl();
            txtBaslik = new DevExpress.XtraEditors.TextEdit();
            lblAciklama = new DevExpress.XtraEditors.LabelControl();
            memoAciklama = new DevExpress.XtraEditors.MemoEdit();
            lblKoleksiyon = new DevExpress.XtraEditors.LabelControl();
            lookKoleksiyon = new DevExpress.XtraEditors.LookUpEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lookKoleksiyon.Properties).BeginInit();
            SuspendLayout();
            //
            // lblBaslik
            //
            lblBaslik.Location = new Point(20, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Başlık";
            //
            // txtBaslik
            //
            txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBaslik.Location = new Point(20, 42);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Properties.MaxLength = 200;
            txtBaslik.Size = new Size(420, 28);
            txtBaslik.TabIndex = 0;
            //
            // lblAciklama
            //
            lblAciklama.Location = new Point(20, 86);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Text = "Açıklama";
            //
            // memoAciklama
            //
            memoAciklama.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            memoAciklama.Location = new Point(20, 108);
            memoAciklama.Name = "memoAciklama";
            memoAciklama.Size = new Size(420, 110);
            memoAciklama.TabIndex = 1;
            //
            // lblKoleksiyon
            //
            lblKoleksiyon.Location = new Point(20, 234);
            lblKoleksiyon.Name = "lblKoleksiyon";
            lblKoleksiyon.Text = "Koleksiyon";
            //
            // lookKoleksiyon
            //
            lookKoleksiyon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lookKoleksiyon.Location = new Point(20, 256);
            lookKoleksiyon.Name = "lookKoleksiyon";
            lookKoleksiyon.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Clear) });
            lookKoleksiyon.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Koleksiyon") });
            lookKoleksiyon.Properties.DisplayMember = "Ad";
            lookKoleksiyon.Properties.NullText = "(Koleksiyon yok)";
            lookKoleksiyon.Properties.ShowFooter = false;
            lookKoleksiyon.Properties.ShowHeader = false;
            lookKoleksiyon.Properties.ValueMember = "Id";
            lookKoleksiyon.Size = new Size(420, 28);
            lookKoleksiyon.TabIndex = 2;
            lookKoleksiyon.ButtonClick += lookKoleksiyon_ButtonClick;
            //
            // btnKaydet
            //
            btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnKaydet.Location = new Point(224, 312);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(104, 34);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(336, 312);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(104, 34);
            btnIptal.TabIndex = 4;
            btnIptal.Text = "İptal";
            //
            // MedyaDuzenleForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 364);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblAciklama);
            Controls.Add(memoAciklama);
            Controls.Add(lblKoleksiyon);
            Controls.Add(lookKoleksiyon);
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MedyaDuzenleForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Medyayı Düzenle";
            ((System.ComponentModel.ISupportInitialize)txtBaslik.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lookKoleksiyon.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.TextEdit txtBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.MemoEdit memoAciklama;
        private DevExpress.XtraEditors.LabelControl lblKoleksiyon;
        private DevExpress.XtraEditors.LookUpEdit lookKoleksiyon;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
