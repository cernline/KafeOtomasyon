namespace Cafe.UI.Formlar;

partial class MusteriForm
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblTelefon = new DevExpress.XtraEditors.LabelControl();
        txtTelefon = new DevExpress.XtraEditors.TextEdit();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        lblOzet = new DevExpress.XtraEditors.LabelControl();
        groupSiparisler = new DevExpress.XtraEditors.GroupControl();
        gridSiparisler = new DevExpress.XtraGrid.GridControl();
        gridViewSiparisler = new DevExpress.XtraGrid.Views.Grid.GridView();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).BeginInit();
        panelDuzenle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)groupSiparisler).BeginInit();
        groupSiparisler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSiparisler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridViewSiparisler).BeginInit();
        SuspendLayout();
        //
        // panelDuzenle
        //
        panelDuzenle.Controls.Add(groupSiparisler);
        panelDuzenle.Controls.Add(lblOzet);
        panelDuzenle.Controls.Add(chkAktif);
        panelDuzenle.Controls.Add(txtTelefon);
        panelDuzenle.Controls.Add(lblTelefon);
        panelDuzenle.Controls.Add(txtAd);
        panelDuzenle.Controls.Add(lblAd);
        panelDuzenle.Size = new Size(430, 552);
        //
        // lblAd
        //
        lblAd.Location = new Point(16, 20);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(70, 15);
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
        // lblTelefon
        //
        lblTelefon.Location = new Point(16, 78);
        lblTelefon.Name = "lblTelefon";
        lblTelefon.Size = new Size(140, 15);
        lblTelefon.TabIndex = 2;
        lblTelefon.Text = "Telefon (isteğe bağlı)";
        //
        // txtTelefon
        //
        txtTelefon.Location = new Point(16, 100);
        txtTelefon.Name = "txtTelefon";
        txtTelefon.Properties.MaxLength = 20;
        txtTelefon.Size = new Size(180, 22);
        txtTelefon.TabIndex = 3;
        //
        // chkAktif
        //
        chkAktif.Location = new Point(16, 138);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif";
        chkAktif.Size = new Size(100, 20);
        chkAktif.TabIndex = 4;
        //
        // lblOzet
        //
        lblOzet.Location = new Point(16, 172);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(120, 15);
        lblOzet.TabIndex = 5;
        lblOzet.Text = "Müşteri seçilmedi.";
        //
        // groupSiparisler
        //
        groupSiparisler.Controls.Add(gridSiparisler);
        groupSiparisler.Location = new Point(12, 198);
        groupSiparisler.Name = "groupSiparisler";
        groupSiparisler.Size = new Size(404, 342);
        groupSiparisler.TabIndex = 6;
        groupSiparisler.Text = "Geçmiş Siparişler";
        //
        // gridSiparisler
        //
        gridSiparisler.Dock = DockStyle.Fill;
        gridSiparisler.MainView = gridViewSiparisler;
        gridSiparisler.Name = "gridSiparisler";
        gridSiparisler.TabIndex = 0;
        gridSiparisler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewSiparisler });
        //
        // gridViewSiparisler
        //
        gridViewSiparisler.GridControl = gridSiparisler;
        gridViewSiparisler.Name = "gridViewSiparisler";
        gridViewSiparisler.OptionsBehavior.Editable = false;
        gridViewSiparisler.OptionsView.ShowGroupPanel = false;
        //
        // MusteriForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 600);
        Name = "MusteriForm";
        Text = "Müşteriler";
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).EndInit();
        panelDuzenle.ResumeLayout(false);
        panelDuzenle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridSiparisler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridViewSiparisler).EndInit();
        ((System.ComponentModel.ISupportInitialize)groupSiparisler).EndInit();
        groupSiparisler.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblTelefon;
    private DevExpress.XtraEditors.TextEdit txtTelefon;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
    private DevExpress.XtraEditors.LabelControl lblOzet;
    private DevExpress.XtraEditors.GroupControl groupSiparisler;
    private DevExpress.XtraGrid.GridControl gridSiparisler;
    private DevExpress.XtraGrid.Views.Grid.GridView gridViewSiparisler;
}
