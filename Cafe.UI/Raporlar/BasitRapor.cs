using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace Cafe.UI.Raporlar;

/// <summary>
/// Kodla kurulan raporların ortak parçası. Rapor tek bir Detail bandından oluşur;
/// yazılar ve tablolar yukarıdan aşağıya eklenir. _y bir sonraki parçanın
/// konacağı yüksekliktir. Veri bağlama yok, değerler doğrudan yazılır.
/// </summary>
public class BasitRapor : XtraReport
{
    protected const string YaziTipi = "Segoe UI";
    private const float SatirYuksekligi = 20;

    protected readonly DetailBand Detay = new DetailBand();
    private float _y;

    protected BasitRapor()
    {
        Bands.Add(Detay);
        Font = new DXFont(YaziTipi, 9F);
    }

    /// <summary>Kenar boşlukları çıktıktan sonra kalan yazılabilir genişlik.</summary>
    protected float Genislik => PageWidth - Margins.Left - Margins.Right;

    /// <summary>Tam genişlikte bir yazı satırı ekler.</summary>
    protected void Yazi(string metin, float boyut = 9F, bool kalin = false,
                        TextAlignment hiza = TextAlignment.MiddleLeft)
    {
        var etiket = new XRLabel
        {
            Text = metin,
            Font = new DXFont(YaziTipi, boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
            TextAlignment = hiza,
            WordWrap = true,
            CanGrow = true,
            Padding = new PaddingInfo(2, 2, 0, 0),
            LocationF = new PointF(0, _y),
            SizeF = new SizeF(Genislik, boyut * 2 + 4)
        };
        Detay.Controls.Add(etiket);
        _y += etiket.HeightF;
    }

    /// <summary>Solda açıklama, sağda tutar olan satır (toplamlar için).</summary>
    protected void IkiliSatir(string sol, string sag, bool kalin = false, float boyut = 9F)
    {
        DXFont yazi = new DXFont(YaziTipi, boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular);
        float yukseklik = boyut * 2 + 4;

        Detay.Controls.Add(new XRLabel
        {
            Text = sol,
            Font = yazi,
            TextAlignment = TextAlignment.MiddleLeft,
            LocationF = new PointF(0, _y),
            SizeF = new SizeF(Genislik * 0.6F, yukseklik)
        });
        Detay.Controls.Add(new XRLabel
        {
            Text = sag,
            Font = yazi,
            TextAlignment = TextAlignment.MiddleRight,
            LocationF = new PointF(Genislik * 0.6F, _y),
            SizeF = new SizeF(Genislik * 0.4F, yukseklik)
        });
        _y += yukseklik;
    }

    /// <summary>Boş dikey alan bırakır.</summary>
    protected void Bosluk(float yukseklik = 10)
    {
        _y += yukseklik;
    }

    /// <summary>Tam genişlikte yatay çizgi.</summary>
    protected void Cizgi()
    {
        Detay.Controls.Add(new XRLine
        {
            LocationF = new PointF(0, _y),
            SizeF = new SizeF(Genislik, 6),
            LineWidth = 1
        });
        _y += 8;
    }

    /// <summary>
    /// Başlık satırı gri, ilk sütun sola, diğer sütunlar sağa yaslı bir tablo ekler.
    /// Satır yoksa tablo yerine bosMetin yazılır.
    /// </summary>
    protected void Tablo(string[] basliklar, float[] agirliklar, List<string[]> satirlar,
                         string bosMetin, bool kenarli = true)
    {
        if (satirlar.Count == 0)
        {
            Yazi(bosMetin, 9F, false, TextAlignment.MiddleLeft);
            return;
        }

        var tablo = new XRTable
        {
            LocationF = new PointF(0, _y),
            SizeF = new SizeF(Genislik, SatirYuksekligi * (satirlar.Count + 1)),
            Borders = kenarli ? BorderSide.All : BorderSide.None,
            BorderColor = Color.Silver
        };

        tablo.BeginInit();
        XRTableRow baslik = Satir(basliklar, agirliklar, true);
        baslik.BackColor = Color.Gainsboro;
        tablo.Rows.Add(baslik);
        foreach (string[] satir in satirlar)
        {
            tablo.Rows.Add(Satir(satir, agirliklar, false));
        }
        tablo.EndInit();

        Detay.Controls.Add(tablo);
        _y += tablo.HeightF;
    }

    private static XRTableRow Satir(string[] hucreler, float[] agirliklar, bool kalin)
    {
        var satir = new XRTableRow { HeightF = SatirYuksekligi };
        for (int i = 0; i < hucreler.Length; i++)
        {
            satir.Cells.Add(new XRTableCell
            {
                Text = hucreler[i],
                Weight = agirliklar[i],
                Font = new DXFont(YaziTipi, 9F, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
                TextAlignment = i == 0 ? TextAlignment.MiddleLeft : TextAlignment.MiddleRight,
                Padding = new PaddingInfo(4, 4, 0, 0)
            });
        }
        return satir;
    }

    /// <summary>Bütün parçalar eklendikten sonra bant yüksekliğini ayarlar.</summary>
    protected void Bitir()
    {
        Detay.HeightF = _y;
    }
}
