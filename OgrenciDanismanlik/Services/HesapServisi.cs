using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Services;

// Admin'in açtığı danışman / öğrenci hesaplarının Identity tarafı.
// Giriş adı: öğrencide öğrenci no, danışmanda e-posta.
public class HesapServisi(UserManager<Kullanici> kullaniciYoneticisi)
{
    public async Task<(IdentityResult Sonuc, Kullanici Kullanici)> OlusturAsync(string adSoyad, string kullaniciAdi, string eposta, string sifre, string rol)
    {
        var kullanici = new Kullanici { UserName = kullaniciAdi, Email = eposta, AdSoyad = adSoyad, EmailConfirmed = true };
        var sonuc = await kullaniciYoneticisi.CreateAsync(kullanici, sifre);
        if (sonuc.Succeeded)
            sonuc = await kullaniciYoneticisi.AddToRoleAsync(kullanici, rol);
        return (sonuc, kullanici);
    }

    // yeniSifre boşsa şifre değişmez.
    public async Task<IdentityResult> GuncelleAsync(Kullanici kullanici, string adSoyad, string kullaniciAdi, string eposta, string? yeniSifre)
    {
        var sifreDegisecek = !string.IsNullOrWhiteSpace(yeniSifre);

        // Şifre kurallara uymuyorsa hiçbir şeyi kaydetmeden geri dön.
        if (sifreDegisecek)
        {
            foreach (var dogrulayici in kullaniciYoneticisi.PasswordValidators)
            {
                var kontrol = await dogrulayici.ValidateAsync(kullaniciYoneticisi, kullanici, yeniSifre);
                if (!kontrol.Succeeded)
                    return kontrol;
            }
        }

        kullanici.AdSoyad = adSoyad;
        kullanici.Email = eposta;
        kullanici.UserName = kullaniciAdi;
        var sonuc = await kullaniciYoneticisi.UpdateAsync(kullanici);
        if (!sonuc.Succeeded || !sifreDegisecek)
            return sonuc;

        var token = await kullaniciYoneticisi.GeneratePasswordResetTokenAsync(kullanici);
        return await kullaniciYoneticisi.ResetPasswordAsync(kullanici, token, yeniSifre!);
    }

    public Task<IdentityResult> SilAsync(Kullanici kullanici) => kullaniciYoneticisi.DeleteAsync(kullanici);
}

public static class YardimciUzantilar
{
    public static void IdentityHatalariniEkle(this ModelStateDictionary modelState, IdentityResult sonuc)
    {
        foreach (var hata in sonuc.Errors)
            modelState.AddModelError(string.Empty, hata.Description);
    }

    public static async Task<Microsoft.AspNetCore.Mvc.Rendering.SelectList> FakulteSecenekleriAsync(this AppDbContext db, int? secili = null) =>
        new(await db.Fakulteler.OrderBy(f => f.Ad).ToListAsync(), nameof(Fakulte.Id), nameof(Fakulte.Ad), secili);

    // Formdan gelen FakulteId gerçekten var mı (elle değiştirilmiş isteklere karşı).
    public static async Task FakulteyiDogrulaAsync(this AppDbContext db, ModelStateDictionary modelState, int? fakulteId, string alan)
    {
        if (fakulteId is not null && !await db.Fakulteler.AnyAsync(f => f.Id == fakulteId))
            modelState.AddModelError(alan, "Geçersiz fakülte.");
    }

    // Giriş yapmış kullanıcının danışman kaydının Id'si; danışman değilse null.
    public static Task<int?> DanismanIdAsync(this AppDbContext db, string? kullaniciId) =>
        db.Danismanlar.Where(d => d.KullaniciId == kullaniciId).Select(d => (int?)d.Id).FirstOrDefaultAsync();
}
