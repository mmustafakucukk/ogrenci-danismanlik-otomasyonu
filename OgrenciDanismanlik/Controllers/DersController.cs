using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Controllers;

[Authorize(Roles = Roller.Admin)]
public class DersController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Dersler.OrderBy(d => d.DersKodu).ToListAsync());

    public IActionResult Ekle() => View("Form", new Ders());

    [HttpPost]
    public async Task<IActionResult> Ekle([Bind("DersKodu,DersAdi,Kredi")] Ders ders)
    {
        await KodBenzersizMiAsync(ders);
        if (!ModelState.IsValid)
            return View("Form", ders);

        db.Dersler.Add(ders);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = $"{ders.DersKodu} dersi eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var ders = await db.Dersler.FindAsync(id);
        return ders is null ? NotFound() : View("Form", ders);
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle([Bind("Id,DersKodu,DersAdi,Kredi")] Ders ders)
    {
        if (!await db.Dersler.AnyAsync(d => d.Id == ders.Id))
            return NotFound();

        await KodBenzersizMiAsync(ders);
        if (!ModelState.IsValid)
            return View("Form", ders);

        db.Dersler.Update(ders);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = $"{ders.DersKodu} dersi güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var ders = await db.Dersler.FindAsync(id);
        if (ders is null)
            return NotFound();

        if (await db.OgrenciDersler.AnyAsync(x => x.DersId == id))
        {
            TempData["Hata"] = $"{ders.DersKodu} dersini alan öğrenciler olduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        db.Dersler.Remove(ders);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = $"{ders.DersKodu} dersi silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task KodBenzersizMiAsync(Ders ders)
    {
        // Ders kodları ASCII; Türkçe kültürde "bil" -> "BİL" olacağı için invariant kullanılıyor.
        ders.DersKodu = ders.DersKodu.Trim().ToUpperInvariant();
        if (await db.Dersler.AnyAsync(d => d.DersKodu == ders.DersKodu && d.Id != ders.Id))
            ModelState.AddModelError(nameof(ders.DersKodu), "Bu ders kodu zaten kayıtlı.");
    }
}
