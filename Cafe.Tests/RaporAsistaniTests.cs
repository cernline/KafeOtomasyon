using Cafe.Business;
using Cafe.Business.Odemeler;
using Cafe.Business.YapayZeka;
using Cafe.Models.Entities;
using Cafe.Models.Exceptions;

namespace Cafe.Tests;

/// <summary>
/// Rapor asistanının doğrulama kuralları: yapay zekanın niyeti sınır dışıysa soru
/// anlaşılmadı sayılır, hesap RaporServisi'nden gelir, özetteki sayılar hesapla uyuşmalıdır.
/// </summary>
public class RaporAsistaniTests : IDisposable
{
    private static readonly DateTime Bugun = new DateTime(2026, 11, 20);

    private readonly TestVeritabani _db;
    private readonly SiparisServisi _siparisServisi;
    private readonly SahteAiService _ai;
    private readonly RaporAsistani _asistan;
    private DateTime _saat = Bugun.AddHours(10);

    public RaporAsistaniTests()
    {
        _db = new TestVeritabani(seedYukle: true);
        _siparisServisi = new SiparisServisi(_db.Context, new KafeAyarlari(), () => _saat);
        _ai = new SahteAiService();
        _asistan = new RaporAsistani(_db.Context, _ai);
    }

    public void Dispose() => _db.Dispose();

    // ---------- Niyetin doğrulanması ----------

    [Theory]
    [InlineData(RaporTuru.EnCokSatan, 0, 5)]
    [InlineData(RaporTuru.EnCokSatan, 91, 5)]
    [InlineData(RaporTuru.GunlukCiro, 7, 0)]
    [InlineData(RaporTuru.GunlukCiro, 7, 21)]
    [InlineData(RaporTuru.Bilinmiyor, 7, 5)]
    [InlineData((RaporTuru)99, 7, 5)]
    public void Sinir_Disi_Ya_Da_Bilinmeyen_Niyet_Gecersizdir(RaporTuru tur, int gun, int limit)
    {
        var niyet = new RaporNiyeti { Tur = tur, GunSayisi = gun, Limit = limit };

        Assert.False(RaporAsistani.NiyetGecerliMi(niyet));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(90, 20)]
    public void Sinirdaki_Niyet_Gecerlidir(int gun, int limit)
    {
        var niyet = new RaporNiyeti { Tur = RaporTuru.EnCokSatan, GunSayisi = gun, Limit = limit };

        Assert.True(RaporAsistani.NiyetGecerliMi(niyet));
    }

    [Fact]
    public void Bos_Niyet_Gecersizdir()
    {
        Assert.False(RaporAsistani.NiyetGecerliMi(null));
    }

    [Fact]
    public async Task Sinir_Disi_Niyette_Anlayamadim_Der_Ve_Ozet_Istemez()
    {
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.EnCokSatan, GunSayisi = 365, Limit = 5 };

        var sonuc = await _asistan.CevaplaAsync("Geçen yıl en çok ne sattık?", Bugun);

        Assert.False(sonuc.Anlasildi);
        Assert.Equal(RaporAsistani.AnlasilamadiMesaji, sonuc.Cevap);
        Assert.Empty(sonuc.Satirlar);
        Assert.Null(_ai.GonderilenSonuc);
    }

    [Fact]
    public async Task Gecersiz_Yapay_Zeka_Cevabinda_Anlayamadim_Der()
    {
        _ai.NiyetHatasi = new AiYanitiGecersizException("Rapor türü listede yok.");

        var sonuc = await _asistan.CevaplaAsync("DROP TABLE Siparisler", Bugun);

        Assert.False(sonuc.Anlasildi);
        Assert.Equal(RaporAsistani.AnlasilamadiMesaji, sonuc.Cevap);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Bos_Soruda_Hata_Verir(string soru)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _asistan.CevaplaAsync(soru, Bugun));
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(91, 5)]
    [InlineData(7, 0)]
    [InlineData(7, 21)]
    public async Task Sinirin_Bir_Disindaki_Niyette_Hesap_Ve_Ozet_Yapilmaz(int gun, int limit)
    {
        Satis(1, "Latte", 2, Bugun.AddHours(10));
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.EnCokSatan, GunSayisi = gun, Limit = limit };

        var sonuc = await _asistan.CevaplaAsync("En çok ne sattık?", Bugun);

        Assert.False(sonuc.Anlasildi);
        Assert.Equal(RaporAsistani.AnlasilamadiMesaji, sonuc.Cevap);
        Assert.Empty(sonuc.Satirlar);
        Assert.Null(_ai.GonderilenSonuc);
    }

    [Fact]
    public async Task Yedek_Moddan_Bilinmeyen_Tur_Gelirse_Anlayamadim_Der_Ve_Kaynagi_Korur()
    {
        _ai.Kaynak = AiKaynagi.Yedek;
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.Bilinmiyor, GunSayisi = 7, Limit = 5 };

        var sonuc = await _asistan.CevaplaAsync("Hava nasıl olacak?", Bugun);

        Assert.False(sonuc.Anlasildi);
        Assert.Equal(RaporAsistani.AnlasilamadiMesaji, sonuc.Cevap);
        Assert.Equal(AiKaynagi.Yedek, sonuc.NiyetKaynagi);
        Assert.Null(_ai.GonderilenSonuc);
    }

    [Fact]
    public async Task Soru_Uzunlugu_Sinirda_Kabul_Edilir_Bir_Fazlasinda_Hata_Verir()
    {
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.GunlukCiro, GunSayisi = 1, Limit = 5 };
        string sinirda = new string('a', RaporAsistani.EnFazlaSoruUzunlugu);

        var sonuc = await _asistan.CevaplaAsync(sinirda, Bugun);

        Assert.True(sonuc.Anlasildi);
        await Assert.ThrowsAsync<ArgumentException>(() => _asistan.CevaplaAsync(sinirda + "a", Bugun));
    }

    // ---------- Hesap ----------

    [Fact]
    public void Bir_Gunluk_Niyet_Yalnizca_Bugunu_Kapsar()
    {
        var hesap = _asistan.Hesapla(new RaporNiyeti { Tur = RaporTuru.GunlukCiro, GunSayisi = 1, Limit = 5 }, Bugun.AddHours(15));

        Assert.Equal(Bugun, hesap.Baslangic);
        Assert.Equal(Bugun, hesap.Bitis);
    }

    [Fact]
    public void Doksan_Gunluk_Niyet_Bugun_Dahil_Doksan_Gunu_Kapsar()
    {
        var hesap = _asistan.Hesapla(new RaporNiyeti { Tur = RaporTuru.GunlukCiro, GunSayisi = 90, Limit = 5 }, Bugun);

        Assert.Equal(Bugun.AddDays(-89), hesap.Baslangic);
        Assert.Equal(90, (hesap.Bitis - hesap.Baslangic).Days + 1);
    }

    [Fact]
    public async Task Bir_Gunluk_En_Cok_Satan_Dunun_Satisini_Saymaz_Limit_Yirmide_Calisir()
    {
        Satis(1, "Latte", 2, Bugun.AddHours(10));
        Satis(2, "Çay", 4, Bugun.AddDays(-1).AddHours(11));
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.EnCokSatan, GunSayisi = 1, Limit = 20 };

        var sonuc = await _asistan.CevaplaAsync("Bugün en çok ne sattık?", Bugun);

        Assert.True(sonuc.Anlasildi);
        Assert.Equal(new[] { "1. Latte" }, sonuc.Satirlar.Select(s => s.Baslik));
    }

    [Fact]
    public void Gun_Sayisi_Bugun_Dahil_Geriye_Sayilir()
    {
        var hesap = _asistan.Hesapla(new RaporNiyeti { Tur = RaporTuru.GunlukCiro, GunSayisi = 2, Limit = 5 }, Bugun.AddHours(15));

        Assert.Equal(Bugun.AddDays(-1), hesap.Baslangic);
        Assert.Equal(Bugun, hesap.Bitis);
    }

    [Fact]
    public async Task En_Cok_Satan_Hesabi_RaporServisinden_Gelir_Ve_Limit_Uygulanir()
    {
        Satis(1, "Latte", 3, Bugun.AddHours(10));
        Satis(2, "Çay", 2, Bugun.AddDays(-2).AddHours(11));
        Satis(3, "Su", 1, Bugun.AddDays(-3).AddHours(12));
        Satis(4, "Brownie", 5, Bugun.AddDays(-10).AddHours(12));   // 7 günün dışında
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.EnCokSatan, GunSayisi = 7, Limit = 2 };

        var sonuc = await _asistan.CevaplaAsync("Bu hafta en çok ne sattık?", Bugun);

        Assert.True(sonuc.Anlasildi);
        Assert.Equal(new[] { "1. Latte", "2. Çay" }, sonuc.Satirlar.Select(s => s.Baslik));
        Assert.StartsWith("3 adet", sonuc.Satirlar[0].Deger);
        Assert.DoesNotContain("Brownie", _ai.GonderilenSonuc);
    }

    [Fact]
    public async Task Dun_Sorusunda_Dunun_Cirosu_Ayrica_Gorunur()
    {
        Satis(1, "Latte", 1, Bugun.AddDays(-1).AddHours(10));   // dün 120
        Satis(2, "Çay", 2, Bugun.AddHours(11));                  // bugün 80
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.GunlukCiro, GunSayisi = 2, Limit = 5 };
        _ai.Kaynak = AiKaynagi.Yedek;

        var sonuc = await _asistan.CevaplaAsync("Dün cirom ne kadardı?", Bugun);

        Assert.Contains("toplam ciro 200,00 ₺", sonuc.Cevap);
        Assert.Contains("Dün 120,00 ₺, bugün 80,00 ₺", sonuc.Cevap);
        Assert.Contains(sonuc.Satirlar, s => s.Baslik.StartsWith("Dün, 19.11.2026") && s.Deger == "120,00 ₺");
        Assert.Contains("Bugün, 20.11.2026", _ai.GonderilenSonuc);
    }

    [Fact]
    public void Uzun_Aralikta_Satis_Olmayan_Gunler_Listelenmez()
    {
        Satis(1, "Latte", 1, Bugun.AddDays(-20).AddHours(10));

        var hesap = _asistan.Hesapla(new RaporNiyeti { Tur = RaporTuru.GunlukCiro, GunSayisi = 30, Limit = 5 }, Bugun);

        Assert.Equal(new[] { "Toplam ciro", "Kapanan sipariş", "31.10.2026 Cumartesi" }, hesap.Satirlar.Select(s => s.Baslik));
    }

    // ---------- Cevap cümlesi ----------

    [Fact]
    public async Task Gemini_Ozeti_Sayilari_Bozmadiysa_Ozet_Gosterilir()
    {
        Satis(1, "Latte", 3, Bugun.AddHours(10));
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.EnCokSatan, GunSayisi = 7, Limit = 5 };
        _ai.Ozet = "Son 7 günde en çok Latte satıldı, 3 adet ve 360 TL.";

        var sonuc = await _asistan.CevaplaAsync("Bu hafta en çok ne sattık?", Bugun);

        Assert.Equal(_ai.Ozet, sonuc.Cevap);
        Assert.False(sonuc.SablonKullanildi);
    }

    [Fact]
    public async Task Gemini_Ozeti_Uydurma_Sayi_Icerirse_Sablon_Gosterilir()
    {
        Satis(1, "Latte", 3, Bugun.AddHours(10));
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.EnCokSatan, GunSayisi = 7, Limit = 5 };
        _ai.Ozet = "Son 7 günde 45 adet Latte satıldı.";

        var sonuc = await _asistan.CevaplaAsync("Bu hafta en çok ne sattık?", Bugun);

        Assert.True(sonuc.SablonKullanildi);
        Assert.Contains("en çok satan ürün: Latte (3 adet)", sonuc.Cevap);
        Assert.Equal("Gemini özetindeki sayılar hesapla uyuşmadı", sonuc.YedekNedeni);
    }

    [Fact]
    public async Task Ozet_Alinamazsa_Sablon_Gosterilir()
    {
        _ai.Niyet = new RaporNiyeti { Tur = RaporTuru.SaatlikYogunluk, GunSayisi = 1, Limit = 5 };
        _ai.OzetHatasi = new TimeoutException();

        var sonuc = await _asistan.CevaplaAsync("Bugün en yoğun saat hangisi?", Bugun);

        Assert.True(sonuc.Anlasildi);
        Assert.True(sonuc.SablonKullanildi);
        Assert.Equal("Bugün (20.11.2026) sipariş yok.", sonuc.Cevap);
    }

    [Theory]
    [InlineData("Toplam 1.250 TL ciro yapıldı.", true)]
    [InlineData("Toplam 1250,00 ₺ ciro, 30.11.2026 tarihinde.", true)]
    [InlineData("Toplam 1.250,50 TL ciro yapıldı.", false)]
    [InlineData("Ciro yüzde 20 arttı.", false)]
    [InlineData("", false)]
    public void Ozetteki_Sayilar_Hesapla_Karsilastirilir(string ozet, bool gecerli)
    {
        string hesaplanan = "Rapor: GunlukCiro, Bugün (30.11.2026)\nToplam ciro: 1.250,00 ₺\n";

        Assert.Equal(gecerli, RaporAsistani.OzetGecerliMi(ozet, hesaplanan));
    }

    // ---------- Yedek mod anahtar kelimeleri ----------

    [Theory]
    [InlineData("Bu hafta en çok satış yapan personel kim?", RaporTuru.PersonelSatisi)]
    [InlineData("En çok fire hangi malzemede?", RaporTuru.Fire)]
    [InlineData("Stokta azalan ne var?", RaporTuru.KritikStok)]
    public async Task Yedek_Mod_Belirgin_Kelimeye_Once_Bakar(string soru, RaporTuru tur)
    {
        var sonuc = await new YedekAiService().RaporNiyetiBelirleAsync(soru);

        Assert.Equal(tur, sonuc.Deger.Tur);
    }

    // ---------- Yardımcılar ----------

    private void Satis(int masaNo, string urun, int adet, DateTime saat)
    {
        _saat = saat;
        Siparis siparis = _siparisServisi.SiparisAc(
            _db.Context.Masalar.First(m => m.No == masaNo).Id,
            _db.Context.Personeller.OrderBy(p => p.Id).First().Id);
        _siparisServisi.KalemEkle(siparis.Id, _db.Context.Urunler.First(u => u.Ad == urun).Id, adet);
        _siparisServisi.OdemeAl(siparis.Id, new NakitOdeme(), siparis.Toplam);
    }

    /// <summary>Niyeti ve özeti testin belirlediği sahte yapay zeka servisi.</summary>
    private class SahteAiService : IAiService
    {
        public RaporNiyeti Niyet { get; set; } = new RaporNiyeti();
        public Exception? NiyetHatasi { get; set; }
        public string Ozet { get; set; } = "Özet";
        public Exception? OzetHatasi { get; set; }
        public AiKaynagi Kaynak { get; set; } = AiKaynagi.Gemini;
        public string? GonderilenSonuc { get; private set; }

        public Task<AiSonucu<List<MenuOnerisi>>> MenuOnerisiAlAsync(string istek, IReadOnlyList<MenuUrunu> menu,
            CancellationToken iptal = default) =>
            throw new NotSupportedException();

        public Task<AiSonucu<RaporNiyeti>> RaporNiyetiBelirleAsync(string soru, CancellationToken iptal = default)
        {
            if (NiyetHatasi != null)
                throw NiyetHatasi;
            return Task.FromResult(new AiSonucu<RaporNiyeti>(Niyet, Kaynak));
        }

        public Task<AiSonucu<string>> RaporuAnlatAsync(string soru, string hesaplananSonuc, CancellationToken iptal = default)
        {
            GonderilenSonuc = hesaplananSonuc;
            if (OzetHatasi != null)
                throw OzetHatasi;
            return Task.FromResult(new AiSonucu<string>(Kaynak == AiKaynagi.Gemini ? Ozet : hesaplananSonuc, Kaynak));
        }
    }
}
