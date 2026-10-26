using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Services;

public record DanismanKaydi(string Unvan, string AdSoyad, string Bolum, string Eposta, string? Telefon);

public record AktarimSonucu(int Eklenen, int Atlanan, List<string> Hatalar);

// Teknoloji Fakültesi öğretim üyelerini (üniversite sitesinden alınmış liste) danışman olarak ekler.
// E-postası zaten kayıtlı olanlar atlanır; tekrar çalıştırmak güvenlidir.
public class DanismanAktarici(
    AppDbContext db,
    HesapServisi hesaplar,
    UserManager<Kullanici> kullaniciYoneticisi,
    IWebHostEnvironment ortam)
{
    private string DosyaYolu => Path.Combine(ortam.ContentRootPath, "Data", "teknoloji-fakultesi-danismanlar.json");

    public async Task<List<DanismanKaydi>> ListeyiOkuAsync()
    {
        await using var akis = File.OpenRead(DosyaYolu);
        return await JsonSerializer.DeserializeAsync<List<DanismanKaydi>>(akis) ?? [];
    }

    public async Task<HashSet<string>> KayitliEpostalarAsync()
    {
        var epostalar = await db.Users.Where(u => u.NormalizedEmail != null).Select(u => u.NormalizedEmail!).ToListAsync();
        return epostalar.ToHashSet();
    }

    public async Task<AktarimSonucu> AktarAsync(string baslangicSifresi)
    {
        var liste = await ListeyiOkuAsync();
        var kayitli = await KayitliEpostalarAsync();
        var hatalar = new List<string>();
        var eklenen = 0;

        foreach (var kayit in liste)
        {
            if (kayitli.Contains(kullaniciYoneticisi.NormalizeEmail(kayit.Eposta)))
                continue;

            var (sonuc, kullanici) = await hesaplar.OlusturAsync(kayit.AdSoyad, kayit.Eposta, kayit.Eposta, baslangicSifresi, Roller.Danisman);
            if (!sonuc.Succeeded)
            {
                hatalar.Add($"{kayit.AdSoyad}: {string.Join(" ", sonuc.Errors.Select(e => e.Description))}");
                continue;
            }

            db.Danismanlar.Add(new Danisman
            {
                KullaniciId = kullanici.Id,
                Unvan = kayit.Unvan,
                Bolum = kayit.Bolum,
                Telefon = kayit.Telefon,
            });
            eklenen++;
        }

        await db.SaveChangesAsync();
        return new AktarimSonucu(eklenen, liste.Count - eklenen - hatalar.Count, hatalar);
    }
}
