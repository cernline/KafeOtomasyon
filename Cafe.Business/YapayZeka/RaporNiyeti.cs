using Cafe.Models.Exceptions;

namespace Cafe.Business.YapayZeka;

/// <summary>
/// Rapor sorusundan çıkarılan niyet: hangi rapor, son kaç gün, en fazla kaç satır.
/// Değerler koddaki sınırlarla denetlenir; yapay zekanın ürettiği metin sorguya dönüşmez.
/// </summary>
public class RaporNiyeti
{
    public const int EnAzGun = 1;
    public const int EnFazlaGun = 90;
    public const int EnAzLimit = 1;
    public const int EnFazlaLimit = 20;

    public RaporTuru Tur { get; set; } = RaporTuru.Bilinmiyor;

    /// <summary>Bugün dahil son kaç gün (1 = yalnızca bugün).</summary>
    public int GunSayisi { get; set; } = 7;

    /// <summary>Listelerde en fazla kaç satır gösterileceği.</summary>
    public int Limit { get; set; } = 5;

    /// <summary>Tür listede değilse ya da sayılar sınır dışındaysa AiYanitiGecersizException fırlatır.</summary>
    public void Dogrula()
    {
        if (!Enum.IsDefined(Tur))
            throw new AiYanitiGecersizException("Rapor türü listede yok.");
        if (GunSayisi < EnAzGun || GunSayisi > EnFazlaGun)
            throw new AiYanitiGecersizException($"Gün sayısı {EnAzGun} ile {EnFazlaGun} arasında olmalı.");
        if (Limit < EnAzLimit || Limit > EnFazlaLimit)
            throw new AiYanitiGecersizException($"Limit {EnAzLimit} ile {EnFazlaLimit} arasında olmalı.");
    }
}
