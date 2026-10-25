using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Services;

// View'larda tekrar eden küçük görünüm parçaları: avatar, not rozeti, GANO rengi.
public static class Gorunum
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    public static string BasHarfler(string? adSoyad)
    {
        var parcalar = (adSoyad ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parcalar.Length == 0)
            return "?";

        var harfler = parcalar.Length == 1 ? parcalar[0][..1] : $"{parcalar[0][0]}{parcalar[^1][0]}";
        return harfler.ToUpper(Turkce);
    }

    // Aynı isim her zaman aynı rengi alsın diye isimden türetilir.
    public static IHtmlContent Avatar(string? adSoyad, bool buyuk = false)
    {
        var renk = (adSoyad ?? "").Sum(c => c) % 6;
        var boyut = buyuk ? " avatar-buyuk" : "";
        var harfler = HtmlEncoder.Default.Encode(BasHarfler(adSoyad));
        return new HtmlString($"<span class=\"avatar avatar-renk-{renk}{boyut}\" aria-hidden=\"true\">{harfler}</span>");
    }

    public static string NotSinifi(string? harfNotu) => harfNotu switch
    {
        "AA" or "BA" => "not-iyi",
        "BB" or "CB" or "CC" => "not-orta",
        "DC" or "DD" => "not-zayif",
        "FD" or "FF" => "not-kotu",
        _ => "not-yok",
    };

    public static IHtmlContent NotRozeti(string? harfNotu) =>
        new HtmlString($"<span class=\"not-rozeti {NotSinifi(harfNotu)}\">{HtmlEncoder.Default.Encode(harfNotu ?? "Devam")}</span>");

    public static IHtmlContent DurumRozeti(GorusmeDurumu durum) => durum switch
    {
        GorusmeDurumu.Planlandi => new HtmlString("<span class=\"not-rozeti not-orta\"><i class=\"bi bi-calendar-event\"></i> Planlandı</span>"),
        GorusmeDurumu.Tamamlandi => new HtmlString("<span class=\"not-rozeti not-iyi\"><i class=\"bi bi-check2\"></i> Tamamlandı</span>"),
        _ => new HtmlString("<span class=\"not-rozeti not-yok\"><i class=\"bi bi-x\"></i> İptal edildi</span>"),
    };

    public static string GanoSinifi(decimal? gano) => gano switch
    {
        null => "gano-yok",
        >= 3.0m => "gano-iyi",
        >= 2.0m => "gano-orta",
        _ => "gano-dusuk",
    };

    public static string GanoMetni(decimal? gano) => gano?.ToString("0.00", Turkce) ?? "—";

    public static string RolAdi(ClaimsPrincipal kullanici) =>
        kullanici.IsInRole(Roller.Admin) ? "Yönetici"
        : kullanici.IsInRole(Roller.Danisman) ? "Danışman"
        : kullanici.IsInRole(Roller.Ogrenci) ? "Öğrenci"
        : "";
}
