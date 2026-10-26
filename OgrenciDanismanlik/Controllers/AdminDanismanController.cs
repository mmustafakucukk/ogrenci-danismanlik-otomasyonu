using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

[Authorize(Roles = Roller.Admin)]
public class AdminDanismanController(AppDbContext db, HesapServisi hesaplar, DanismanAktarici aktarici, UserManager<Kullanici> kullaniciYoneticisi) : Controller
{
    public async Task<IActionResult> Index()
    {
        var danismanlar = await db.Danismanlar
            .Include(d => d.Kullanici)
            .Include(d => d.Ogrenciler)
            .OrderBy(d => d.Kullanici!.AdSoyad)
            .ToListAsync();
        return View(danismanlar);
    }

    public IActionResult Ekle() => View("Form", new DanismanFormModel());

    public async Task<IActionResult> IceAktar() => View(await AktarmaOzetiAsync(new DanismanAktarmaModel()));

    [HttpPost]
    public async Task<IActionResult> IceAktar(DanismanAktarmaModel model)
    {
        if (!ModelState.IsValid)
            return View(await AktarmaOzetiAsync(model));

        var sonuc = await aktarici.AktarAsync(model.BaslangicSifresi);
        if (sonuc.Hatalar.Count > 0)
        {
            foreach (var hata in sonuc.Hatalar)
                ModelState.AddModelError(string.Empty, hata);
            ModelState.AddModelError(string.Empty, $"{sonuc.Eklenen} danışman eklendi, {sonuc.Hatalar.Count} kişi eklenemedi.");
            return View(await AktarmaOzetiAsync(model));
        }

        TempData["Mesaj"] = $"{sonuc.Eklenen} danışman eklendi, {sonuc.Atlanan} kişi zaten kayıtlıydı.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<DanismanAktarmaModel> AktarmaOzetiAsync(DanismanAktarmaModel model)
    {
        var liste = await aktarici.ListeyiOkuAsync();
        var kayitli = await aktarici.KayitliEpostalarAsync();
        model.Toplam = liste.Count;
        model.ZatenKayitli = liste.Count(k => kayitli.Contains(kullaniciYoneticisi.NormalizeEmail(k.Eposta)));
        model.Bolumler = liste.GroupBy(k => k.Bolum).Select(g => (g.Key, g.Count())).ToList();
        return model;
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(DanismanFormModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Sifre))
            ModelState.AddModelError(nameof(model.Sifre), "Şifre zorunludur.");
        if (!ModelState.IsValid)
            return View("Form", model);

        var (sonuc, kullanici) = await hesaplar.OlusturAsync(model.AdSoyad, model.Eposta, model.Eposta, model.Sifre!, Roller.Danisman);
        if (!sonuc.Succeeded)
        {
            ModelState.IdentityHatalariniEkle(sonuc);
            return View("Form", model);
        }

        db.Danismanlar.Add(new Danisman
        {
            KullaniciId = kullanici.Id,
            Unvan = model.Unvan,
            Bolum = model.Bolum,
            Telefon = model.Telefon,
        });
        await db.SaveChangesAsync();

        TempData["Mesaj"] = $"{model.AdSoyad} danışman olarak eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var danisman = await db.Danismanlar.Include(d => d.Kullanici).FirstOrDefaultAsync(d => d.Id == id);
        if (danisman is null)
            return NotFound();

        return View("Form", new DanismanFormModel
        {
            Id = danisman.Id,
            AdSoyad = danisman.Kullanici!.AdSoyad,
            Eposta = danisman.Kullanici.Email ?? "",
            Unvan = danisman.Unvan,
            Bolum = danisman.Bolum,
            Telefon = danisman.Telefon,
        });
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle(DanismanFormModel model)
    {
        var danisman = await db.Danismanlar.Include(d => d.Kullanici).FirstOrDefaultAsync(d => d.Id == model.Id);
        if (danisman is null)
            return NotFound();
        if (!ModelState.IsValid)
            return View("Form", model);

        var sonuc = await hesaplar.GuncelleAsync(danisman.Kullanici!, model.AdSoyad, model.Eposta, model.Eposta, model.Sifre);
        if (!sonuc.Succeeded)
        {
            ModelState.IdentityHatalariniEkle(sonuc);
            return View("Form", model);
        }

        danisman.Unvan = model.Unvan;
        danisman.Bolum = model.Bolum;
        danisman.Telefon = model.Telefon;
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Danışman bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var danisman = await db.Danismanlar
            .Include(d => d.Kullanici)
            .Include(d => d.Ogrenciler)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (danisman is null)
            return NotFound();

        // Öğrenciler danışmansız kalır, görüşme kayıtları silinmez.
        await db.Gorusmeler.Where(g => g.DanismanId == id).LoadAsync();
        db.Danismanlar.Remove(danisman);
        await db.SaveChangesAsync();
        await hesaplar.SilAsync(danisman.Kullanici!);

        TempData["Mesaj"] = $"{danisman.Kullanici!.AdSoyad} silindi. Öğrencileri danışmansız olarak işaretlendi.";
        return RedirectToAction(nameof(Index));
    }
}
