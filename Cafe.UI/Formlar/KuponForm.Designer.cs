namespace Cafe.UI.Formlar;

partial class KuponForm
{
    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblKod = new DevExpress.XtraEditors.LabelControl();
        txtKod = new DevExpress.XtraEditors.TextEdit();
        lblOran = new DevExpress.XtraEditors.LabelControl();
        spinOran = new DevExpress.XtraEditors.SpinEdit();
        lblBitis = new DevExpress.XtraEditors.LabelControl();
        dateBitis = new DevExpress.XtraEditors.DateEdit();
        chkAktif = new DevExpress.XtraEditors.CheckEdit();
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).BeginInit();
        panelDuzenle.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spinOran.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).BeginInit();
        SuspendLayout();
        //
        // panelDuzenle
        //
        panelDuzenle.Controls.Add(chkAktif);
        panelDuzenle.Controls.Add(dateBitis);
        panelDuzenle.Controls.Add(lblBitis);
        panelDuzenle.Controls.Add(spinOran);
        panelDuzenle.Controls.Add(lblOran);
        panelDuzenle.Controls.Add(txtKod);
        panelDuzenle.Controls.Add(lblKod);
        //
        // lblKod
        //
        lblKod.Location = new Point(16, 20);
        lblKod.Name = "lblKod";
        lblKod.Size = new Size(62, 15);
        lblKod.TabIndex = 0;
        lblKod.Text = "Kupon kodu";
        //
        // txtKod
        //
        txtKod.Location = new Point(16, 42);
        txtKod.Name = "txtKod";
        txtKod.Properties.MaxLength = 20;
        txtKod.Size = new Size(285, 22);
        txtKod.TabIndex = 1;
        //
        // lblOran
        //
        lblOran.Location = new Point(16, 78);
        lblOran.Name = "lblOran";
        lblOran.Size = new Size(98, 15);
        lblOran.TabIndex = 2;
        lblOran.Text = "İndirim oranı (%)";
        //
        // spinOran
        //
        spinOran.EditValue = new decimal(new int[] { 10, 0, 0, 0 });
        spinOran.Location = new Point(16, 100);
        spinOran.Name = "spinOran";
        spinOran.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        spinOran.Properties.IsFloatValue = false;
        spinOran.Properties.MaskSettings.Set("mask", "N0");
        spinOran.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
        spinOran.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
        spinOran.Size = new Size(100, 22);
        spinOran.TabIndex = 3;
        //
        // lblBitis
        //
        lblBitis.Location = new Point(16, 136);
        lblBitis.Name = "lblBitis";
        lblBitis.Size = new Size(66, 15);
        lblBitis.TabIndex = 4;
        lblBitis.Text = "Bitiş tarihi";
        //
        // dateBitis
        //
        dateBitis.EditValue = null;
        dateBitis.Location = new Point(16, 158);
        dateBitis.Name = "dateBitis";
        dateBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBitis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dateBitis.Size = new Size(160, 22);
        dateBitis.TabIndex = 5;
        //
        // chkAktif
        //
        chkAktif.Location = new Point(16, 196);
        chkAktif.Name = "chkAktif";
        chkAktif.Properties.Caption = "Aktif";
        chkAktif.Size = new Size(100, 20);
        chkAktif.TabIndex = 6;
        //
        // KuponForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Name = "KuponForm";
        Text = "Kuponlar";
        ((System.ComponentModel.ISupportInitialize)panelDuzenle).EndInit();
        panelDuzenle.ResumeLayout(false);
        panelDuzenle.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtKod.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spinOran.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dateBitis.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkAktif.Properties).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.LabelControl lblKod;
    private DevExpress.XtraEditors.TextEdit txtKod;
    private DevExpress.XtraEditors.LabelControl lblOran;
    private DevExpress.XtraEditors.SpinEdit spinOran;
    private DevExpress.XtraEditors.LabelControl lblBitis;
    private DevExpress.XtraEditors.DateEdit dateBitis;
    private DevExpress.XtraEditors.CheckEdit chkAktif;
}
