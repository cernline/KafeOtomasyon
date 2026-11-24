namespace Cafe.UI.Formlar;

partial class UrunForm
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblTip = new DevExpress.XtraEditors.LabelControl();
        cmbTip = new DevExpress.XtraEditors.ComboBoxEdit();
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblKategori = new DevExpress.XtraEditors.LabelControl();
        lookUpKategori = new DevExpress.XtraEditors.LookUpEdit();
        lblFiyat = new DevExpress.XtraEditors.LabelControl();
        spinFiyat = new DevExpress.XtraEditors.SpinEdit();
        lblSure = new DevExpress.XtraEditors.LabelControl();
        spinSure = new DevExpress.XtraEditors.SpinEdit();
        lblAlerjen = new DevExpress.XtraEditors.LabelControl();
        chkAlerjen = new DevExpress.XtraEditors.CheckedComboBoxEdit();
        lblBoy = new DevExpress.XtraEditors.LabelControl();
        cmbBoy = new DevExpress.XtraEditors.ComboBoxEdit();
        chkSicak = new DevExpress.XtraEditors.CheckEdit();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        groupRecete = new DevExpress.XtraEditors.GroupControl();
        gridRecete = new DevExpress.XtraGrid.GridControl();
        gridViewRecete = new DevExpress.XtraGrid.Views.Grid.GridView();
        panelRecete = new DevExpress.XtraEditors.PanelControl();
        lookUpMalzeme = new DevExpress.XtraEditors.LookUpEdit();
        spinMiktar = new DevExpress.XtraEditors.SpinEdit();
        btnReceteEkle = new DevExpress.XtraEditors.SimpleButton();
        btnReceteCikar = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).BeginInit();
        panelDuzenle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cmbTip.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lookUpKategori.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinFiyat.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinSure.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAlerjen.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbBoy.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkSicak.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)groupRecete).BeginInit();
        groupRecete.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRecete).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridViewRecete).BeginInit();
        ((System.ComponentModel.ISupportInitialize)panelRecete).BeginInit();
        panelRecete.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)lookUpMalzeme.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinMiktar.Properties).BeginInit();
        SuspendLayout();
        //
        // panelDuzenle
        //
        panelDuzenle.Controls.Add(groupRecete);
        panelDuzenle.Controls.Add(chkAktif);
        panelDuzenle.Controls.Add(chkSicak);
        panelDuzenle.Controls.Add(cmbBoy);
        panelDuzenle.Controls.Add(lblBoy);
        panelDuzenle.Controls.Add(chkAlerjen);
        panelDuzenle.Controls.Add(lblAlerjen);
        panelDuzenle.Controls.Add(spinSure);
        panelDuzenle.Controls.Add(lblSure);
        panelDuzenle.Controls.Add(spinFiyat);
        panelDuzenle.Controls.Add(lblFiyat);
        panelDuzenle.Controls.Add(lookUpKategori);
        panelDuzenle.Controls.Add(lblKategori);
        panelDuzenle.Controls.Add(txtAd);
        panelDuzenle.Controls.Add(lblAd);
        panelDuzenle.Controls.Add(cmbTip);
        panelDuzenle.Controls.Add(lblTip);
        panelDuzenle.Size = new Size(430, 612);
        //
        // lblTip
        //
        lblTip.Location = new Point(16, 20);
        lblTip.Name = "lblTip";
        lblTip.Size = new Size(60, 15);
        lblTip.TabIndex = 0;
        lblTip.Text = "Ürün türü";
        //
        // cmbTip
        //
        cmbTip.Location = new Point(16, 42);
        cmbTip.Name = "cmbTip";
        cmbTip.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbTip.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbTip.Size = new Size(190, 22);
        cmbTip.TabIndex = 1;
        cmbTip.SelectedIndexChanged += cmbTip_SelectedIndexChanged;
        //
        // lblAd
        //
        lblAd.Location = new Point(16, 78);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(50, 15);
        lblAd.TabIndex = 2;
        lblAd.Text = "Ürün adı";
        //
        // txtAd
        //
        txtAd.Location = new Point(16, 100);
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(396, 22);
        txtAd.TabIndex = 3;
        //
        // lblKategori
        //
        lblKategori.Location = new Point(16, 136);
        lblKategori.Name = "lblKategori";
        lblKategori.Size = new Size(50, 15);
        lblKategori.TabIndex = 4;
        lblKategori.Text = "Kategori";
        //
        // lookUpKategori
        //
        lookUpKategori.Location = new Point(16, 158);
        lookUpKategori.Name = "lookUpKategori";
        lookUpKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        lookUpKategori.Properties.NullText = "Kategori seçin";
        lookUpKategori.Size = new Size(190, 22);
        lookUpKategori.TabIndex = 5;
        //
        // lblFiyat
        //
        lblFiyat.Location = new Point(222, 136);
        lblFiyat.Name = "lblFiyat";
        lblFiyat.Size = new Size(70, 15);
        lblFiyat.TabIndex = 6;
        lblFiyat.Text = "Fiyat (₺, KDV dahil)";
        //
        // spinFiyat
        //
        spinFiyat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
        spinFiyat.Location = new Point(222, 158);
        spinFiyat.Name = "spinFiyat";
        spinFiyat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinFiyat.Properties.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        spinFiyat.Properties.MaskSettings.Set("mask", "N2");
        spinFiyat.Properties.UseMaskAsDisplayFormat = true;
        spinFiyat.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
        spinFiyat.Size = new Size(190, 22);
        spinFiyat.TabIndex = 7;
        //
        // lblSure
        //
        lblSure.Location = new Point(16, 194);
        lblSure.Name = "lblSure";
        lblSure.Size = new Size(120, 15);
        lblSure.TabIndex = 8;
        lblSure.Text = "Hazırlama süresi (dk)";
        //
        // spinSure
        //
        spinSure.EditValue = new decimal(new int[] { 5, 0, 0, 0 });
        spinSure.Location = new Point(16, 216);
        spinSure.Name = "spinSure";
        spinSure.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinSure.Properties.IsFloatValue = false;
        spinSure.Properties.MaskSettings.Set("mask", "N0");
        spinSure.Properties.MaxValue = new decimal(new int[] { 120, 0, 0, 0 });
        spinSure.Size = new Size(190, 22);
        spinSure.TabIndex = 9;
        //
        // lblAlerjen
        //
        lblAlerjen.Location = new Point(222, 194);
        lblAlerjen.Name = "lblAlerjen";
        lblAlerjen.Size = new Size(60, 15);
        lblAlerjen.TabIndex = 10;
        lblAlerjen.Text = "Alerjenler";
        //
        // chkAlerjen
        //
        chkAlerjen.Location = new Point(222, 216);
        chkAlerjen.Name = "chkAlerjen";
        chkAlerjen.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        chkAlerjen.Properties.NullText = "Yok";
        chkAlerjen.Size = new Size(190, 22);
        chkAlerjen.TabIndex = 11;
        //
        // lblBoy
        //
        lblBoy.Location = new Point(16, 252);
        lblBoy.Name = "lblBoy";
        lblBoy.Size = new Size(60, 15);
        lblBoy.TabIndex = 12;
        lblBoy.Text = "Bardak boyu";
        //
        // cmbBoy
        //
        cmbBoy.Location = new Point(16, 274);
        cmbBoy.Name = "cmbBoy";
        cmbBoy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbBoy.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbBoy.Size = new Size(190, 22);
        cmbBoy.TabIndex = 13;
        //
        // chkSicak
        //
        chkSicak.Location = new Point(222, 275);
        chkSicak.Name = "chkSicak";
        chkSicak.Properties.Caption = "Sıcak servis edilir";
        chkSicak.Size = new Size(190, 20);
        chkSicak.TabIndex = 14;
        //
        // chkAktif
        //
        chkAktif.Location = new Point(16, 310);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif (menüde görünür)";
        chkAktif.Size = new Size(190, 20);
        chkAktif.TabIndex = 15;
        //
        // groupRecete
        //
        groupRecete.Controls.Add(gridRecete);
        groupRecete.Controls.Add(panelRecete);
        groupRecete.Location = new Point(12, 342);
        groupRecete.Name = "groupRecete";
        groupRecete.Size = new Size(404, 258);
        groupRecete.TabIndex = 16;
        groupRecete.Text = "Reçete";
        //
        // gridRecete
        //
        gridRecete.Dock = DockStyle.Fill;
        gridRecete.MainView = gridViewRecete;
        gridRecete.Name = "gridRecete";
        gridRecete.TabIndex = 0;
        gridRecete.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewRecete });
        //
        // gridViewRecete
        //
        gridViewRecete.GridControl = gridRecete;
        gridViewRecete.Name = "gridViewRecete";
        gridViewRecete.OptionsBehavior.Editable = false;
        gridViewRecete.OptionsView.ShowGroupPanel = false;
        //
        // panelRecete
        //
        panelRecete.Controls.Add(btnReceteCikar);
        panelRecete.Controls.Add(btnReceteEkle);
        panelRecete.Controls.Add(spinMiktar);
        panelRecete.Controls.Add(lookUpMalzeme);
        panelRecete.Dock = DockStyle.Bottom;
        panelRecete.Name = "panelRecete";
        panelRecete.Size = new Size(400, 40);
        panelRecete.TabIndex = 1;
        //
        // lookUpMalzeme
        //
        lookUpMalzeme.Location = new Point(6, 9);
        lookUpMalzeme.Name = "lookUpMalzeme";
        lookUpMalzeme.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        lookUpMalzeme.Properties.NullText = "Malzeme seçin";
        lookUpMalzeme.Size = new Size(160, 22);
        lookUpMalzeme.TabIndex = 0;
        //
        // spinMiktar
        //
        spinMiktar.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinMiktar.Location = new Point(172, 9);
        spinMiktar.Name = "spinMiktar";
        spinMiktar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinMiktar.Properties.MaskSettings.Set("mask", "N1");
        spinMiktar.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
        spinMiktar.Size = new Size(76, 22);
        spinMiktar.TabIndex = 1;
        //
        // btnReceteEkle
        //
        btnReceteEkle.Location = new Point(254, 8);
        btnReceteEkle.Name = "btnReceteEkle";
        btnReceteEkle.Size = new Size(68, 24);
        btnReceteEkle.TabIndex = 2;
        btnReceteEkle.Text = "Ekle";
        btnReceteEkle.Click += btnReceteEkle_Click;
        //
        // btnReceteCikar
        //
        btnReceteCikar.Location = new Point(326, 8);
        btnReceteCikar.Name = "btnReceteCikar";
        btnReceteCikar.Size = new Size(68, 24);
        btnReceteCikar.TabIndex = 3;
        btnReceteCikar.Text = "Çıkar";
        btnReceteCikar.Click += btnReceteCikar_Click;
        //
        // UrunForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1150, 660);
        Name = "UrunForm";
        Text = "Ürünler ve Reçeteler";
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).EndInit();
        panelDuzenle.ResumeLayout(false);
        panelDuzenle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cmbTip.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lookUpKategori.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinFiyat.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinSure.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAlerjen.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbBoy.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkSicak.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridRecete).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridViewRecete).EndInit();
        ((System.ComponentModel.ISupportInitialize)lookUpMalzeme.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinMiktar.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)panelRecete).EndInit();
        panelRecete.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)groupRecete).EndInit();
        groupRecete.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblTip;
    private DevExpress.XtraEditors.ComboBoxEdit cmbTip;
    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblKategori;
    private DevExpress.XtraEditors.LookUpEdit lookUpKategori;
    private DevExpress.XtraEditors.LabelControl lblFiyat;
    private DevExpress.XtraEditors.SpinEdit spinFiyat;
    private DevExpress.XtraEditors.LabelControl lblSure;
    private DevExpress.XtraEditors.SpinEdit spinSure;
    private DevExpress.XtraEditors.LabelControl lblAlerjen;
    private DevExpress.XtraEditors.CheckedComboBoxEdit chkAlerjen;
    private DevExpress.XtraEditors.LabelControl lblBoy;
    private DevExpress.XtraEditors.ComboBoxEdit cmbBoy;
    private DevExpress.XtraEditors.CheckEdit chkSicak;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
    private DevExpress.XtraEditors.GroupControl groupRecete;
    private DevExpress.XtraGrid.GridControl gridRecete;
    private DevExpress.XtraGrid.Views.Grid.GridView gridViewRecete;
    private DevExpress.XtraEditors.PanelControl panelRecete;
    private DevExpress.XtraEditors.LookUpEdit lookUpMalzeme;
    private DevExpress.XtraEditors.SpinEdit spinMiktar;
    private DevExpress.XtraEditors.SimpleButton btnReceteEkle;
    private DevExpress.XtraEditors.SimpleButton btnReceteCikar;
}
