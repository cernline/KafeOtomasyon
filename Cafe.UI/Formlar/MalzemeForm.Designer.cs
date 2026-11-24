namespace Cafe.UI.Formlar;

partial class MalzemeForm
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblBirim = new DevExpress.XtraEditors.LabelControl();
        cmbBirim = new DevExpress.XtraEditors.ComboBoxEdit();
        lblKritik = new DevExpress.XtraEditors.LabelControl();
        spinKritik = new DevExpress.XtraEditors.SpinEdit();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        lblStok = new DevExpress.XtraEditors.LabelControl();
        groupStok = new DevExpress.XtraEditors.GroupControl();
        radioIslem = new DevExpress.XtraEditors.RadioGroup();
        lblMiktar = new DevExpress.XtraEditors.LabelControl();
        spinStokMiktar = new DevExpress.XtraEditors.SpinEdit();
        lblAciklama = new DevExpress.XtraEditors.LabelControl();
        txtAciklama = new DevExpress.XtraEditors.TextEdit();
        btnStokUygula = new DevExpress.XtraEditors.SimpleButton();
        groupHareketler = new DevExpress.XtraEditors.GroupControl();
        gridHareketler = new DevExpress.XtraGrid.GridControl();
        gridViewHareketler = new DevExpress.XtraGrid.Views.Grid.GridView();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).BeginInit();
        panelDuzenle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbBirim.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinKritik.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)groupStok).BeginInit();
        groupStok.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)radioIslem.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinStokMiktar.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)groupHareketler).BeginInit();
        groupHareketler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridHareketler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridViewHareketler).BeginInit();
        SuspendLayout();
        //
        // panelDuzenle
        //
        panelDuzenle.Controls.Add(groupHareketler);
        panelDuzenle.Controls.Add(groupStok);
        panelDuzenle.Controls.Add(lblStok);
        panelDuzenle.Controls.Add(chkAktif);
        panelDuzenle.Controls.Add(spinKritik);
        panelDuzenle.Controls.Add(lblKritik);
        panelDuzenle.Controls.Add(cmbBirim);
        panelDuzenle.Controls.Add(lblBirim);
        panelDuzenle.Controls.Add(txtAd);
        panelDuzenle.Controls.Add(lblAd);
        panelDuzenle.Size = new Size(430, 612);
        //
        // lblAd
        //
        lblAd.Location = new Point(16, 20);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(70, 15);
        lblAd.TabIndex = 0;
        lblAd.Text = "Malzeme adı";
        //
        // txtAd
        //
        txtAd.Location = new Point(16, 42);
        txtAd.Name = "txtAd";
        txtAd.Size = new Size(396, 22);
        txtAd.TabIndex = 1;
        //
        // lblBirim
        //
        lblBirim.Location = new Point(16, 78);
        lblBirim.Name = "lblBirim";
        lblBirim.Size = new Size(30, 15);
        lblBirim.TabIndex = 2;
        lblBirim.Text = "Birim";
        //
        // cmbBirim
        //
        cmbBirim.Location = new Point(16, 100);
        cmbBirim.Name = "cmbBirim";
        cmbBirim.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbBirim.Size = new Size(190, 22);
        cmbBirim.TabIndex = 3;
        //
        // lblKritik
        //
        lblKritik.Location = new Point(222, 78);
        lblKritik.Name = "lblKritik";
        lblKritik.Size = new Size(70, 15);
        lblKritik.TabIndex = 4;
        lblKritik.Text = "Kritik seviye";
        //
        // spinKritik
        //
        spinKritik.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
        spinKritik.Location = new Point(222, 100);
        spinKritik.Name = "spinKritik";
        spinKritik.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinKritik.Properties.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        spinKritik.Properties.MaskSettings.Set("mask", "N0");
        spinKritik.Properties.UseMaskAsDisplayFormat = true;
        spinKritik.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
        spinKritik.Size = new Size(190, 22);
        spinKritik.TabIndex = 5;
        //
        // chkAktif
        //
        chkAktif.Location = new Point(16, 136);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif";
        chkAktif.Size = new Size(190, 20);
        chkAktif.TabIndex = 6;
        //
        // lblStok
        //
        lblStok.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblStok.Appearance.Options.UseFont = true;
        lblStok.Location = new Point(16, 166);
        lblStok.Name = "lblStok";
        lblStok.Size = new Size(120, 19);
        lblStok.TabIndex = 7;
        lblStok.Text = "Mevcut stok: -";
        //
        // groupStok
        //
        groupStok.Controls.Add(btnStokUygula);
        groupStok.Controls.Add(txtAciklama);
        groupStok.Controls.Add(lblAciklama);
        groupStok.Controls.Add(spinStokMiktar);
        groupStok.Controls.Add(lblMiktar);
        groupStok.Controls.Add(radioIslem);
        groupStok.Location = new Point(12, 196);
        groupStok.Name = "groupStok";
        groupStok.Size = new Size(404, 152);
        groupStok.TabIndex = 8;
        groupStok.Text = "Stok İşlemi";
        //
        // radioIslem
        //
        radioIslem.EditValue = 0;
        radioIslem.Location = new Point(10, 30);
        radioIslem.Name = "radioIslem";
        radioIslem.Properties.Columns = 3;
        radioIslem.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Giriş"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Fire"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Sayım")});
        radioIslem.Size = new Size(384, 28);
        radioIslem.TabIndex = 0;
        radioIslem.SelectedIndexChanged += radioIslem_SelectedIndexChanged;
        //
        // lblMiktar
        //
        lblMiktar.Location = new Point(10, 66);
        lblMiktar.Name = "lblMiktar";
        lblMiktar.Size = new Size(80, 15);
        lblMiktar.TabIndex = 1;
        lblMiktar.Text = "Gelen miktar";
        //
        // spinStokMiktar
        //
        spinStokMiktar.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
        spinStokMiktar.Location = new Point(10, 88);
        spinStokMiktar.Name = "spinStokMiktar";
        spinStokMiktar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinStokMiktar.Properties.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        spinStokMiktar.Properties.MaskSettings.Set("mask", "N2");
        spinStokMiktar.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
        spinStokMiktar.Size = new Size(124, 22);
        spinStokMiktar.TabIndex = 2;
        //
        // lblAciklama
        //
        lblAciklama.Location = new Point(144, 66);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(60, 15);
        lblAciklama.TabIndex = 3;
        lblAciklama.Text = "Açıklama";
        //
        // txtAciklama
        //
        txtAciklama.Location = new Point(144, 88);
        txtAciklama.Name = "txtAciklama";
        txtAciklama.Size = new Size(250, 22);
        txtAciklama.TabIndex = 4;
        //
        // btnStokUygula
        //
        btnStokUygula.ImageOptions.ImageUri.Uri = "Apply;Size16x16";
        btnStokUygula.Location = new Point(274, 118);
        btnStokUygula.Name = "btnStokUygula";
        btnStokUygula.Size = new Size(120, 26);
        btnStokUygula.TabIndex = 5;
        btnStokUygula.Text = "Uygula";
        btnStokUygula.Click += btnStokUygula_Click;
        //
        // groupHareketler
        //
        groupHareketler.Controls.Add(gridHareketler);
        groupHareketler.Location = new Point(12, 356);
        groupHareketler.Name = "groupHareketler";
        groupHareketler.Size = new Size(404, 244);
        groupHareketler.TabIndex = 9;
        groupHareketler.Text = "Stok Hareketleri";
        //
        // gridHareketler
        //
        gridHareketler.Dock = DockStyle.Fill;
        gridHareketler.MainView = gridViewHareketler;
        gridHareketler.Name = "gridHareketler";
        gridHareketler.TabIndex = 0;
        gridHareketler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewHareketler });
        //
        // gridViewHareketler
        //
        gridViewHareketler.GridControl = gridHareketler;
        gridViewHareketler.Name = "gridViewHareketler";
        gridViewHareketler.OptionsBehavior.Editable = false;
        gridViewHareketler.OptionsView.ShowGroupPanel = false;
        //
        // MalzemeForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1150, 660);
        Name = "MalzemeForm";
        Text = "Malzemeler ve Stok";
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).EndInit();
        panelDuzenle.ResumeLayout(false);
        panelDuzenle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbBirim.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinKritik.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)radioIslem.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinStokMiktar.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)groupStok).EndInit();
        groupStok.ResumeLayout(false);
        groupStok.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridHareketler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridViewHareketler).EndInit();
        ((System.ComponentModel.ISupportInitialize)groupHareketler).EndInit();
        groupHareketler.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblBirim;
    private DevExpress.XtraEditors.ComboBoxEdit cmbBirim;
    private DevExpress.XtraEditors.LabelControl lblKritik;
    private DevExpress.XtraEditors.SpinEdit spinKritik;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
    private DevExpress.XtraEditors.LabelControl lblStok;
    private DevExpress.XtraEditors.GroupControl groupStok;
    private DevExpress.XtraEditors.RadioGroup radioIslem;
    private DevExpress.XtraEditors.LabelControl lblMiktar;
    private DevExpress.XtraEditors.SpinEdit spinStokMiktar;
    private DevExpress.XtraEditors.LabelControl lblAciklama;
    private DevExpress.XtraEditors.TextEdit txtAciklama;
    private DevExpress.XtraEditors.SimpleButton btnStokUygula;
    private DevExpress.XtraEditors.GroupControl groupHareketler;
    private DevExpress.XtraGrid.GridControl gridHareketler;
    private DevExpress.XtraGrid.Views.Grid.GridView gridViewHareketler;
}
