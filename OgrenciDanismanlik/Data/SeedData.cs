using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Data;

public static class SeedData
{
    // Veritabanını günceller, rolleri ve ilk admin hesabını oluşturur.
    public static async Task CalistirAsync(IServiceProvider servisler, IConfiguration ayarlar)
    {
        using var scope = servisler.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        var rolYoneticisi = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rol in Roller.Tumu)
        {
            if (!await rolYoneticisi.RoleExistsAsync(rol))
                await rolYoneticisi.CreateAsync(new IdentityRole(rol));
        }

        var kullaniciYoneticisi = scope.ServiceProvider.GetRequiredService<UserManager<Kullanici>>();
        if ((await kullaniciYoneticisi.GetUsersInRoleAsync(Roller.Admin)).Count > 0)
            return;

        var eposta = ayarlar["VarsayilanAdmin:Eposta"] ?? "admin@selcuk.edu.tr";
        var sifre = ayarlar["VarsayilanAdmin:Sifre"] ?? "Admin123!";
        var admin = new Kullanici { UserName = eposta, Email = eposta, AdSoyad = "Sistem Yöneticisi", EmailConfirmed = true };

        var sonuc = await kullaniciYoneticisi.CreateAsync(admin, sifre);
        if (!sonuc.Succeeded)
            throw new InvalidOperationException("Admin hesabı oluşturulamadı: " + string.Join(" ", sonuc.Errors.Select(e => e.Description)));

        await kullaniciYoneticisi.AddToRoleAsync(admin, Roller.Admin);
    }
}
