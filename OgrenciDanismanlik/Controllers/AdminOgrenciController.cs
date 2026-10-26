using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

[Authorize(Roles = Roller.Admin)]
public class AdminOgrenciController(AppDbContext db, HesapServisi hesaplar) : Controller
{
    public async Task<IActionResult> Index(string? q, int? fakulteId)
    {
        var sorgu = db.Ogrenciler
            .Include(o => o.Fakulte)
            .Include(o => o.Danisman).ThenInclude(d => d!.Kullanici)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            sorgu = sorgu.Where(o => o.OgrenciNo.Contains(q) || (o.Ad + " " + o.Soyad).Contains(q));
        if (fakulteId is not null)
            sorgu = sorgu.Where(o => o.FakulteId == fakulteId);

        ViewData["Arama"] = q;
        ViewData["Fakulteler"] = await db.FakulteSecenekleriAsync(fakulteId);
        ViewData["FakulteId"] = fakulteId;
        return View(await sorgu.OrderBy(o => o.OgrenciNo).ToListAsync());
    }

    public async Task<IActionResult> Ekle()
    {
        await SecenekleriHazirlaAsync();
        return View("Form", new OgrenciFormModel());
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(OgrenciFormModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Sifre))
            ModelState.AddModelError(nameof(model.Sifre), "Şifre zorunludur.");
        await OgrenciNoBenzersizMiAsync(model);
        await db.FakulteyiDogrulaAsync(ModelState, model.FakulteId, nameof(model.FakulteId));
        if (!ModelState.IsValid)
            return await FormuTekrarGoster(model);

        var (sonuc, kullanici) = await hesaplar.OlusturAsync($"{model.Ad} {model.Soyad}", model.OgrenciNo.Trim(), model.Eposta, model.Sifre!, Roller.Ogrenci);
        if (!sonuc.Succeeded)
        {
            ModelState.IdentityHatalariniEkle(sonuc);
            return await FormuTekrarGoster(model);
        }

        var ogrenci = new Ogrenci { KullaniciId = kullanici.Id };
        FormdanAktar(model, ogrenci);
        db.Ogrenciler.Add(ogrenci);
        await db.SaveChangesAsync();

        TempData["Mesaj"] = $"{ogrenci.AdSoyad} eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var ogrenci = await db.Ogrenciler.FindAsync(id);
        if (ogrenci is null)
            return NotFound();

        await SecenekleriHazirlaAsync();
        return View("Form", new OgrenciFormModel
        {
            Id = ogrenci.Id,
            OgrenciNo = ogrenci.OgrenciNo,
            Ad = ogrenci.Ad,
            Soyad = ogrenci.Soyad,
            FakulteId = ogrenci.FakulteId,
            Bolum = ogrenci.Bolum,
            Sinif = ogrenci.Sinif,
            Telefon = ogrenci.Telefon,
            DanismanId = ogrenci.DanismanId,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle(OgrenciFormModel model)
    {
        var ogrenci = await db.Ogrenciler.Include(o => o.Kullanici).FirstOrDefaultAsync(o => o.Id == model.Id);
        if (ogrenci is null)
            return NotFound();

        await OgrenciNoBenzersizMiAsync(model);
        await db.FakulteyiDogrulaAsync(ModelState, model.FakulteId, nameof(model.FakulteId));
        if (!ModelState.IsValid)
            return await FormuTekrarGoster(model);

        // Numara değişirse giriş adı ve e-posta da onunla birlikte değişir.
        var sonuc = await hesaplar.GuncelleAsync(ogrenci.Kullanici!, $"{model.Ad} {model.Soyad}", model.OgrenciNo.Trim(), model.Eposta, model.Sifre);
        if (!sonuc.Succeeded)
        {
            ModelState.IdentityHatalariniEkle(sonuc);
            return await FormuTekrarGoster(model);
        }

        FormdanAktar(model, ogrenci);
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Öğrenci bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var ogrenci = await db.Ogrenciler.Include(o => o.Kullanici).FirstOrDefaultAsync(o => o.Id == id);
        if (ogrenci is null)
            return NotFound();

        // Hesap silinince öğrenci kaydı, dersleri ve görüşmeleri de silinir (cascade).
        await hesaplar.SilAsync(ogrenci.Kullanici!);

        TempData["Mesaj"] = $"{ogrenci.AdSoyad} ve tüm kayıtları silindi.";
        return RedirectToAction(nameof(Index));
    }

    private static void FormdanAktar(OgrenciFormModel model, Ogrenci ogrenci)
    {
        ogrenci.OgrenciNo = model.OgrenciNo.Trim();
        ogrenci.Ad = model.Ad;
        ogrenci.Soyad = model.Soyad;
        ogrenci.FakulteId = model.FakulteId;
        ogrenci.Bolum = model.Bolum;
        ogrenci.Sinif = model.Sinif;
        ogrenci.Telefon = model.Telefon;
        ogrenci.DanismanId = model.DanismanId;
    }

    private async Task OgrenciNoBenzersizMiAsync(OgrenciFormModel model)
    {
        if (await db.Ogrenciler.AnyAsync(o => o.OgrenciNo == model.OgrenciNo.Trim() && o.Id != model.Id))
            ModelState.AddModelError(nameof(model.OgrenciNo), "Bu öğrenci numarası başka bir öğrenciye ait.");
    }

    private async Task<IActionResult> FormuTekrarGoster(OgrenciFormModel model)
    {
        await SecenekleriHazirlaAsync();
        return View("Form", model);
    }

    private async Task SecenekleriHazirlaAsync()
    {
        ViewData["Fakulteler"] = await db.FakulteSecenekleriAsync();
        var danismanlar = await db.Danismanlar.Include(d => d.Kullanici).OrderBy(d => d.Kullanici!.AdSoyad).ToListAsync();
        ViewData["Danismanlar"] = new SelectList(danismanlar, nameof(Danisman.Id), nameof(Danisman.GorunenAd));
    }
}
