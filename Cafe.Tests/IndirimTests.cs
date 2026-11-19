using Cafe.Business;
using Cafe.Business.Indirimler;
using Cafe.Models.Entities;

namespace Cafe.Tests;

public class IndirimTests
{
    // Happy hour 15:00 - 17:00, %20; KDV %10.
    private readonly KafeAyarlari _ayarlar = new KafeAyarlari();

    [Fact]
    public void Indirim_Yoksa_Toplam_AraToplama_Esittir()
    {
        var siparis = SiparisOlustur(saat: 10, tutar: 100);

        new IndirimServisi(_ayarlar).TutarlariHesapla(siparis);

        Assert.Equal(100, siparis.AraToplam);
        Assert.Equal(0, siparis.Indirim);
        Assert.Equal(100, siparis.Toplam);
    }

    [Fact]
    public void Happy_Hour_Saatinde_Acilan_Sipariste_Yuzde_Yirmi_Indirim_Olur()
    {
        var siparis = SiparisOlustur(saat: 16, tutar: 100);

        new IndirimServisi(_ayarlar).TutarlariHesapla(siparis);

        Assert.Equal(80, siparis.Toplam);
        Assert.Equal(20, siparis.Indirim);
    }

    [Fact]
    public void Happy_Hour_Bitis_Saati_Dahil_Degildir()
    {
        var siparis = SiparisOlustur(saat: 17, tutar: 100);

        new IndirimServisi(_ayarlar).TutarlariHesapla(siparis);

        Assert.Equal(100, siparis.Toplam);
    }

    [Fact]
    public void Once_Happy_Hour_Sonra_Kupon_Uygulanir()
    {
        // 100 TL -> happy hour %20 -> 80 TL -> kupon %10 -> 72 TL
        var siparis = SiparisOlustur(saat: 16, tutar: 100);
        siparis.Kupon = new Kupon { Kod = "TEST10", Oran = 0.10m, BitisTarihi = DateTime.Today.AddDays(1) };

        new IndirimServisi(_ayarlar).TutarlariHesapla(siparis);

        Assert.Equal(100, siparis.AraToplam);
        Assert.Equal(72, siparis.Toplam);
        Assert.Equal(28, siparis.Indirim);
    }

    [Fact]
    public void Indirim_Dokumu_Her_Kuralin_Tutarini_Ayri_Verir()
    {
        var siparis = SiparisOlustur(saat: 16, tutar: 100);
        siparis.Kupon = new Kupon { Kod = "TEST10", Oran = 0.10m, BitisTarihi = DateTime.Today.AddDays(1) };

        Dictionary<string, decimal> dokum = new IndirimServisi(_ayarlar).IndirimDokumu(siparis);

        Assert.Equal(20, dokum["Happy Hour"]);
        Assert.Equal(8, dokum["Kupon"]);
    }

    [Fact]
    public void Kdv_Toplamin_Icinden_Ayrilir()
    {
        // KDV dahil 110 TL, oran %10 -> KDV 10 TL
        var siparis = SiparisOlustur(saat: 10, tutar: 110);

        new IndirimServisi(_ayarlar).TutarlariHesapla(siparis);

        Assert.Equal(10, siparis.Kdv);
        Assert.Equal(110, siparis.Toplam);
    }

    private static Siparis SiparisOlustur(int saat, decimal tutar)
    {
        var siparis = new Siparis { Acilis = new DateTime(2026, 11, 19, saat, 0, 0) };
        siparis.Kalemler.Add(new SiparisKalemi { Adet = 1, BirimFiyat = tutar });
        return siparis;
    }
}
