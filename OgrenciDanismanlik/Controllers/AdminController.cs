using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Controllers;

[Authorize(Roles = Roller.Admin)]
public class AdminController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = new AdminPanoModel
        {
            DanismanSayisi = await db.Danismanlar.CountAsync(),
            OgrenciSayisi = await db.Ogrenciler.CountAsync(),
            DanismansizOgrenciSayisi = await db.Ogrenciler.CountAsync(o => o.DanismanId == null),
            DersSayisi = await db.Dersler.CountAsync(),
            GorusmeSayisi = await db.Gorusmeler.CountAsync(),
            SonGorusmeler = await db.Gorusmeler
                .Include(g => g.Ogrenci)
                .Include(g => g.Danisman).ThenInclude(d => d!.Kullanici)
                .OrderByDescending(g => g.Tarih)
                .Take(5)
                .ToListAsync(),
        };
        return View(model);
    }
}
