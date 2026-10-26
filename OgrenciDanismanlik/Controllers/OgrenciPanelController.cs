using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

// Öğrenci kendi kaydını görür; yalnızca telefonunu değiştirebilir (e-posta numaradan otomatik oluşur).
[Authorize(Roles = Roller.Ogrenci)]
public class OgrenciPanelController(AppDbContext db, UserManager<Kullanici> kullaniciYoneticisi) : Controller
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
            DersSekmesi = false,
            GorusmeSekmesi = false,
        });
    }

    public async Task<IActionResult> Gorusmeler()
    {
        var kullaniciId = kullaniciYoneticisi.GetUserId(User);
        var ogrenci = await db.Ogrenciler
            .Include(o => o.Gorusmeler).ThenInclude(g => g.Danisman).ThenInclude(d => d!.Kullanici)
            .FirstOrDefaultAsync(o => o.KullaniciId == kullaniciId);
        if (ogrenci is null)
            return NotFound();

        return View(new OgrenciDetayModel { Ogrenci = ogrenci });
    }

    public async Task<IActionResult> Notlar()
    {
        var kullaniciId = kullaniciYoneticisi.GetUserId(User);
        var ogrenci = await db.Ogrenciler
            .Include(o => o.Dersler).ThenInclude(x => x.Ders)
            .FirstOrDefaultAsync(o => o.KullaniciId == kullaniciId);
        if (ogrenci is null)
            return NotFound();

        var yariyillar = ogrenci.Dersler
            .GroupBy(x => x.Donem)
            .OrderBy(g => GanoHesaplayici.DonemSiraAnahtari(g.Key))
            .Select(g => new YariyilNotlari(g.Key, g.OrderBy(x => x.Ders?.DersKodu).ToList(), GanoHesaplayici.Hesapla(g)))
            .ToList();

        return View(new NotlarModel
        {
            Ogrenci = ogrenci,
            Gano = GanoHesaplayici.Hesapla(ogrenci.Dersler),
            Yariyillar = yariyillar,
        });
    }

    public async Task<IActionResult> BilgiDuzenle()
    {
        var ogrenci = await KendiKaydimAsync();
        if (ogrenci is null)
            return NotFound();

        ViewData["Eposta"] = ogrenci.Eposta;
        return View(new OgrenciIletisimModel { Telefon = ogrenci.Telefon });
    }

    [HttpPost]
    public async Task<IActionResult> BilgiDuzenle(OgrenciIletisimModel model)
    {
        var ogrenci = await KendiKaydimAsync();
        if (ogrenci is null)
            return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["Eposta"] = ogrenci.Eposta;
            return View(model);
        }

        ogrenci.Telefon = model.Telefon;
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Ogrenci?> KendiKaydimAsync()
    {
        var kullaniciId = kullaniciYoneticisi.GetUserId(User);
        return db.Ogrenciler.FirstOrDefaultAsync(o => o.KullaniciId == kullaniciId);
    }
}
