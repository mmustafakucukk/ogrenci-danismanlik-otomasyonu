using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

// Öğrenci yalnızca kendi kaydını salt okunur görür.
[Authorize(Roles = Roller.Ogrenci)]
public class OgrenciPanelController(AppDbContext db, UserManager<Kullanici> kullaniciYoneticisi) : Controller
{
    public async Task<IActionResult> Index()
    {
        var kullaniciId = kullaniciYoneticisi.GetUserId(User);
        var ogrenci = await db.Ogrenciler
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
        });
    }
}
