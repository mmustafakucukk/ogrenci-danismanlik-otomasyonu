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

    public static decimal? Katsayi(string? harfNotu) =>
        harfNotu is not null && Katsayilar.TryGetValue(harfNotu, out var k) ? k : null;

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

    public record DonemOrtalamasi(string Donem, decimal DonemOrt, decimal Gano);

    // Her dönem için o dönemin ortalaması ve o döneme kadarki GANO (grafik için).
    public static List<DonemOrtalamasi> DonemOrtalamalari(IEnumerable<OgrenciDers> kayitlar)
    {
        var donemler = kayitlar
            .Where(k => k.HarfNotu is not null && k.Ders is not null)
            .GroupBy(k => k.Donem)
            .OrderBy(g => DonemSiraAnahtari(g.Key))
            .ToList();

        var sonuc = new List<DonemOrtalamasi>();
        var birikmis = new List<OgrenciDers>();
        foreach (var donem in donemler)
        {
            birikmis.AddRange(donem);
            var donemOrt = Hesapla(donem);
            if (donemOrt is null)
                continue;
            sonuc.Add(new DonemOrtalamasi(donem.Key, donemOrt.Value, Hesapla(birikmis)!.Value));
        }
        return sonuc;
    }

    // "2024-2025 Güz" -> 2025 (akademik yılın bitiş yılı, üniversitenin not ekranındaki gibi).
    public static int? Yil(string donem)
    {
        var yillar = donem.Split(' ', 2)[0].Split('-');
        return yillar.Length == 2 && int.TryParse(yillar[1], out var yil) ? yil : null;
    }

    // "2025-2026 Güz" -> (2025, 0); biçime uymayan dönemler sona, alfabetik.
    public static (int Yil, int Sira, string Metin) DonemSiraAnahtari(string donem)
    {
        var parcalar = donem.Split(' ', 2);
        if (parcalar.Length == 2 && int.TryParse(parcalar[0].Split('-')[0], out var yil))
        {
            var sira = parcalar[1] switch { "Güz" => 0, "Bahar" => 1, "Yaz" => 2, _ => 3 };
            return (yil, sira, donem);
        }
        return (int.MaxValue, 0, donem);
    }

    public static readonly string[] GanoAraliklari = ["0 – 1,99", "2,00 – 2,49", "2,50 – 2,99", "3,00 – 3,49", "3,50 – 4,00"];

    public static int AralikIndeksi(decimal gano) => gano switch
    {
        < 2.0m => 0,
        < 2.5m => 1,
        < 3.0m => 2,
        < 3.5m => 3,
        _ => 4,
    };

    // Örn. Ekim 2026 -> "2026-2027 Güz", Mart 2027 -> "2026-2027 Bahar".
    public static string SimdikiDonem()
    {
        var bugun = DateTime.Today;
        var baslangicYili = bugun.Month >= 9 ? bugun.Year : bugun.Year - 1;
        var yariyil = bugun.Month >= 9 || bugun.Month == 1 ? "Güz" : bugun.Month <= 6 ? "Bahar" : "Yaz";
        return $"{baslangicYili}-{baslangicYili + 1} {yariyil}";
    }
}
