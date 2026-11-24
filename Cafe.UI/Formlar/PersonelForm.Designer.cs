namespace Cafe.UI.Formlar;

partial class PersonelForm
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblRol = new DevExpress.XtraEditors.LabelControl();
        cmbRol = new DevExpress.XtraEditors.ComboBoxEdit();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).BeginInit();
        panelDuzenle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbRol.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        SuspendLayout();
        //
        // panelDuzenle
        //
        panelDuzenle.Controls.Add(chkAktif);
        panelDuzenle.Controls.Add(cmbRol);
        panelDuzenle.Controls.Add(lblRol);
        panelDuzenle.Controls.Add(txtAd);
        panelDuzenle.Controls.Add(lblAd);
        //
        // lblAd
        //
        lblAd.Location = new Point(16, 20);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(55, 15);
        lblAd.TabIndex = 0;
        lblAd.Text = "Ad Soyad";
        //
        // txtAd
        //
        txtAd.Location = new Point(16, 42);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 100;
        txtAd.Size = new Size(285, 22);
        txtAd.TabIndex = 1;
        //
        // lblRol
        //
        lblRol.Location = new Point(16, 78);
        lblRol.Name = "lblRol";
        lblRol.Size = new Size(34, 15);
        lblRol.TabIndex = 2;
        lblRol.Text = "Görevi";
        //
        // cmbRol
        //
        cmbRol.Location = new Point(16, 100);
        cmbRol.Name = "cmbRol";
        cmbRol.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbRol.Properties.Items.AddRange(new object[] { "Garson", "Kasiyer", "Barista", "Mutfak", "Müdür" });
        cmbRol.Size = new Size(180, 22);
        cmbRol.TabIndex = 3;
        //
        // chkAktif
        //
        chkAktif.Location = new Point(16, 138);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif";
        chkAktif.Size = new Size(100, 20);
        chkAktif.TabIndex = 4;
        //
        // PersonelForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Name = "PersonelForm";
        Text = "Personel";
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).EndInit();
        panelDuzenle.ResumeLayout(false);
        panelDuzenle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbRol.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblRol;
    private DevExpress.XtraEditors.ComboBoxEdit cmbRol;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
}
