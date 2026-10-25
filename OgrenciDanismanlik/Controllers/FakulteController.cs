using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Controllers;

[Authorize(Roles = Roller.Admin)]
public class FakulteController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Fakulteler.Include(f => f.Ogrenciler).OrderBy(f => f.Ad).ToListAsync());

    public IActionResult Ekle() => View("Form", new Fakulte());

    [HttpPost]
    public async Task<IActionResult> Ekle([Bind("Ad")] Fakulte fakulte)
    {
        await AdBenzersizMiAsync(fakulte);
        if (!ModelState.IsValid)
            return View("Form", fakulte);

        db.Fakulteler.Add(fakulte);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = $"{fakulte.Ad} eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var fakulte = await db.Fakulteler.FindAsync(id);
        return fakulte is null ? NotFound() : View("Form", fakulte);
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle([Bind("Id,Ad")] Fakulte fakulte)
    {
        if (!await db.Fakulteler.AnyAsync(f => f.Id == fakulte.Id))
            return NotFound();

        await AdBenzersizMiAsync(fakulte);
        if (!ModelState.IsValid)
            return View("Form", fakulte);

        db.Fakulteler.Update(fakulte);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = $"{fakulte.Ad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var fakulte = await db.Fakulteler.FindAsync(id);
        if (fakulte is null)
            return NotFound();

        var ogrenciSayisi = await db.Ogrenciler.CountAsync(o => o.FakulteId == id);
        if (ogrenciSayisi > 0)
        {
            TempData["Hata"] = $"{fakulte.Ad} silinemez: {ogrenciSayisi} öğrenci bu fakülteye kayıtlı. Önce öğrencileri başka fakülteye taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        db.Fakulteler.Remove(fakulte);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = $"{fakulte.Ad} silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task AdBenzersizMiAsync(Fakulte fakulte)
    {
        fakulte.Ad = (fakulte.Ad ?? "").Trim();
        if (await db.Fakulteler.AnyAsync(f => f.Ad == fakulte.Ad && f.Id != fakulte.Id))
            ModelState.AddModelError(nameof(fakulte.Ad), "Bu fakülte zaten kayıtlı.");
    }
}
