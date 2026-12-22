namespace Arsiv.UI
{
    partial class EtiketOneriForm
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
            lblOneriler = new DevExpress.XtraEditors.LabelControl();
            lstOneriler = new DevExpress.XtraEditors.CheckedListBoxControl();
            chkAciklama = new DevExpress.XtraEditors.CheckEdit();
            memoAciklama = new DevExpress.XtraEditors.MemoEdit();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)lstOneriler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkAciklama.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).BeginInit();
            SuspendLayout();
            //
            // lblOneriler
            //
            lblOneriler.Location = new Point(20, 20);
            lblOneriler.Name = "lblOneriler";
            lblOneriler.Text = "Eklenecek etiketleri seçin";
            //
            // lstOneriler
            //
            lstOneriler.CheckOnClick = true;
            lstOneriler.Location = new Point(20, 42);
            lstOneriler.Name = "lstOneriler";
            lstOneriler.Size = new Size(420, 160);
            lstOneriler.TabIndex = 0;
            //
            // chkAciklama
            //
            chkAciklama.Location = new Point(18, 214);
            chkAciklama.Name = "chkAciklama";
            chkAciklama.Properties.Caption = "Bu açıklamayı da kaydet";
            chkAciklama.Size = new Size(420, 24);
            chkAciklama.TabIndex = 1;
            //
            // memoAciklama
            //
            memoAciklama.Location = new Point(20, 242);
            memoAciklama.Name = "memoAciklama";
            memoAciklama.Size = new Size(420, 70);
            memoAciklama.TabIndex = 2;
            //
            // btnKaydet
            //
            btnKaydet.DialogResult = DialogResult.OK;
            btnKaydet.Location = new Point(224, 330);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(104, 34);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "Kaydet";
            //
            // btnIptal
            //
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(336, 330);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(104, 34);
            btnIptal.TabIndex = 4;
            btnIptal.Text = "İptal";
            //
            // EtiketOneriForm
            //
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnIptal;
            ClientSize = new Size(460, 382);
            Controls.Add(lblOneriler);
            Controls.Add(lstOneriler);
            Controls.Add(chkAciklama);
            Controls.Add(memoAciklama);
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EtiketOneriForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yapay Zeka Önerileri";
            ((System.ComponentModel.ISupportInitialize)lstOneriler).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkAciklama.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoAciklama.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DevExpress.XtraEditors.LabelControl lblOneriler;
        private DevExpress.XtraEditors.CheckedListBoxControl lstOneriler;
        private DevExpress.XtraEditors.CheckEdit chkAciklama;
        private DevExpress.XtraEditors.MemoEdit memoAciklama;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
