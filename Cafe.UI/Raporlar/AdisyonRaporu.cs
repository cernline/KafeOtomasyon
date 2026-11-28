using Cafe.Models.Entities;
using Cafe.Models.Enums;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;

namespace Cafe.UI.Raporlar;

/// <summary>
/// Masaya verilen adisyon fişi. 80 mm rulo kâğıt genişliğinde, uzunluğu
/// kalem sayısına göre uzar. Tutarlar siparişte hesaplanmış hâliyle yazılır.
/// </summary>
public class AdisyonRaporu : BasitRapor
{
    public AdisyonRaporu(Siparis siparis, string personelAdi)
    {
        // 80 mm = 3,15 inç; rapor birimi inçin yüzde biri.
        PaperKind = DXPaperKind.Custom;
        PageWidth = 315;
        PageHeight = 1000;
        RollPaper = true;
        Margins = new DXMargins(12, 12, 12, 12);

        DisplayName = $"Adisyon {siparis.Id}";
        ExportOptions.PrintPreview.DefaultFileName = $"adisyon-{siparis.Id}";

        Yazi("ADİSYON", 14F, true, TextAlignment.MiddleCenter);
        Bosluk(4);
        IkiliSatir($"Masa {siparis.Masa?.No}", $"Sipariş #{siparis.Id}");
        IkiliSatir("Tarih", $"{siparis.Acilis:dd.MM.yyyy HH:mm}");
        IkiliSatir("Garson", personelAdi);
        if (siparis.Durum == SiparisDurumu.Iptal)
            Yazi("İPTAL EDİLDİ", 10F, true, TextAlignment.MiddleCenter);
        Cizgi();

        var satirlar = new List<string[]>();
        foreach (SiparisKalemi kalem in siparis.Kalemler)
        {
            satirlar.Add(new[]
            {
                kalem.Urun?.Ad ?? "",
                kalem.Adet.ToString(),
                kalem.BirimFiyat.ToString("N2"),
                kalem.Tutar.ToString("N2")
            });
        }
        Tablo(new[] { "Ürün", "Adet", "Fiyat", "Tutar" }, new[] { 2.4F, 0.7F, 1.1F, 1.2F },
              satirlar, "Siparişte ürün yok.", kenarli: false);
        Cizgi();

        IkiliSatir("Ara toplam", siparis.AraToplam.ToString("N2"));
        if (siparis.Indirim > 0)
        {
            string kupon = siparis.Kupon != null ? $" ({siparis.Kupon.Kod})" : "";
            IkiliSatir("İndirim" + kupon, "-" + siparis.Indirim.ToString("N2"));
        }
        IkiliSatir("KDV (dahil)", siparis.Kdv.ToString("N2"));
        IkiliSatir("TOPLAM", siparis.Toplam.ToString("N2") + " ₺", kalin: true, boyut: 12F);

        if (siparis.Odemeler.Count > 0)
        {
            Bosluk(4);
            foreach (Odeme odeme in siparis.Odemeler)
            {
                string yontem = odeme.Yontem == OdemeYontemi.Kart ? "Kart" : "Nakit";
                IkiliSatir($"Ödeme ({yontem})", odeme.Tutar.ToString("N2"));
            }
            if (siparis.KalanTutar > 0)
                IkiliSatir("Kalan", siparis.KalanTutar.ToString("N2"), kalin: true);
        }

        Cizgi();
        Yazi("Bizi tercih ettiğiniz için teşekkür ederiz.", 8F, false, TextAlignment.MiddleCenter);
        Bitir();
    }
}
