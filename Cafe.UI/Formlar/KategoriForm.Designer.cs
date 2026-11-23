namespace Cafe.UI.Formlar;

partial class KategoriForm
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).BeginInit();
        panelDuzenle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        SuspendLayout();
        //
        // panelDuzenle
        //
        panelDuzenle.Controls.Add(chkAktif);
        panelDuzenle.Controls.Add(txtAd);
        panelDuzenle.Controls.Add(lblAd);
        //
        // lblAd
        //
        lblAd.Location = new Point(16, 20);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(68, 15);
        lblAd.TabIndex = 0;
        lblAd.Text = "Kategori adı";
        //
        // txtAd
        //
        txtAd.Location = new Point(16, 42);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 100;
        txtAd.Size = new Size(285, 22);
        txtAd.TabIndex = 1;
        //
        // chkAktif
        //
        chkAktif.Location = new Point(16, 78);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif";
        chkAktif.Size = new Size(100, 20);
        chkAktif.TabIndex = 2;
        //
        // KategoriForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Name = "KategoriForm";
        Text = "Kategoriler";
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).EndInit();
        panelDuzenle.ResumeLayout(false);
        panelDuzenle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
}
