using Cafe.Business.Odemeler;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

public class OdemeYontemiTests
{
    [Fact]
    public void Nakitte_Fazla_Verilen_Para_Ustu_Olarak_Doner()
    {
        OdemeSonucu sonuc = new NakitOdeme().Hesapla(kalanTutar: 72, verilenTutar: 100);

        Assert.Equal(72, sonuc.SayilanTutar);
        Assert.Equal(28, sonuc.ParaUstu);
    }

    [Fact]
    public void Nakitte_Eksik_Verilen_Kismi_Odeme_Sayilir()
    {
        OdemeSonucu sonuc = new NakitOdeme().Hesapla(kalanTutar: 72, verilenTutar: 50);

        Assert.Equal(50, sonuc.SayilanTutar);
        Assert.Equal(0, sonuc.ParaUstu);
    }

    [Fact]
    public void Kartta_Fazla_Odeme_Reddedilir()
    {
        Assert.Throws<GecersizOdemeException>(() => new KartOdeme().Hesapla(kalanTutar: 72, verilenTutar: 100));
    }

    [Fact]
    public void Kartta_Tam_Tutar_Kabul_Edilir()
    {
        OdemeSonucu sonuc = new KartOdeme().Hesapla(kalanTutar: 72, verilenTutar: 72);

        Assert.Equal(72, sonuc.SayilanTutar);
        Assert.Equal(0, sonuc.ParaUstu);
    }

    [Fact]
    public void Sifir_Ya_Da_Negatif_Tutar_Kabul_Edilmez()
    {
        // İki yöntem de aynı arayüz üzerinden deneniyor.
        var yontemler = new List<IOdemeYontemi> { new NakitOdeme(), new KartOdeme() };

        foreach (IOdemeYontemi yontem in yontemler)
        {
            Assert.Throws<GecersizOdemeException>(() => yontem.Hesapla(50, 0));
            Assert.Throws<GecersizOdemeException>(() => yontem.Hesapla(50, -10));
        }
    }
}
