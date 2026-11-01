namespace Cafe.Models.Exceptions;

/// <summary>Bir malzemenin stoğu istenen miktarı karşılamadığında fırlatılır.</summary>
public class YetersizStokException : Exception
{
    public string MalzemeAdi { get; }
    public decimal IstenenMiktar { get; }
    public decimal MevcutMiktar { get; }

    public YetersizStokException(string malzemeAdi, decimal istenenMiktar, decimal mevcutMiktar)
        : base($"'{malzemeAdi}' için yeterli stok yok. İstenen: {istenenMiktar}, mevcut: {mevcutMiktar}.")
    {
        MalzemeAdi = malzemeAdi;
        IstenenMiktar = istenenMiktar;
        MevcutMiktar = mevcutMiktar;
    }
}
