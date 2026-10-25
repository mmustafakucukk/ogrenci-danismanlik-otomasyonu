using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Services;

public static class GanoHesaplayici
{
    public static readonly string[] Harfler = ["AA", "BA", "BB", "CB", "CC", "DC", "DD", "FD", "FF"];

    private static readonly Dictionary<string, decimal> Katsayilar = new()
    {
        ["AA"] = 4.0m, ["BA"] = 3.5m, ["BB"] = 3.0m, ["CB"] = 2.5m, ["CC"] = 2.0m,
        ["DC"] = 1.5m, ["DD"] = 1.0m, ["FD"] = 0.5m, ["FF"] = 0.0m,
    };

    public static bool GecerliMi(string? harfNotu) => harfNotu is null || Katsayilar.ContainsKey(harfNotu);

    // Notu girilmiş derslerin kredi ağırlıklı ortalaması. Not yoksa null döner.
    // Ders tekrarları ayrı ayrı sayılır.
    public static decimal? Hesapla(IEnumerable<OgrenciDers> kayitlar)
    {
        var notlu = kayitlar
            .Where(k => k.HarfNotu is not null && k.Ders is not null && Katsayilar.ContainsKey(k.HarfNotu))
            .ToList();

        var toplamKredi = notlu.Sum(k => k.Ders!.Kredi);
        if (toplamKredi == 0)
            return null;

        return Math.Round(notlu.Sum(k => Katsayilar[k.HarfNotu!] * k.Ders!.Kredi) / toplamKredi, 2);
    }

    // Örn. Ekim 2026 -> "2026-2027 Güz", Mart 2027 -> "2026-2027 Bahar".
    public static string SimdikiDonem()
    {
        var bugun = DateTime.Today;
        var baslangicYili = bugun.Month >= 9 ? bugun.Year : bugun.Year - 1;
        var yariyil = bugun.Month >= 9 || bugun.Month == 1 ? "Güz" : bugun.Month <= 6 ? "Bahar" : "Yaz";
        return $"{baslangicYili}-{baslangicYili + 1} {yariyil}";
    }
}
