namespace Cafe.Business.Raporlar;

/// <summary>Bir malzemenin seçilen tarihlerdeki fire toplamı.</summary>
public class FireOzeti
{
    public int MalzemeId { get; set; }

    public string MalzemeAdi { get; set; } = string.Empty;

    public string Birim { get; set; } = string.Empty;

    /// <summary>Fire olan toplam miktar (pozitif yazılır).</summary>
    public decimal Miktar { get; set; }

    /// <summary>Kaç ayrı fire kaydı girildiği.</summary>
    public int KayitSayisi { get; set; }
}