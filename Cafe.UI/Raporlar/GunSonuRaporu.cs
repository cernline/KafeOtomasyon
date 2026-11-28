using System.Globalization;
using Cafe.Business.Raporlar;
using Cafe.Models.Entities;
using Cafe.Models.Enums;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace Cafe.UI.Raporlar;

/// <summary>
/// Gün sonu (günlük kapanış) raporu, A4. Bütün rakamlar RaporServisi.GunSonu'dan
/// gelen GunSonuOzeti nesnesinden okunur; burada hesap yapılmaz.
/// </summary>
public class GunSonuRaporu : BasitRapor
{
    private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

    public GunSonuRaporu(GunSonuOzeti ozet)
    {
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(60, 60, 50, 50);

        DisplayName = $"Gün sonu {ozet.Gun:dd.MM.yyyy}";
        ExportOptions.PrintPreview.DefaultFileName = $"gun-sonu-{ozet.Gun:yyyy-MM-dd}";
        ExportOptions.Pdf.DocumentOptions.Title = DisplayName;

        Yazi("Gün Sonu Raporu", 18F, true);
        Yazi(ozet.Gun.ToString("d MMMM yyyy, dddd", Turkce), 11F);
        Cizgi();

        Tablo(new[] { "Kapanan sipariş", "İptal edilen", "Ciro (iptaller hariç)" },
              new[] { 1F, 1F, 1.4F },
              new List<string[]>
              {
                  new[] { ozet.KapananSiparisSayisi.ToString(), ozet.IptalSayisi.ToString(), ozet.Ciro.ToString("N2") + " ₺" }
              },
              "");
        Bosluk(16);

        Bolum("Ödeme yöntemine göre");
        var odemeler = new List<string[]>();
        foreach (OdemeDagilimi d in ozet.OdemeDagilimlari)
        {
            string yontem = d.Yontem == OdemeYontemi.Kart ? "Kart" : "Nakit";
            odemeler.Add(new[] { yontem, d.OdemeSayisi.ToString(), d.Tutar.ToString("N2") });
        }
        if (odemeler.Count > 0)
        {
            odemeler.Add(new[] { "Toplam", ozet.OdemeDagilimlari.Sum(d => d.OdemeSayisi).ToString(),
                                 ozet.OdemeDagilimlari.Sum(d => d.Tutar).ToString("N2") });
        }
        Tablo(new[] { "Yöntem", "Ödeme sayısı", "Tutar (₺)" }, new[] { 2F, 1F, 1.2F },
              odemeler, "Bu gün ödeme alınmadı.");
        Bosluk(16);

        Bolum("En çok satan 5 ürün");
        var urunler = new List<string[]>();
        for (int i = 0; i < ozet.EnCokSatanlar.Count; i++)
        {
            UrunSatisi u = ozet.EnCokSatanlar[i];
            urunler.Add(new[] { $"{i + 1}. {u.UrunAdi}", u.Adet.ToString(), u.Tutar.ToString("N2") });
        }
        Tablo(new[] { "Ürün", "Adet", "Tutar (₺, indirimsiz)" }, new[] { 2F, 1F, 1.2F },
              urunler, "Bu gün satış yok.");
        Bosluk(16);

        Bolum("Günün fire hareketleri");
        var fireler = new List<string[]>();
        foreach (FireOzeti f in ozet.Fireler)
        {
            fireler.Add(new[] { f.MalzemeAdi, f.KayitSayisi.ToString(), $"{f.Miktar:0.##} {f.Birim}" });
        }
        Tablo(new[] { "Malzeme", "Kayıt sayısı", "Fire miktarı" }, new[] { 2F, 1F, 1.2F },
              fireler, "Bu gün fire kaydı yok.");
        Bosluk(16);

        Bolum("Kritik stok listesi");
        var kritikler = new List<string[]>();
        foreach (Malzeme m in ozet.KritikStoklar)
        {
            kritikler.Add(new[] { m.Ad, $"{m.StokMiktari:0.##} {m.Birim}", $"{m.KritikSeviye:0.##} {m.Birim}" });
        }
        Tablo(new[] { "Malzeme", "Stok", "Kritik seviye" }, new[] { 2F, 1F, 1.2F },
              kritikler, "Kritik seviyede malzeme yok.");

        Bitir();
        SayfaAltiEkle();
    }

    /// <summary>Bölüm başlığı.</summary>
    private void Bolum(string baslik)
    {
        Yazi(baslik, 11F, true);
        Bosluk(2);
    }

    /// <summary>Her sayfanın altına hazırlanma zamanı ve sayfa numarası yazılır.</summary>
    private void SayfaAltiEkle()
    {
        var alt = new PageFooterBand { HeightF = 30 };
        alt.Controls.Add(new XRLabel
        {
            Text = $"Hazırlanma: {DateTime.Now:dd.MM.yyyy HH:mm}",
            Font = new DXFont(YaziTipi, 8F),
            ForeColor = Color.Gray,
            LocationF = new PointF(0, 8),
            SizeF = new SizeF(Genislik / 2, 18)
        });
        alt.Controls.Add(new XRPageInfo
        {
            TextFormatString = "Sayfa {0} / {1}",
            PageInfo = PageInfo.NumberOfTotal,
            Font = new DXFont(YaziTipi, 8F),
            ForeColor = Color.Gray,
            TextAlignment = TextAlignment.MiddleRight,
            LocationF = new PointF(Genislik / 2, 8),
            SizeF = new SizeF(Genislik / 2, 18)
        });
        Bands.Add(alt);
    }
}
