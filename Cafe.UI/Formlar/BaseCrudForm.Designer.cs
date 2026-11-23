namespace Cafe.UI.Formlar;

partial class BaseCrudForm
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
        panelUst = new DevExpress.XtraEditors.PanelControl();
        btnYenile = new DevExpress.XtraEditors.SimpleButton();
        btnSil = new DevExpress.XtraEditors.SimpleButton();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        btnYeni = new DevExpress.XtraEditors.SimpleButton();
        gridKayitlar = new DevExpress.XtraGrid.GridControl();
        gridViewKayitlar = new DevExpress.XtraGrid.Views.Grid.GridView();
        panelDuzenle = new DevExpress.XtraEditors.PanelControl();
        dxValidationProvider = new DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider(components);
        ((System.ComponentModel.ISupportInitialize)panelUst).BeginInit();
        panelUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridKayitlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridViewKayitlar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dxValidationProvider).BeginInit();
        SuspendLayout();
        //
        // panelUst
        //
        panelUst.Controls.Add(btnYenile);
        panelUst.Controls.Add(btnSil);
        panelUst.Controls.Add(btnKaydet);
        panelUst.Controls.Add(btnYeni);
        panelUst.Dock = DockStyle.Top;
        panelUst.Location = new Point(0, 0);
        panelUst.Name = "panelUst";
        panelUst.Size = new Size(900, 48);
        panelUst.TabIndex = 0;
        //
        // btnYeni
        //
        btnYeni.ImageOptions.ImageUri.Uri = "New;Size16x16";
        btnYeni.Location = new Point(10, 10);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(100, 28);
        btnYeni.TabIndex = 0;
        btnYeni.Text = "Yeni";
        btnYeni.Click += btnYeni_Click;
        //
        // btnKaydet
        //
        btnKaydet.ImageOptions.ImageUri.Uri = "Save;Size16x16";
        btnKaydet.Location = new Point(116, 10);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(100, 28);
        btnKaydet.TabIndex = 1;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnSil
        //
        btnSil.ImageOptions.ImageUri.Uri = "Delete;Size16x16";
        btnSil.Location = new Point(222, 10);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(100, 28);
        btnSil.TabIndex = 2;
        btnSil.Text = "Sil";
        btnSil.Click += btnSil_Click;
        //
        // btnYenile
        //
        btnYenile.ImageOptions.ImageUri.Uri = "Refresh;Size16x16";
        btnYenile.Location = new Point(328, 10);
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(100, 28);
        btnYenile.TabIndex = 3;
        btnYenile.Text = "Yenile";
        btnYenile.Click += btnYenile_Click;
        //
        // gridKayitlar
        //
        gridKayitlar.Dock = DockStyle.Fill;
        gridKayitlar.Location = new Point(0, 48);
        gridKayitlar.MainView = gridViewKayitlar;
        gridKayitlar.Name = "gridKayitlar";
        gridKayitlar.Size = new Size(580, 452);
        gridKayitlar.TabIndex = 1;
        gridKayitlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewKayitlar });
        //
        // gridViewKayitlar
        //
        gridViewKayitlar.GridControl = gridKayitlar;
        gridViewKayitlar.Name = "gridViewKayitlar";
        gridViewKayitlar.OptionsBehavior.Editable = false;
        gridViewKayitlar.OptionsView.ShowGroupPanel = false;
        gridViewKayitlar.OptionsView.ShowAutoFilterRow = true;
        gridViewKayitlar.FocusedRowChanged += gridViewKayitlar_FocusedRowChanged;
        //
        // panelDuzenle
        //
        panelDuzenle.Dock = DockStyle.Right;
        panelDuzenle.Location = new Point(580, 48);
        panelDuzenle.Name = "panelDuzenle";
        panelDuzenle.Size = new Size(320, 452);
        panelDuzenle.TabIndex = 2;
        //
        // dxValidationProvider
        //
        dxValidationProvider.ValidationMode = DevExpress.XtraEditors.DXErrorProvider.ValidationMode.Manual;
        //
        // BaseCrudForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Controls.Add(gridKayitlar);
        Controls.Add(panelDuzenle);
        Controls.Add(panelUst);
        Name = "BaseCrudForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tanımlar";
        Load += BaseCrudForm_Load;
        ((System.ComponentModel.ISupportInitialize)panelUst).EndInit();
        panelUst.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridKayitlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridViewKayitlar).EndInit();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).EndInit();
        ((System.ComponentModel.ISupportInitialize)dxValidationProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.PanelControl panelUst;
    private DevExpress.XtraEditors.SimpleButton btnYeni;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
    private DevExpress.XtraEditors.SimpleButton btnSil;
    private DevExpress.XtraEditors.SimpleButton btnYenile;
    protected DevExpress.XtraGrid.GridControl gridKayitlar;
    protected DevExpress.XtraGrid.Views.Grid.GridView gridViewKayitlar;
    protected DevExpress.XtraEditors.PanelControl panelDuzenle;
    protected DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider dxValidationProvider;
}
