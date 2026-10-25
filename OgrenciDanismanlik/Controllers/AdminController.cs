using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

[Authorize(Roles = Roller.Admin)]
public class AdminController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var danismanlar = await db.Danismanlar
            .Include(d => d.Kullanici)
            .Select(d => new { d.Unvan, d.Kullanici!.AdSoyad, Sayi = d.Ogrenciler.Count })
            .OrderByDescending(d => d.Sayi)
            .ToListAsync();

        // GANO dağılımı için tüm notlu ders kayıtları bellekte hesaplanır.
        var notKayitlari = await db.OgrenciDersler
            .Include(x => x.Ders)
            .Where(x => x.HarfNotu != null)
            .ToListAsync();
        var ganolar = notKayitlari
            .GroupBy(x => x.OgrenciId)
            .Select(g => GanoHesaplayici.Hesapla(g))
            .Where(g => g is not null)
            .Select(g => g!.Value)
            .ToList();
        var dagilim = new int[GanoHesaplayici.GanoAraliklari.Length];
        foreach (var gano in ganolar)
            dagilim[GanoHesaplayici.AralikIndeksi(gano)]++;

        var ogrenciSayisi = await db.Ogrenciler.CountAsync();
        var model = new AdminPanoModel
        {
            DanismanSayisi = danismanlar.Count,
            OgrenciSayisi = ogrenciSayisi,
            DanismansizOgrenciSayisi = await db.Ogrenciler.CountAsync(o => o.DanismanId == null),
            DersSayisi = await db.Dersler.CountAsync(),
            GorusmeSayisi = await db.Gorusmeler.CountAsync(g => g.Durum == GorusmeDurumu.Tamamlandi),
            PlanliGorusmeSayisi = await db.Gorusmeler.CountAsync(g => g.Durum == GorusmeDurumu.Planlandi),
            SonGorusmeler = await db.Gorusmeler
                .Include(g => g.Ogrenci)
                .Include(g => g.Danisman).ThenInclude(d => d!.Kullanici)
                .Where(g => g.Durum == GorusmeDurumu.Tamamlandi)
                .OrderByDescending(g => g.Tarih)
                .Take(5)
                .ToListAsync(),
            DanismanAdlari = danismanlar.Select(d => $"{d.Unvan} {d.AdSoyad}".Trim()).ToList(),
            DanismanOgrenciSayilari = danismanlar.Select(d => d.Sayi).ToList(),
            GanoDagilimi = dagilim,
            NotuOlmayanOgrenciSayisi = ogrenciSayisi - ganolar.Count,
        };
        return View(model);
    }
}
