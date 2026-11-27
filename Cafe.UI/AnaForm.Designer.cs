namespace Cafe.UI;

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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
        barButtonMasaPlaniYenile = new DevExpress.XtraBars.BarButtonItem();
        barButtonKategoriler = new DevExpress.XtraBars.BarButtonItem();
        barStaticDurum = new DevExpress.XtraBars.BarStaticItem();
        barStaticStok = new DevExpress.XtraBars.BarStaticItem();
        barButtonMalzemeler = new DevExpress.XtraBars.BarButtonItem();
        barButtonUrunler = new DevExpress.XtraBars.BarButtonItem();
        barButtonMasalar = new DevExpress.XtraBars.BarButtonItem();
        barButtonPersonel = new DevExpress.XtraBars.BarButtonItem();
        barButtonMusteriler = new DevExpress.XtraBars.BarButtonItem();
        barButtonKuponlar = new DevExpress.XtraBars.BarButtonItem();
        barButtonRaporlar = new DevExpress.XtraBars.BarButtonItem();
        ribbonPageIslemler = new DevExpress.XtraBars.Ribbon.RibbonPage();
        ribbonPageGroupSiparis = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupTanimlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonPageGroupRaporlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
        tileControlMasalar = new DevExpress.XtraEditors.TileControl();
        tileGroupMasalar = new DevExpress.XtraEditors.TileGroup();
        alertControlStok = new DevExpress.XtraBars.Alerter.AlertControl(components);
        ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
        SuspendLayout();
        //
        // ribbonControl
        //
        ribbonControl.ExpandCollapseItem.Id = 0;
        ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            ribbonControl.ExpandCollapseItem,
            barButtonMasaPlaniYenile,
            barButtonKategoriler,
            barStaticDurum,
            barButtonKuponlar,
            barButtonMusteriler,
            barButtonPersonel,
            barButtonMasalar,
            barButtonUrunler,
            barButtonMalzemeler,
            barStaticStok,
            barButtonRaporlar });
        ribbonControl.Location = new Point(0, 0);
        ribbonControl.MaxItemId = 12;
        ribbonControl.Name = "ribbonControl";
        ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageIslemler });
        ribbonControl.Size = new Size(1100, 158);
        ribbonControl.StatusBar = ribbonStatusBar;
        //
        // barButtonMasaPlaniYenile
        //
        barButtonMasaPlaniYenile.Caption = "Masa Planını Yenile";
        barButtonMasaPlaniYenile.Id = 1;
        barButtonMasaPlaniYenile.ImageOptions.ImageUri.Uri = "Refresh";
        barButtonMasaPlaniYenile.Name = "barButtonMasaPlaniYenile";
        barButtonMasaPlaniYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonMasaPlaniYenile.ItemClick += barButtonMasaPlaniYenile_ItemClick;
        //
        // barButtonKategoriler
        //
        barButtonKategoriler.Caption = "Kategoriler";
        barButtonKategoriler.Id = 2;
        barButtonKategoriler.ImageOptions.ImageUri.Uri = "ListBullets";
        barButtonKategoriler.Name = "barButtonKategoriler";
        barButtonKategoriler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonKategoriler.ItemClick += barButtonKategoriler_ItemClick;
        //
        // barStaticDurum
        //
        barStaticDurum.Caption = "Hazır";
        barStaticDurum.Id = 3;
        barStaticDurum.Name = "barStaticDurum";
        //
        // barStaticStok
        //
        barStaticStok.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
        barStaticStok.Id = 10;
        barStaticStok.Name = "barStaticStok";
        barStaticStok.ItemClick += barStaticStok_ItemClick;
        //
        // barButtonMalzemeler
        //
        barButtonMalzemeler.Caption = "Malzeme ve Stok";
        barButtonMalzemeler.Id = 9;
        barButtonMalzemeler.ImageOptions.ImageUri.Uri = "Shopping_Package";
        barButtonMalzemeler.Name = "barButtonMalzemeler";
        barButtonMalzemeler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonMalzemeler.ItemClick += barButtonMalzemeler_ItemClick;
        //
        // barButtonUrunler
        //
        barButtonUrunler.Caption = "Ürünler";
        barButtonUrunler.Id = 8;
        barButtonUrunler.ImageOptions.ImageUri.Uri = "Products";
        barButtonUrunler.Name = "barButtonUrunler";
        barButtonUrunler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonUrunler.ItemClick += barButtonUrunler_ItemClick;
        //
        // barButtonMasalar
        //
        barButtonMasalar.Caption = "Masalar";
        barButtonMasalar.Id = 7;
        barButtonMasalar.ImageOptions.ImageUri.Uri = "Grid";
        barButtonMasalar.Name = "barButtonMasalar";
        barButtonMasalar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonMasalar.ItemClick += barButtonMasalar_ItemClick;
        //
        // barButtonPersonel
        //
        barButtonPersonel.Caption = "Personel";
        barButtonPersonel.Id = 6;
        barButtonPersonel.ImageOptions.ImageUri.Uri = "EmployeeProfile";
        barButtonPersonel.Name = "barButtonPersonel";
        barButtonPersonel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonPersonel.ItemClick += barButtonPersonel_ItemClick;
        //
        // barButtonMusteriler
        //
        barButtonMusteriler.Caption = "Müşteriler";
        barButtonMusteriler.Id = 5;
        barButtonMusteriler.ImageOptions.ImageUri.Uri = "Customers";
        barButtonMusteriler.Name = "barButtonMusteriler";
        barButtonMusteriler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonMusteriler.ItemClick += barButtonMusteriler_ItemClick;
        //
        // barButtonKuponlar
        //
        barButtonKuponlar.Caption = "Kuponlar";
        barButtonKuponlar.Id = 4;
        barButtonKuponlar.ImageOptions.ImageUri.Uri = "Shopping_Percent";
        barButtonKuponlar.Name = "barButtonKuponlar";
        barButtonKuponlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonKuponlar.ItemClick += barButtonKuponlar_ItemClick;
        //
        // barButtonRaporlar
        //
        barButtonRaporlar.Caption = "Raporlar";
        barButtonRaporlar.Id = 11;
        barButtonRaporlar.ImageOptions.ImageUri.Uri = "Chart";
        barButtonRaporlar.Name = "barButtonRaporlar";
        barButtonRaporlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        barButtonRaporlar.ItemClick += barButtonRaporlar_ItemClick;
        //
        // ribbonPageIslemler
        //
        ribbonPageIslemler.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            ribbonPageGroupSiparis,
            ribbonPageGroupTanimlar,
            ribbonPageGroupRaporlar });
        ribbonPageIslemler.Name = "ribbonPageIslemler";
        ribbonPageIslemler.Text = "İşlemler";
        //
        // ribbonPageGroupSiparis
        //
        ribbonPageGroupSiparis.ItemLinks.Add(barButtonMasaPlaniYenile);
        ribbonPageGroupSiparis.Name = "ribbonPageGroupSiparis";
        ribbonPageGroupSiparis.Text = "Sipariş";
        //
        // ribbonPageGroupTanimlar
        //
        ribbonPageGroupTanimlar.ItemLinks.Add(barButtonKategoriler);
        ribbonPageGroupTanimlar.ItemLinks.Add(barButtonKuponlar);
        ribbonPageGroupTanimlar.ItemLinks.Add(barButtonMusteriler);
        ribbonPageGroupTanimlar.ItemLinks.Add(barButtonPersonel);
        ribbonPageGroupTanimlar.ItemLinks.Add(barButtonMasalar);
        ribbonPageGroupTanimlar.ItemLinks.Add(barButtonUrunler);
        ribbonPageGroupTanimlar.ItemLinks.Add(barButtonMalzemeler);
        ribbonPageGroupTanimlar.Name = "ribbonPageGroupTanimlar";
        ribbonPageGroupTanimlar.Text = "Tanımlar";
        //
        // ribbonPageGroupRaporlar
        //
        ribbonPageGroupRaporlar.ItemLinks.Add(barButtonRaporlar);
        ribbonPageGroupRaporlar.Name = "ribbonPageGroupRaporlar";
        ribbonPageGroupRaporlar.Text = "Rapor";
        //
        // ribbonStatusBar
        //
        ribbonStatusBar.ItemLinks.Add(barStaticDurum);
        ribbonStatusBar.ItemLinks.Add(barStaticStok);
        ribbonStatusBar.Location = new Point(0, 676);
        ribbonStatusBar.Name = "ribbonStatusBar";
        ribbonStatusBar.Ribbon = ribbonControl;
        ribbonStatusBar.Size = new Size(1100, 24);
        //
        // tileControlMasalar
        //
        tileControlMasalar.ColumnCount = 6;
        tileControlMasalar.Dock = DockStyle.Fill;
        tileControlMasalar.HorizontalContentAlignment = DevExpress.Utils.HorzAlignment.Near;
        tileControlMasalar.Orientation = Orientation.Vertical;
        tileControlMasalar.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top;
        tileControlMasalar.Groups.Add(tileGroupMasalar);
        tileControlMasalar.Location = new Point(0, 158);
        tileControlMasalar.MaxId = 1;
        tileControlMasalar.Name = "tileControlMasalar";
        tileControlMasalar.Size = new Size(1100, 518);
        tileControlMasalar.TabIndex = 1;
        tileControlMasalar.Text = "Masa Planı";
        tileControlMasalar.ItemClick += tileControlMasalar_ItemClick;
        //
        // tileGroupMasalar
        //
        tileGroupMasalar.Name = "tileGroupMasalar";
        tileGroupMasalar.Text = "Masalar";
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(tileControlMasalar);
        Controls.Add(ribbonStatusBar);
        Controls.Add(ribbonControl);
        Name = "AnaForm";
        Ribbon = ribbonControl;
        StartPosition = FormStartPosition.CenterScreen;
        StatusBar = ribbonStatusBar;
        Text = "Kafe Otomasyon";
        WindowState = FormWindowState.Maximized;
        Load += AnaForm_Load;
        //
        // alertControlStok
        //
        alertControlStok.AutoFormDelay = 10000;
        alertControlStok.AlertClick += alertControlStok_AlertClick;
        ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
    private DevExpress.XtraBars.BarButtonItem barButtonMasaPlaniYenile;
    private DevExpress.XtraBars.BarButtonItem barButtonKategoriler;
    private DevExpress.XtraBars.BarStaticItem barStaticDurum;
    private DevExpress.XtraBars.BarStaticItem barStaticStok;
    private DevExpress.XtraBars.Alerter.AlertControl alertControlStok;
    private DevExpress.XtraBars.BarButtonItem barButtonMalzemeler;
    private DevExpress.XtraBars.BarButtonItem barButtonUrunler;
    private DevExpress.XtraBars.BarButtonItem barButtonMasalar;
    private DevExpress.XtraBars.BarButtonItem barButtonPersonel;
    private DevExpress.XtraBars.BarButtonItem barButtonMusteriler;
    private DevExpress.XtraBars.BarButtonItem barButtonKuponlar;
    private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageIslemler;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupSiparis;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupTanimlar;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroupRaporlar;
    private DevExpress.XtraBars.BarButtonItem barButtonRaporlar;
    private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
    private DevExpress.XtraEditors.TileControl tileControlMasalar;
    private DevExpress.XtraEditors.TileGroup tileGroupMasalar;
}
