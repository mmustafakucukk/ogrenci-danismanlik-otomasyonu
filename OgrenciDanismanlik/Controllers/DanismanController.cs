using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

// Admin tüm öğrencileri, danışman yalnızca kendisine atanmış öğrencileri görür.
[Authorize(Roles = Roller.Admin + "," + Roller.Danisman)]
public class DanismanController(AppDbContext db, UserManager<Kullanici> kullaniciYoneticisi) : Controller
{
    public async Task<IActionResult> Index(string? q)
    {
        var sorgu = (await ErisilebilirOgrencilerAsync())
            .Include(o => o.Fakulte)
            .Include(o => o.Dersler).ThenInclude(x => x.Ders)
            .Include(o => o.Gorusmeler)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            sorgu = sorgu.Where(o => o.OgrenciNo.Contains(q) || (o.Ad + " " + o.Soyad).Contains(q));

        ViewData["Arama"] = q;
        return View(await sorgu.OrderBy(o => o.Ad).ThenBy(o => o.Soyad).AsSplitQuery().ToListAsync());
    }

    public async Task<IActionResult> Detay(int id)
    {
        var ogrenci = await (await ErisilebilirOgrencilerAsync())
            .Include(o => o.Fakulte)
            .Include(o => o.Danisman).ThenInclude(d => d!.Kullanici)
            .Include(o => o.Dersler).ThenInclude(x => x.Ders)
            .Include(o => o.Gorusmeler).ThenInclude(g => g.Danisman).ThenInclude(d => d!.Kullanici)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == id);
        if (ogrenci is null)
            return NotFound();

        var dersler = await db.Dersler.OrderBy(d => d.DersKodu).ToListAsync();
        return View(new OgrenciDetayModel
        {
            Ogrenci = ogrenci,
            Gano = GanoHesaplayici.Hesapla(ogrenci.Dersler),
            BilgiDuzenlenebilir = true,
            DersDuzenlenebilir = true,
            // Görüşme notunu yalnızca danışman tutar, admin okur.
            GorusmeDuzenlenebilir = User.IsInRole(Roller.Danisman),
            DersSecenekleri = new SelectList(dersler.Select(d => new { d.Id, Ad = $"{d.DersKodu} - {d.DersAdi} ({d.Kredi} AKTS)" }), "Id", "Ad"),
        });
    }

    public async Task<IActionResult> BilgiDuzenle(int id)
    {
        var ogrenci = await (await ErisilebilirOgrencilerAsync()).FirstOrDefaultAsync(o => o.Id == id);
        if (ogrenci is null)
            return NotFound();

        ViewData["Fakulteler"] = await db.FakulteSecenekleriAsync();
        return View(new OgrenciFormModel
        {
            Id = ogrenci.Id,
            OgrenciNo = ogrenci.OgrenciNo,
            Ad = ogrenci.Ad,
            Soyad = ogrenci.Soyad,
            FakulteId = ogrenci.FakulteId,
            Bolum = ogrenci.Bolum,
            Sinif = ogrenci.Sinif,
            Telefon = ogrenci.Telefon,
            Eposta = ogrenci.Eposta,
        });
    }

    // Numara, e-posta ve danışman ataması admin'e ait; burada yalnızca iletişim ve okul bilgileri güncellenir.
    [HttpPost]
    public async Task<IActionResult> BilgiDuzenle(OgrenciFormModel model)
    {
        var ogrenci = await (await ErisilebilirOgrencilerAsync()).Include(o => o.Kullanici).FirstOrDefaultAsync(o => o.Id == model.Id);
        if (ogrenci is null)
            return NotFound();

        model.OgrenciNo = ogrenci.OgrenciNo;
        model.Eposta = ogrenci.Eposta;
        ModelState.Remove(nameof(model.OgrenciNo));
        ModelState.Remove(nameof(model.Eposta));
        await db.FakulteyiDogrulaAsync(ModelState, model.FakulteId, nameof(model.FakulteId));
        if (!ModelState.IsValid)
        {
            ViewData["Fakulteler"] = await db.FakulteSecenekleriAsync();
            return View(model);
        }

        ogrenci.Ad = model.Ad;
        ogrenci.Soyad = model.Soyad;
        ogrenci.FakulteId = model.FakulteId;
        ogrenci.Bolum = model.Bolum;
        ogrenci.Sinif = model.Sinif;
        ogrenci.Telefon = model.Telefon;
        ogrenci.Kullanici!.AdSoyad = ogrenci.AdSoyad;
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Öğrenci bilgileri güncellendi.";
        return RedirectToAction(nameof(Detay), new { id = ogrenci.Id });
    }

    [HttpPost]
    public async Task<IActionResult> DersEkle(int ogrenciId, int dersId, string? donem, string? harfNotu)
    {
        if (!await (await ErisilebilirOgrencilerAsync()).AnyAsync(o => o.Id == ogrenciId))
            return NotFound();

        donem = donem?.Trim();
        harfNotu = string.IsNullOrWhiteSpace(harfNotu) ? null : harfNotu;

        if (string.IsNullOrEmpty(donem) || !await db.Dersler.AnyAsync(d => d.Id == dersId) || !GanoHesaplayici.GecerliMi(harfNotu))
            TempData["Hata"] = "Ders, dönem ve not bilgilerini kontrol edin.";
        else if (await db.OgrenciDersler.AnyAsync(x => x.OgrenciId == ogrenciId && x.DersId == dersId && x.Donem == donem))
            TempData["Hata"] = "Bu ders bu dönem için zaten eklenmiş.";
        else
        {
            db.OgrenciDersler.Add(new OgrenciDers { OgrenciId = ogrenciId, DersId = dersId, Donem = donem, HarfNotu = harfNotu });
            await db.SaveChangesAsync();
            TempData["Mesaj"] = "Ders eklendi.";
        }

        return RedirectToAction(nameof(Detay), null, new { id = ogrenciId }, "dersler");
    }

    [HttpPost]
    public async Task<IActionResult> NotGuncelle(int kayitId, string? harfNotu)
    {
        var kayit = await DersKaydiBulAsync(kayitId);
        if (kayit is null)
            return NotFound();

        harfNotu = string.IsNullOrWhiteSpace(harfNotu) ? null : harfNotu;
        if (!GanoHesaplayici.GecerliMi(harfNotu))
        {
            TempData["Hata"] = "Geçersiz harf notu.";
        }
        else
        {
            kayit.HarfNotu = harfNotu;
            await db.SaveChangesAsync();
            TempData["Mesaj"] = "Not kaydedildi.";
        }

        return RedirectToAction(nameof(Detay), null, new { id = kayit.OgrenciId }, "dersler");
    }

    [HttpPost]
    public async Task<IActionResult> DersKaydiSil(int kayitId)
    {
        var kayit = await DersKaydiBulAsync(kayitId);
        if (kayit is null)
            return NotFound();

        db.OgrenciDersler.Remove(kayit);
        await db.SaveChangesAsync();
        TempData["Mesaj"] = "Ders kaydı silindi.";
        return RedirectToAction(nameof(Detay), null, new { id = kayit.OgrenciId }, "dersler");
    }

    private async Task<OgrenciDers?> DersKaydiBulAsync(int kayitId)
    {
        var ogrenciler = await ErisilebilirOgrencilerAsync();
        return await db.OgrenciDersler.FirstOrDefaultAsync(x => x.Id == kayitId && ogrenciler.Any(o => o.Id == x.OgrenciId));
    }

    private async Task<IQueryable<Ogrenci>> ErisilebilirOgrencilerAsync()
    {
        if (User.IsInRole(Roller.Admin))
            return db.Ogrenciler;

        var danismanId = await db.DanismanIdAsync(kullaniciYoneticisi.GetUserId(User));
        return danismanId is null
            ? db.Ogrenciler.Where(o => false)
            : db.Ogrenciler.Where(o => o.DanismanId == danismanId);
    }
}
