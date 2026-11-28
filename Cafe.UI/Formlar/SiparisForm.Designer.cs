namespace Cafe.UI.Formlar;

partial class SiparisForm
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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        panelUst = new DevExpress.XtraEditors.PanelControl();
        lblBilgi = new DevExpress.XtraEditors.LabelControl();
        lookUpPersonel = new DevExpress.XtraEditors.LookUpEdit();
        lblMusteri = new DevExpress.XtraEditors.LabelControl();
        lookUpMusteri = new DevExpress.XtraEditors.LookUpEdit();
        lblPersonel = new DevExpress.XtraEditors.LabelControl();
        lblMasa = new DevExpress.XtraEditors.LabelControl();
        groupUrunler = new DevExpress.XtraEditors.GroupControl();
        gridUrunler = new DevExpress.XtraGrid.GridControl();
        gridViewUrunler = new DevExpress.XtraGrid.Views.Grid.GridView();
        panelEkle = new DevExpress.XtraEditors.PanelControl();
        btnEkle = new DevExpress.XtraEditors.SimpleButton();
        spinAdet = new DevExpress.XtraEditors.SpinEdit();
        lblAdet = new DevExpress.XtraEditors.LabelControl();
        groupSiparis = new DevExpress.XtraEditors.GroupControl();
        gridKalemler = new DevExpress.XtraGrid.GridControl();
        gridViewKalemler = new DevExpress.XtraGrid.Views.Grid.GridView();
        panelIslemler = new DevExpress.XtraEditors.PanelControl();
        lblToplam = new DevExpress.XtraEditors.LabelControl();
        lblToplamlar = new DevExpress.XtraEditors.LabelControl();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        btnHesap = new DevExpress.XtraEditors.SimpleButton();
        btnAdisyon = new DevExpress.XtraEditors.SimpleButton();
        btnOdemeAl = new DevExpress.XtraEditors.SimpleButton();
        calcTutar = new DevExpress.XtraEditors.CalcEdit();
        lblTutar = new DevExpress.XtraEditors.LabelControl();
        radioOdeme = new DevExpress.XtraEditors.RadioGroup();
        btnKuponKaldir = new DevExpress.XtraEditors.SimpleButton();
        btnKuponUygula = new DevExpress.XtraEditors.SimpleButton();
        txtKupon = new DevExpress.XtraEditors.TextEdit();
        lblKupon = new DevExpress.XtraEditors.LabelControl();
        btnKalemCikar = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)panelUst).BeginInit();
        panelUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)lookUpPersonel.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lookUpMusteri.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)groupUrunler).BeginInit();
        groupUrunler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridUrunler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridViewUrunler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)panelEkle).BeginInit();
        panelEkle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)spinAdet.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)groupSiparis).BeginInit();
        groupSiparis.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridKalemler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridViewKalemler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)panelIslemler).BeginInit();
        panelIslemler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)calcTutar.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)radioOdeme.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtKupon.Properties).BeginInit();
        SuspendLayout();
        //
        // panelUst
        //
        panelUst.Controls.Add(lblBilgi);
        panelUst.Controls.Add(lookUpMusteri);
        panelUst.Controls.Add(lblMusteri);
        panelUst.Controls.Add(lookUpPersonel);
        panelUst.Controls.Add(lblPersonel);
        panelUst.Controls.Add(lblMasa);
        panelUst.Dock = DockStyle.Top;
        panelUst.Location = new Point(0, 0);
        panelUst.Name = "panelUst";
        panelUst.Size = new Size(1200, 56);
        panelUst.TabIndex = 0;
        //
        // lblMasa
        //
        lblMasa.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblMasa.Appearance.Options.UseFont = true;
        lblMasa.Location = new Point(14, 14);
        lblMasa.Name = "lblMasa";
        lblMasa.Size = new Size(70, 25);
        lblMasa.TabIndex = 0;
        lblMasa.Text = "Masa";
        //
        // lblPersonel
        //
        lblPersonel.Location = new Point(160, 20);
        lblPersonel.Name = "lblPersonel";
        lblPersonel.Size = new Size(40, 15);
        lblPersonel.TabIndex = 1;
        lblPersonel.Text = "Garson";
        //
        // lookUpPersonel
        //
        lookUpPersonel.Location = new Point(210, 16);
        lookUpPersonel.Name = "lookUpPersonel";
        lookUpPersonel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        lookUpPersonel.Properties.NullText = "Garson seçin";
        lookUpPersonel.Size = new Size(180, 22);
        lookUpPersonel.TabIndex = 2;
        //
        // lblMusteri
        //
        lblMusteri.Location = new Point(410, 20);
        lblMusteri.Name = "lblMusteri";
        lblMusteri.Size = new Size(45, 15);
        lblMusteri.TabIndex = 4;
        lblMusteri.Text = "Müşteri";
        //
        // lookUpMusteri
        //
        lookUpMusteri.Location = new Point(462, 16);
        lookUpMusteri.Name = "lookUpMusteri";
        lookUpMusteri.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
        lookUpMusteri.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete) });
        lookUpMusteri.Properties.NullText = "Kayıtsız müşteri";
        lookUpMusteri.Size = new Size(200, 22);
        lookUpMusteri.TabIndex = 5;
        lookUpMusteri.ButtonClick += lookUpMusteri_ButtonClick;
        //
        // lblBilgi
        //
        lblBilgi.Location = new Point(684, 20);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(80, 15);
        lblBilgi.TabIndex = 3;
        lblBilgi.Text = "Yeni sipariş";
        //
        // groupUrunler
        //
        groupUrunler.Controls.Add(gridUrunler);
        groupUrunler.Controls.Add(panelEkle);
        groupUrunler.Dock = DockStyle.Left;
        groupUrunler.Location = new Point(0, 56);
        groupUrunler.Name = "groupUrunler";
        groupUrunler.Size = new Size(430, 644);
        groupUrunler.TabIndex = 1;
        groupUrunler.Text = "Menü (çift tıklayarak da eklenebilir)";
        //
        // gridUrunler
        //
        gridUrunler.Dock = DockStyle.Fill;
        gridUrunler.Location = new Point(2, 23);
        gridUrunler.MainView = gridViewUrunler;
        gridUrunler.Name = "gridUrunler";
        gridUrunler.Size = new Size(426, 571);
        gridUrunler.TabIndex = 0;
        gridUrunler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewUrunler });
        //
        // gridViewUrunler
        //
        gridViewUrunler.GridControl = gridUrunler;
        gridViewUrunler.Name = "gridViewUrunler";
        gridViewUrunler.OptionsBehavior.Editable = false;
        gridViewUrunler.OptionsView.ShowAutoFilterRow = true;
        gridViewUrunler.OptionsView.ShowGroupPanel = false;
        gridViewUrunler.DoubleClick += gridViewUrunler_DoubleClick;
        //
        // panelEkle
        //
        panelEkle.Controls.Add(btnEkle);
        panelEkle.Controls.Add(spinAdet);
        panelEkle.Controls.Add(lblAdet);
        panelEkle.Dock = DockStyle.Bottom;
        panelEkle.Location = new Point(2, 594);
        panelEkle.Name = "panelEkle";
        panelEkle.Size = new Size(426, 48);
        panelEkle.TabIndex = 1;
        //
        // lblAdet
        //
        lblAdet.Location = new Point(12, 17);
        lblAdet.Name = "lblAdet";
        lblAdet.Size = new Size(26, 15);
        lblAdet.TabIndex = 0;
        lblAdet.Text = "Adet";
        //
        // spinAdet
        //
        spinAdet.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinAdet.Location = new Point(50, 13);
        spinAdet.Name = "spinAdet";
        spinAdet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinAdet.Properties.IsFloatValue = false;
        spinAdet.Properties.MaskSettings.Set("mask", "N0");
        spinAdet.Properties.MaxValue = new decimal(new int[] { 50, 0, 0, 0 });
        spinAdet.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinAdet.Size = new Size(80, 22);
        spinAdet.TabIndex = 1;
        //
        // btnEkle
        //
        btnEkle.ImageOptions.ImageUri.Uri = "Add;Size16x16";
        btnEkle.Location = new Point(144, 10);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new Size(140, 28);
        btnEkle.TabIndex = 2;
        btnEkle.Text = "Siparişe Ekle";
        btnEkle.Click += btnEkle_Click;
        //
        // groupSiparis
        //
        groupSiparis.Controls.Add(gridKalemler);
        groupSiparis.Controls.Add(panelIslemler);
        groupSiparis.Dock = DockStyle.Fill;
        groupSiparis.Location = new Point(430, 56);
        groupSiparis.Name = "groupSiparis";
        groupSiparis.Size = new Size(770, 644);
        groupSiparis.TabIndex = 2;
        groupSiparis.Text = "Sipariş";
        //
        // gridKalemler
        //
        gridKalemler.Dock = DockStyle.Fill;
        gridKalemler.Location = new Point(2, 23);
        gridKalemler.MainView = gridViewKalemler;
        gridKalemler.Name = "gridKalemler";
        gridKalemler.Size = new Size(766, 399);
        gridKalemler.TabIndex = 0;
        gridKalemler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewKalemler });
        //
        // gridViewKalemler
        //
        gridViewKalemler.GridControl = gridKalemler;
        gridViewKalemler.Name = "gridViewKalemler";
        gridViewKalemler.OptionsBehavior.Editable = false;
        gridViewKalemler.OptionsView.ShowGroupPanel = false;
        //
        // panelIslemler
        //
        panelIslemler.Controls.Add(lblToplam);
        panelIslemler.Controls.Add(lblToplamlar);
        panelIslemler.Controls.Add(btnAdisyon);
        panelIslemler.Controls.Add(btnIptal);
        panelIslemler.Controls.Add(btnHesap);
        panelIslemler.Controls.Add(btnOdemeAl);
        panelIslemler.Controls.Add(calcTutar);
        panelIslemler.Controls.Add(lblTutar);
        panelIslemler.Controls.Add(radioOdeme);
        panelIslemler.Controls.Add(btnKuponKaldir);
        panelIslemler.Controls.Add(btnKuponUygula);
        panelIslemler.Controls.Add(txtKupon);
        panelIslemler.Controls.Add(lblKupon);
        panelIslemler.Controls.Add(btnKalemCikar);
        panelIslemler.Dock = DockStyle.Bottom;
        panelIslemler.Location = new Point(2, 422);
        panelIslemler.Name = "panelIslemler";
        panelIslemler.Size = new Size(766, 220);
        panelIslemler.TabIndex = 1;
        //
        // btnKalemCikar
        //
        btnKalemCikar.ImageOptions.ImageUri.Uri = "Remove;Size16x16";
        btnKalemCikar.Location = new Point(12, 12);
        btnKalemCikar.Name = "btnKalemCikar";
        btnKalemCikar.Size = new Size(140, 28);
        btnKalemCikar.TabIndex = 0;
        btnKalemCikar.Text = "Kalemi Çıkar";
        btnKalemCikar.Click += btnKalemCikar_Click;
        //
        // lblKupon
        //
        lblKupon.Location = new Point(170, 18);
        lblKupon.Name = "lblKupon";
        lblKupon.Size = new Size(35, 15);
        lblKupon.TabIndex = 1;
        lblKupon.Text = "Kupon";
        //
        // txtKupon
        //
        txtKupon.Location = new Point(214, 15);
        txtKupon.Name = "txtKupon";
        txtKupon.Properties.MaxLength = 20;
        txtKupon.Size = new Size(130, 22);
        txtKupon.TabIndex = 2;
        //
        // btnKuponUygula
        //
        btnKuponUygula.Location = new Point(352, 12);
        btnKuponUygula.Name = "btnKuponUygula";
        btnKuponUygula.Size = new Size(80, 28);
        btnKuponUygula.TabIndex = 3;
        btnKuponUygula.Text = "Uygula";
        btnKuponUygula.Click += btnKuponUygula_Click;
        //
        // btnKuponKaldir
        //
        btnKuponKaldir.Location = new Point(438, 12);
        btnKuponKaldir.Name = "btnKuponKaldir";
        btnKuponKaldir.Size = new Size(80, 28);
        btnKuponKaldir.TabIndex = 4;
        btnKuponKaldir.Text = "Kaldır";
        btnKuponKaldir.Click += btnKuponKaldir_Click;
        //
        // radioOdeme
        //
        radioOdeme.EditValue = 0;
        radioOdeme.Location = new Point(12, 56);
        radioOdeme.Name = "radioOdeme";
        radioOdeme.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Nakit"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Kart") });
        radioOdeme.Size = new Size(140, 56);
        radioOdeme.TabIndex = 5;
        //
        // lblTutar
        //
        lblTutar.Location = new Point(170, 64);
        lblTutar.Name = "lblTutar";
        lblTutar.Size = new Size(29, 15);
        lblTutar.TabIndex = 6;
        lblTutar.Text = "Tutar";
        //
        // calcTutar
        //
        calcTutar.Location = new Point(214, 61);
        calcTutar.Name = "calcTutar";
        calcTutar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        calcTutar.Properties.DisplayFormat.FormatString = "N2";
        calcTutar.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        calcTutar.Size = new Size(130, 22);
        calcTutar.TabIndex = 7;
        //
        // btnOdemeAl
        //
        btnOdemeAl.ImageOptions.ImageUri.Uri = "Apply;Size16x16";
        btnOdemeAl.Location = new Point(352, 58);
        btnOdemeAl.Name = "btnOdemeAl";
        btnOdemeAl.Size = new Size(166, 28);
        btnOdemeAl.TabIndex = 8;
        btnOdemeAl.Text = "Ödeme Al";
        btnOdemeAl.Click += btnOdemeAl_Click;
        //
        // btnHesap
        //
        btnHesap.Location = new Point(12, 140);
        btnHesap.Name = "btnHesap";
        btnHesap.Size = new Size(160, 36);
        btnHesap.TabIndex = 9;
        btnHesap.Text = "Hesap İste";
        btnHesap.Click += btnHesap_Click;
        //
        // btnIptal
        //
        btnIptal.ImageOptions.ImageUri.Uri = "Cancel;Size16x16";
        btnIptal.Location = new Point(180, 140);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(160, 36);
        btnIptal.TabIndex = 10;
        btnIptal.Text = "Siparişi İptal Et";
        btnIptal.Click += btnIptal_Click;
        //
        // btnAdisyon
        //
        btnAdisyon.ImageOptions.ImageUri.Uri = "Print";
        btnAdisyon.ImageOptions.SvgImageSize = new Size(16, 16);
        btnAdisyon.Location = new Point(348, 140);
        btnAdisyon.Name = "btnAdisyon";
        btnAdisyon.Size = new Size(140, 36);
        btnAdisyon.TabIndex = 13;
        btnAdisyon.Text = "Adisyon";
        btnAdisyon.Click += btnAdisyon_Click;
        //
        // lblToplamlar
        //
        lblToplamlar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblToplamlar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        lblToplamlar.Appearance.Options.UseTextOptions = true;
        lblToplamlar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblToplamlar.Location = new Point(540, 12);
        lblToplamlar.Name = "lblToplamlar";
        lblToplamlar.Size = new Size(212, 110);
        lblToplamlar.TabIndex = 11;
        lblToplamlar.Text = "Ara toplam: 0,00";
        //
        // lblToplam
        //
        lblToplam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblToplam.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblToplam.Appearance.Options.UseFont = true;
        lblToplam.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        lblToplam.Appearance.Options.UseTextOptions = true;
        lblToplam.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblToplam.Location = new Point(500, 140);
        lblToplam.Name = "lblToplam";
        lblToplam.Size = new Size(252, 36);
        lblToplam.TabIndex = 12;
        lblToplam.Text = "Kalan: 0,00 ₺";
        //
        // SiparisForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 700);
        Controls.Add(groupSiparis);
        Controls.Add(groupUrunler);
        Controls.Add(panelUst);
        Name = "SiparisForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sipariş";
        Load += SiparisForm_Load;
        ((System.ComponentModel.ISupportInitialize)panelUst).EndInit();
        panelUst.ResumeLayout(false);
        panelUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)lookUpPersonel.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lookUpMusteri.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)groupUrunler).EndInit();
        groupUrunler.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridUrunler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridViewUrunler).EndInit();
        ((System.ComponentModel.ISupportInitialize)panelEkle).EndInit();
        panelEkle.ResumeLayout(false);
        panelEkle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)spinAdet.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)groupSiparis).EndInit();
        groupSiparis.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridKalemler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridViewKalemler).EndInit();
        ((System.ComponentModel.ISupportInitialize)panelIslemler).EndInit();
        panelIslemler.ResumeLayout(false);
        panelIslemler.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)calcTutar.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)radioOdeme.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtKupon.Properties).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.PanelControl panelUst;
    private DevExpress.XtraEditors.LabelControl lblMasa;
    private DevExpress.XtraEditors.LabelControl lblPersonel;
    private DevExpress.XtraEditors.LookUpEdit lookUpPersonel;
    private DevExpress.XtraEditors.LabelControl lblMusteri;
    private DevExpress.XtraEditors.LookUpEdit lookUpMusteri;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private DevExpress.XtraEditors.GroupControl groupUrunler;
    private DevExpress.XtraGrid.GridControl gridUrunler;
    private DevExpress.XtraGrid.Views.Grid.GridView gridViewUrunler;
    private DevExpress.XtraEditors.PanelControl panelEkle;
    private DevExpress.XtraEditors.LabelControl lblAdet;
    private DevExpress.XtraEditors.SpinEdit spinAdet;
    private DevExpress.XtraEditors.SimpleButton btnEkle;
    private DevExpress.XtraEditors.GroupControl groupSiparis;
    private DevExpress.XtraGrid.GridControl gridKalemler;
    private DevExpress.XtraGrid.Views.Grid.GridView gridViewKalemler;
    private DevExpress.XtraEditors.PanelControl panelIslemler;
    private DevExpress.XtraEditors.SimpleButton btnKalemCikar;
    private DevExpress.XtraEditors.LabelControl lblKupon;
    private DevExpress.XtraEditors.TextEdit txtKupon;
    private DevExpress.XtraEditors.SimpleButton btnKuponUygula;
    private DevExpress.XtraEditors.SimpleButton btnKuponKaldir;
    private DevExpress.XtraEditors.RadioGroup radioOdeme;
    private DevExpress.XtraEditors.LabelControl lblTutar;
    private DevExpress.XtraEditors.CalcEdit calcTutar;
    private DevExpress.XtraEditors.SimpleButton btnOdemeAl;
    private DevExpress.XtraEditors.SimpleButton btnHesap;
    private DevExpress.XtraEditors.SimpleButton btnIptal;
    private DevExpress.XtraEditors.SimpleButton btnAdisyon;
    private DevExpress.XtraEditors.LabelControl lblToplamlar;
    private DevExpress.XtraEditors.LabelControl lblToplam;
}
