using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

// Danışman yalnızca kendi öğrencileri için görüşme kaydı tutar.
[Authorize(Roles = Roller.Danisman)]
public class GorusmeController(AppDbContext db, UserManager<Kullanici> kullaniciYoneticisi) : Controller
{
    public async Task<IActionResult> Ekle(int ogrenciId)
    {
        var ogrenci = await OgrenciBulAsync(ogrenciId);
        if (ogrenci is null)
            return NotFound();

        ViewData["Ogrenci"] = ogrenci.AdSoyad;
        var simdi = DateTime.Now;
        return View("Form", new Gorusme { OgrenciId = ogrenciId, Tarih = simdi.AddSeconds(-simdi.Second).AddMilliseconds(-simdi.Millisecond) });
    }

    [HttpPost]
    public async Task<IActionResult> Ekle([Bind("OgrenciId,Tarih,Konu,Not")] Gorusme gorusme)
    {
        var ogrenci = await OgrenciBulAsync(gorusme.OgrenciId);
        if (ogrenci is null)
            return NotFound();
        if (!ModelState.IsValid)
        {
            ViewData["Ogrenci"] = ogrenci.AdSoyad;
            return View("Form", gorusme);
        }

        gorusme.DanismanId = ogrenci.DanismanId;
        db.Gorusmeler.Add(gorusme);
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Görüşme kaydedildi.";
        return RedirectToAction("Detay", "Danisman", new { id = gorusme.OgrenciId }, "gorusmeler");
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var gorusme = await GorusmeBulAsync(id);
        if (gorusme is null)
            return NotFound();

        ViewData["Ogrenci"] = gorusme.Ogrenci!.AdSoyad;
        return View("Form", gorusme);
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, [Bind("Tarih,Konu,Not")] Gorusme form)
    {
        var gorusme = await GorusmeBulAsync(id);
        if (gorusme is null)
            return NotFound();
        if (!ModelState.IsValid)
        {
            form.Id = id;
            form.OgrenciId = gorusme.OgrenciId;
            ViewData["Ogrenci"] = gorusme.Ogrenci!.AdSoyad;
            return View("Form", form);
        }

        gorusme.Tarih = form.Tarih;
        gorusme.Konu = form.Konu;
        gorusme.Not = form.Not;
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Görüşme güncellendi.";
        return RedirectToAction("Detay", "Danisman", new { id = gorusme.OgrenciId }, "gorusmeler");
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var gorusme = await GorusmeBulAsync(id);
        if (gorusme is null)
            return NotFound();

        db.Gorusmeler.Remove(gorusme);
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Görüşme silindi.";
        return RedirectToAction("Detay", "Danisman", new { id = gorusme.OgrenciId }, "gorusmeler");
    }

    private async Task<int?> DanismanIdAsync() => await db.DanismanIdAsync(kullaniciYoneticisi.GetUserId(User));

    private async Task<Ogrenci?> OgrenciBulAsync(int ogrenciId)
    {
        var danismanId = await DanismanIdAsync();
        return danismanId is null
            ? null
            : await db.Ogrenciler.FirstOrDefaultAsync(o => o.Id == ogrenciId && o.DanismanId == danismanId);
    }

    private async Task<Gorusme?> GorusmeBulAsync(int id)
    {
        var danismanId = await DanismanIdAsync();
        return danismanId is null
            ? null
            : await db.Gorusmeler.Include(g => g.Ogrenci).FirstOrDefaultAsync(g => g.Id == id && g.Ogrenci!.DanismanId == danismanId);
    }
}
