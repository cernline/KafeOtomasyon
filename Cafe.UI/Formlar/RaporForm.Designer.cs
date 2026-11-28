namespace Cafe.UI.Formlar;

partial class RaporForm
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
        layoutControl = new DevExpress.XtraLayout.LayoutControl();
        dateBaslangic = new DevExpress.XtraEditors.DateEdit();
        dateBitis = new DevExpress.XtraEditors.DateEdit();
        btnGoster = new DevExpress.XtraEditors.SimpleButton();
        btnGunSonu = new DevExpress.XtraEditors.SimpleButton();
        lblCiro = new DevExpress.XtraEditors.LabelControl();
        lblSiparis = new DevExpress.XtraEditors.LabelControl();
        lblIptal = new DevExpress.XtraEditors.LabelControl();
        chartYogunluk = new DevExpress.XtraCharts.ChartControl();
        chartEnCokSatanlar = new DevExpress.XtraCharts.ChartControl();
        layoutRoot = new DevExpress.XtraLayout.LayoutControlGroup();
        itemBaslangic = new DevExpress.XtraLayout.LayoutControlItem();
        itemBitis = new DevExpress.XtraLayout.LayoutControlItem();
        itemGoster = new DevExpress.XtraLayout.LayoutControlItem();
        itemGunSonu = new DevExpress.XtraLayout.LayoutControlItem();
        bosAlan = new DevExpress.XtraLayout.EmptySpaceItem();
        itemCiro = new DevExpress.XtraLayout.LayoutControlItem();
        itemSiparis = new DevExpress.XtraLayout.LayoutControlItem();
        itemIptal = new DevExpress.XtraLayout.LayoutControlItem();
        itemYogunluk = new DevExpress.XtraLayout.LayoutControlItem();
        itemEnCokSatanlar = new DevExpress.XtraLayout.LayoutControlItem();
        ((System.ComponentModel.ISupportInitialize)layoutControl).BeginInit();
        layoutControl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chartYogunluk).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chartEnCokSatanlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)layoutRoot).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemBaslangic).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemBitis).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemGoster).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemGunSonu).BeginInit();
        ((System.ComponentModel.ISupportInitialize)bosAlan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemCiro).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemSiparis).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemIptal).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemYogunluk).BeginInit();
        ((System.ComponentModel.ISupportInitialize)itemEnCokSatanlar).BeginInit();
        SuspendLayout();
        //
        // layoutControl
        //
        layoutControl.Controls.Add(dateBaslangic);
        layoutControl.Controls.Add(dateBitis);
        layoutControl.Controls.Add(btnGoster);
        layoutControl.Controls.Add(btnGunSonu);
        layoutControl.Controls.Add(lblCiro);
        layoutControl.Controls.Add(lblSiparis);
        layoutControl.Controls.Add(lblIptal);
        layoutControl.Controls.Add(chartYogunluk);
        layoutControl.Controls.Add(chartEnCokSatanlar);
        layoutControl.Dock = DockStyle.Fill;
        layoutControl.Location = new Point(0, 0);
        layoutControl.Name = "layoutControl";
        layoutControl.Root = layoutRoot;
        layoutControl.Size = new Size(1100, 700);
        layoutControl.TabIndex = 0;
        //
        // dateBaslangic
        //
        dateBaslangic.EditValue = null;
        dateBaslangic.Name = "dateBaslangic";
        dateBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBaslangic.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBaslangic.TabIndex = 0;
        //
        // dateBitis
        //
        dateBitis.EditValue = null;
        dateBitis.Name = "dateBitis";
        dateBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBitis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBitis.TabIndex = 1;
        //
        // btnGoster
        //
        btnGoster.ImageOptions.ImageUri.Uri = "Refresh";
        btnGoster.Name = "btnGoster";
        btnGoster.TabIndex = 2;
        btnGoster.Text = "Göster";
        btnGoster.Click += btnGoster_Click;
        //
        // btnGunSonu
        //
        btnGunSonu.ImageOptions.ImageUri.Uri = "Preview";
        btnGunSonu.ImageOptions.SvgImageSize = new Size(16, 16);
        btnGunSonu.Name = "btnGunSonu";
        btnGunSonu.TabIndex = 3;
        btnGunSonu.Text = "Gün Sonu Raporu";
        btnGunSonu.ToolTip = "Bitiş tarihindeki günün kapanış raporunu açar.";
        btnGunSonu.Click += btnGunSonu_Click;
        //
        // lblCiro
        //
        lblCiro.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblCiro.Appearance.Options.UseFont = true;
        lblCiro.Appearance.Options.UseTextOptions = true;
        lblCiro.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblCiro.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblCiro.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblCiro.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        lblCiro.Name = "lblCiro";
        lblCiro.Text = "Ciro";
        //
        // lblSiparis
        //
        lblSiparis.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblSiparis.Appearance.Options.UseFont = true;
        lblSiparis.Appearance.Options.UseTextOptions = true;
        lblSiparis.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblSiparis.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblSiparis.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblSiparis.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        lblSiparis.Name = "lblSiparis";
        lblSiparis.Text = "Kapanan sipariş";
        //
        // lblIptal
        //
        lblIptal.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblIptal.Appearance.Options.UseFont = true;
        lblIptal.Appearance.Options.UseTextOptions = true;
        lblIptal.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblIptal.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblIptal.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblIptal.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
        lblIptal.Name = "lblIptal";
        lblIptal.Text = "İptal edilen";
        //
        // chartYogunluk
        //
        chartYogunluk.EmptyChartText.Text = "Bu aralıkta sipariş yok.";
        chartYogunluk.Name = "chartYogunluk";
        chartYogunluk.Titles.Add(new DevExpress.XtraCharts.ChartTitle() { Text = "Saatlik yoğunluk (açılan sipariş)" });
        //
        // chartEnCokSatanlar
        //
        chartEnCokSatanlar.EmptyChartText.Text = "Bu aralıkta satış yok.";
        chartEnCokSatanlar.Name = "chartEnCokSatanlar";
        chartEnCokSatanlar.Titles.Add(new DevExpress.XtraCharts.ChartTitle() { Text = "En çok satan 5 ürün (adet)" });
        //
        // layoutRoot
        //
        layoutRoot.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
        layoutRoot.GroupBordersVisible = false;
        layoutRoot.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            itemBaslangic, itemBitis, itemGoster, itemGunSonu, bosAlan,
            itemCiro, itemSiparis, itemIptal,
            itemYogunluk, itemEnCokSatanlar });
        layoutRoot.Name = "layoutRoot";
        layoutRoot.Size = new Size(1100, 700);
        layoutRoot.TextVisible = false;
        //
        // itemBaslangic
        //
        itemBaslangic.Control = dateBaslangic;
        itemBaslangic.Location = new Point(0, 0);
        itemBaslangic.Name = "itemBaslangic";
        itemBaslangic.Size = new Size(260, 30);
        itemBaslangic.Text = "Başlangıç";
        //
        // itemBitis
        //
        itemBitis.Control = dateBitis;
        itemBitis.Location = new Point(260, 0);
        itemBitis.Name = "itemBitis";
        itemBitis.Size = new Size(260, 30);
        itemBitis.Text = "Bitiş";
        //
        // itemGoster
        //
        itemGoster.Control = btnGoster;
        itemGoster.Location = new Point(520, 0);
        itemGoster.Name = "itemGoster";
        itemGoster.Size = new Size(120, 30);
        itemGoster.TextVisible = false;
        //
        // itemGunSonu
        //
        itemGunSonu.Control = btnGunSonu;
        itemGunSonu.Location = new Point(640, 0);
        itemGunSonu.Name = "itemGunSonu";
        itemGunSonu.Size = new Size(160, 30);
        itemGunSonu.TextVisible = false;
        //
        // bosAlan
        //
        bosAlan.Location = new Point(800, 0);
        bosAlan.Name = "bosAlan";
        bosAlan.Size = new Size(280, 30);
        //
        // itemCiro
        //
        itemCiro.Control = lblCiro;
        itemCiro.Location = new Point(0, 30);
        itemCiro.Name = "itemCiro";
        itemCiro.Size = new Size(360, 70);
        itemCiro.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        itemCiro.MinSize = new Size(100, 70);
        itemCiro.MaxSize = new Size(0, 70);
        itemCiro.TextVisible = false;
        //
        // itemSiparis
        //
        itemSiparis.Control = lblSiparis;
        itemSiparis.Location = new Point(360, 30);
        itemSiparis.Name = "itemSiparis";
        itemSiparis.Size = new Size(360, 70);
        itemSiparis.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        itemSiparis.MinSize = new Size(100, 70);
        itemSiparis.MaxSize = new Size(0, 70);
        itemSiparis.TextVisible = false;
        //
        // itemIptal
        //
        itemIptal.Control = lblIptal;
        itemIptal.Location = new Point(720, 30);
        itemIptal.Name = "itemIptal";
        itemIptal.Size = new Size(360, 70);
        itemIptal.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
        itemIptal.MinSize = new Size(100, 70);
        itemIptal.MaxSize = new Size(0, 70);
        itemIptal.TextVisible = false;
        //
        // itemYogunluk
        //
        itemYogunluk.Control = chartYogunluk;
        itemYogunluk.Location = new Point(0, 100);
        itemYogunluk.Name = "itemYogunluk";
        itemYogunluk.Size = new Size(540, 580);
        itemYogunluk.TextVisible = false;
        //
        // itemEnCokSatanlar
        //
        itemEnCokSatanlar.Control = chartEnCokSatanlar;
        itemEnCokSatanlar.Location = new Point(540, 100);
        itemEnCokSatanlar.Name = "itemEnCokSatanlar";
        itemEnCokSatanlar.Size = new Size(540, 580);
        itemEnCokSatanlar.TextVisible = false;
        //
        // RaporForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 700);
        Controls.Add(layoutControl);
        IconOptions.ShowIcon = false;
        Name = "RaporForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Raporlar";
        Load += RaporForm_Load;
        ((System.ComponentModel.ISupportInitialize)layoutControl).EndInit();
        layoutControl.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBaslangic.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chartYogunluk).EndInit();
        ((System.ComponentModel.ISupportInitialize)chartEnCokSatanlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)layoutRoot).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemBaslangic).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemBitis).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemGoster).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemGunSonu).EndInit();
        ((System.ComponentModel.ISupportInitialize)bosAlan).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemCiro).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemSiparis).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemIptal).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemYogunluk).EndInit();
        ((System.ComponentModel.ISupportInitialize)itemEnCokSatanlar).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraLayout.LayoutControl layoutControl;
    private DevExpress.XtraLayout.LayoutControlGroup layoutRoot;
    private DevExpress.XtraEditors.DateEdit dateBaslangic;
    private DevExpress.XtraEditors.DateEdit dateBitis;
    private DevExpress.XtraEditors.SimpleButton btnGoster;
    private DevExpress.XtraEditors.SimpleButton btnGunSonu;
    private DevExpress.XtraEditors.LabelControl lblCiro;
    private DevExpress.XtraEditors.LabelControl lblSiparis;
    private DevExpress.XtraEditors.LabelControl lblIptal;
    private DevExpress.XtraCharts.ChartControl chartYogunluk;
    private DevExpress.XtraCharts.ChartControl chartEnCokSatanlar;
    private DevExpress.XtraLayout.LayoutControlItem itemBaslangic;
    private DevExpress.XtraLayout.LayoutControlItem itemBitis;
    private DevExpress.XtraLayout.LayoutControlItem itemGoster;
    private DevExpress.XtraLayout.LayoutControlItem itemGunSonu;
    private DevExpress.XtraLayout.EmptySpaceItem bosAlan;
    private DevExpress.XtraLayout.LayoutControlItem itemCiro;
    private DevExpress.XtraLayout.LayoutControlItem itemSiparis;
    private DevExpress.XtraLayout.LayoutControlItem itemIptal;
    private DevExpress.XtraLayout.LayoutControlItem itemYogunluk;
    private DevExpress.XtraLayout.LayoutControlItem itemEnCokSatanlar;
}
