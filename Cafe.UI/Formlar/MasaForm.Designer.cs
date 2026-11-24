namespace Cafe.UI.Formlar;

partial class MasaForm
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblNo = new DevExpress.XtraEditors.LabelControl();
        spinNo = new DevExpress.XtraEditors.SpinEdit();
        lblKapasite = new DevExpress.XtraEditors.LabelControl();
        spinKapasite = new DevExpress.XtraEditors.SpinEdit();
        lblDurum = new DevExpress.XtraEditors.LabelControl();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).BeginInit();
        panelDuzenle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)spinNo.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinKapasite.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        SuspendLayout();
        //
        // panelDuzenle
        //
        panelDuzenle.Controls.Add(chkAktif);
        panelDuzenle.Controls.Add(lblDurum);
        panelDuzenle.Controls.Add(spinKapasite);
        panelDuzenle.Controls.Add(lblKapasite);
        panelDuzenle.Controls.Add(spinNo);
        panelDuzenle.Controls.Add(lblNo);
        //
        // lblNo
        //
        lblNo.Location = new Point(16, 20);
        lblNo.Name = "lblNo";
        lblNo.Size = new Size(68, 15);
        lblNo.TabIndex = 0;
        lblNo.Text = "Masa numarası";
        //
        // spinNo
        //
        spinNo.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinNo.Location = new Point(16, 42);
        spinNo.Name = "spinNo";
        spinNo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinNo.Properties.IsFloatValue = false;
        spinNo.Properties.MaskSettings.Set("mask", "N0");
        spinNo.Properties.MaxValue = new decimal(new int[] { 999, 0, 0, 0 });
        spinNo.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinNo.Size = new Size(100, 22);
        spinNo.TabIndex = 1;
        //
        // lblKapasite
        //
        lblKapasite.Location = new Point(16, 78);
        lblKapasite.Name = "lblKapasite";
        lblKapasite.Size = new Size(110, 15);
        lblKapasite.TabIndex = 2;
        lblKapasite.Text = "Kapasite (kişi)";
        //
        // spinKapasite
        //
        spinKapasite.EditValue = new decimal(new int[] { 4, 0, 0, 0 });
        spinKapasite.Location = new Point(16, 100);
        spinKapasite.Name = "spinKapasite";
        spinKapasite.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinKapasite.Properties.IsFloatValue = false;
        spinKapasite.Properties.MaskSettings.Set("mask", "N0");
        spinKapasite.Properties.MaxValue = new decimal(new int[] { 20, 0, 0, 0 });
        spinKapasite.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinKapasite.Size = new Size(100, 22);
        spinKapasite.TabIndex = 3;
        //
        // lblDurum
        //
        lblDurum.Location = new Point(16, 136);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(80, 15);
        lblDurum.TabIndex = 4;
        lblDurum.Text = "Durum: Boş";
        //
        // chkAktif
        //
        chkAktif.Location = new Point(16, 166);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif";
        chkAktif.Size = new Size(100, 20);
        chkAktif.TabIndex = 5;
        //
        // MasaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Name = "MasaForm";
        Text = "Masalar";
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).EndInit();
        panelDuzenle.ResumeLayout(false);
        panelDuzenle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)spinNo.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinKapasite.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblNo;
    private DevExpress.XtraEditors.SpinEdit spinNo;
    private DevExpress.XtraEditors.LabelControl lblKapasite;
    private DevExpress.XtraEditors.SpinEdit spinKapasite;
    private DevExpress.XtraEditors.LabelControl lblDurum;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
}
