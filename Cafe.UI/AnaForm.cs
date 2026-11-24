using Cafe.Models.Entities;
using Cafe.Models.Enums;
using Cafe.UI.Formlar;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;

namespace Cafe.UI;

/// <summary>
/// Ana ekran: üstte Ribbon menü, ortada masa planı. Masalar duruma göre renklenir.
/// </summary>
public partial class AnaForm : RibbonForm
{
    public AnaForm()
    {
        InitializeComponent();
    }

    private void AnaForm_Load(object sender, EventArgs e)
    {
        MasaPlaniniYukle();
    }

    /// <summary>Aktif masaları veritabanından okuyup kutucuk olarak dizer.</summary>
    public void MasaPlaniniYukle()
    {
        tileGroupMasalar.Items.Clear();

        try
        {
            using var context = Uygulama.YeniContext();
            List<Masa> masalar = context.Masalar
                .Where(m => m.Aktif)
                .OrderBy(m => m.No)
                .ToList();

            foreach (Masa masa in masalar)
            {
                tileGroupMasalar.Items.Add(MasaKutucuguOlustur(masa));
            }

            int dolu = masalar.Count(m => m.Durum != MasaDurumu.Bos);
            barStaticDurum.Caption = $"Toplam {masalar.Count} masa, {dolu} dolu";
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show("Masalar yüklenemedi.\n\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static TileItem MasaKutucuguOlustur(Masa masa)
    {
        var kutucuk = new TileItem
        {
            ItemSize = TileItemSize.Medium,
            Tag = masa.Id
        };

        kutucuk.Elements.Add(new TileItemElement
        {
            Text = $"Masa {masa.No}",
            TextAlignment = TileItemContentAlignment.TopLeft
        });
        kutucuk.Elements.Add(new TileItemElement
        {
            Text = DurumMetni(masa.Durum),
            TextAlignment = TileItemContentAlignment.BottomLeft
        });
        kutucuk.Elements.Add(new TileItemElement
        {
            // Durum yazısı uzun olabildiği için ("Hesap bekliyor") kapasite üst köşede.
            Text = $"{masa.Kapasite} kişilik",
            TextAlignment = TileItemContentAlignment.TopRight
        });

        kutucuk.AppearanceItem.Normal.BackColor = DurumRengi(masa.Durum);
        kutucuk.AppearanceItem.Normal.BorderColor = DurumRengi(masa.Durum);
        kutucuk.AppearanceItem.Normal.ForeColor = Color.White;
        return kutucuk;
    }

    private static string DurumMetni(MasaDurumu durum) => durum switch
    {
        MasaDurumu.Dolu => "Dolu",
        MasaDurumu.HesapBekliyor => "Hesap bekliyor",
        _ => "Boş"
    };

    private static Color DurumRengi(MasaDurumu durum) => durum switch
    {
        MasaDurumu.Dolu => Color.FromArgb(214, 69, 65),
        MasaDurumu.HesapBekliyor => Color.FromArgb(230, 145, 30),
        _ => Color.FromArgb(46, 150, 90)
    };

    private void tileControlMasalar_ItemClick(object sender, TileItemEventArgs e)
    {
        int masaId = (int)e.Item.Tag;
        using (var form = new SiparisForm(masaId))
        {
            form.ShowDialog(this);
        }

        // Sipariş ekranında masa dolmuş ya da boşalmış olabilir.
        MasaPlaniniYukle();
    }

    private void barButtonMasaPlaniYenile_ItemClick(object sender, ItemClickEventArgs e)
    {
        MasaPlaniniYukle();
    }

    private void barButtonKategoriler_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new KategoriForm();
        form.ShowDialog(this);
    }

    private void barButtonKuponlar_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new KuponForm();
        form.ShowDialog(this);
    }

    private void barButtonMusteriler_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new MusteriForm();
        form.ShowDialog(this);
    }

    private void barButtonPersonel_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new PersonelForm();
        form.ShowDialog(this);
    }

    private void barButtonMasalar_ItemClick(object sender, ItemClickEventArgs e)
    {
        using (var form = new MasaForm())
        {
            form.ShowDialog(this);
        }

        // Masa eklenmiş ya da kaldırılmış olabilir.
        MasaPlaniniYukle();
    }

    private void barButtonUrunler_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new UrunForm();
        form.ShowDialog(this);
    }

    private void barButtonMalzemeler_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var form = new MalzemeForm();
        form.ShowDialog(this);
    }
}
