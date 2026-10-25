using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

// Öğrenci kendi kaydını görür; yalnızca iletişim bilgilerini (telefon, e-posta) değiştirebilir.
[Authorize(Roles = Roller.Ogrenci)]
public class OgrenciPanelController(
    AppDbContext db,
    UserManager<Kullanici> kullaniciYoneticisi,
    SignInManager<Kullanici> girisYoneticisi,
    HesapServisi hesaplar) : Controller
{
    public async Task<IActionResult> Index()
    {
        var kullaniciId = kullaniciYoneticisi.GetUserId(User);
        var ogrenci = await db.Ogrenciler
            .Include(o => o.Fakulte)
            .Include(o => o.Danisman).ThenInclude(d => d!.Kullanici)
            .Include(o => o.Dersler).ThenInclude(x => x.Ders)
            .Include(o => o.Gorusmeler).ThenInclude(g => g.Danisman).ThenInclude(d => d!.Kullanici)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.KullaniciId == kullaniciId);
        if (ogrenci is null)
            return NotFound();

        return View(new OgrenciDetayModel
        {
            Ogrenci = ogrenci,
            Gano = GanoHesaplayici.Hesapla(ogrenci.Dersler),
            IletisimDuzenlenebilir = true,
        });
    }

    public async Task<IActionResult> BilgiDuzenle()
    {
        var ogrenci = await KendiKaydimAsync();
        if (ogrenci is null)
            return NotFound();

        return View(new OgrenciIletisimModel { Telefon = ogrenci.Telefon, Eposta = ogrenci.Eposta });
    }

    [HttpPost]
    public async Task<IActionResult> BilgiDuzenle(OgrenciIletisimModel model)
    {
        var ogrenci = await KendiKaydimAsync();
        if (ogrenci is null)
            return NotFound();
        if (!ModelState.IsValid)
            return View(model);

        var kullanici = ogrenci.Kullanici!;
        var epostaDegisti = kullanici.Email != model.Eposta;
        if (epostaDegisti)
        {
            var sonuc = await hesaplar.GuncelleAsync(kullanici, kullanici.AdSoyad, model.Eposta, yeniSifre: null);
            if (!sonuc.Succeeded)
            {
                ModelState.IdentityHatalariniEkle(sonuc);
                return View(model);
            }
        }

        ogrenci.Telefon = model.Telefon;
        ogrenci.Eposta = model.Eposta;
        await db.SaveChangesAsync();

        // Giriş adı değiştiği için oturum çerezini yeni adla yenile.
        if (epostaDegisti)
            await girisYoneticisi.RefreshSignInAsync(kullanici);

        TempData["Mesaj"] = epostaDegisti
            ? $"Bilgileriniz güncellendi. Bundan sonra {model.Eposta} adresiyle giriş yapacaksınız."
            : "Bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Ogrenci?> KendiKaydimAsync()
    {
        var kullaniciId = kullaniciYoneticisi.GetUserId(User);
        return db.Ogrenciler.Include(o => o.Kullanici).FirstOrDefaultAsync(o => o.KullaniciId == kullaniciId);
    }
}
