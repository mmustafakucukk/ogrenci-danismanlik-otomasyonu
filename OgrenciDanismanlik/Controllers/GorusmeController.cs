using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OgrenciDanismanlik.Data;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

// Görüşmeyi yalnızca danışman açar, yalnızca kendi öğrencileri için.
[Authorize(Roles = Roller.Danisman)]
public class GorusmeController(AppDbContext db, UserManager<Kullanici> kullaniciYoneticisi) : Controller
{
    public async Task<IActionResult> Index()
    {
        var danismanId = await DanismanIdAsync();
        var gorusmeler = await db.Gorusmeler
            .Include(g => g.Ogrenci)
            .Where(g => danismanId != null && g.Ogrenci!.DanismanId == danismanId)
            .ToListAsync();

        return View(new GorusmeListeModel
        {
            Yaklasan = gorusmeler.Where(g => g.Durum == GorusmeDurumu.Planlandi).OrderBy(g => g.Tarih).ToList(),
            Gecmis = gorusmeler.Where(g => g.Durum != GorusmeDurumu.Planlandi).OrderByDescending(g => g.Tarih).ToList(),
        });
    }

    // ogrenciId verilirse öğrenci formda seçili gelir (öğrenci kartından açılış).
    public async Task<IActionResult> Ekle(int? ogrenciId, string? donus)
    {
        if (ogrenciId is not null && await OgrenciBulAsync(ogrenciId.Value) is null)
            return NotFound();

        var simdi = DateTime.Now;
        var gorusme = new Gorusme
        {
            OgrenciId = ogrenciId ?? 0,
            Tarih = new DateTime(simdi.Year, simdi.Month, simdi.Day, simdi.Hour, 0, 0).AddHours(1),
            Durum = GorusmeDurumu.Planlandi,
        };
        return await FormGosterAsync(gorusme, donus);
    }

    [HttpPost]
    public async Task<IActionResult> Ekle([Bind("OgrenciId,Tarih,Durum,Yer,Konu,Not")] Gorusme gorusme, string? donus)
    {
        var ogrenci = gorusme.OgrenciId == 0 ? null : await OgrenciBulAsync(gorusme.OgrenciId);
        if (gorusme.OgrenciId == 0)
            ModelState.AddModelError(nameof(gorusme.OgrenciId), "Öğrenci seçin.");
        else if (ogrenci is null)
            return NotFound();
        DurumuDogrula(gorusme);
        if (!ModelState.IsValid)
            return await FormGosterAsync(gorusme, donus);

        gorusme.DanismanId = ogrenci!.DanismanId;
        gorusme.Not ??= "";
        db.Gorusmeler.Add(gorusme);
        await db.SaveChangesAsync();

        TempData["Mesaj"] = gorusme.Durum == GorusmeDurumu.Planlandi
            ? $"{ogrenci.AdSoyad} ile {gorusme.Tarih:dd MMMM HH:mm} için görüşme planlandı."
            : "Görüşme kaydedildi.";
        return Don(donus, gorusme.OgrenciId);
    }

    // tamamla=true: planlı görüşmeyi "Tamamlandı" yapıp not girmek için açar.
    public async Task<IActionResult> Duzenle(int id, bool tamamla, string? donus)
    {
        var gorusme = await GorusmeBulAsync(id);
        if (gorusme is null)
            return NotFound();

        if (tamamla)
        {
            gorusme.Durum = GorusmeDurumu.Tamamlandi;
            ViewData["Tamamla"] = true;
        }
        return await FormGosterAsync(gorusme, donus);
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, [Bind("Tarih,Durum,Yer,Konu,Not")] Gorusme form, string? donus)
    {
        var gorusme = await GorusmeBulAsync(id);
        if (gorusme is null)
            return NotFound();

        form.Id = id;
        form.OgrenciId = gorusme.OgrenciId;
        DurumuDogrula(form);
        if (!ModelState.IsValid)
            return await FormGosterAsync(form, donus);

        gorusme.Tarih = form.Tarih;
        gorusme.Durum = form.Durum;
        gorusme.Yer = form.Yer;
        gorusme.Konu = form.Konu;
        gorusme.Not = form.Not ?? "";
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Görüşme güncellendi.";
        return Don(donus, gorusme.OgrenciId);
    }

    [HttpPost]
    public async Task<IActionResult> IptalEt(int id, string? donus)
    {
        var gorusme = await GorusmeBulAsync(id);
        if (gorusme is null)
            return NotFound();

        if (gorusme.Durum == GorusmeDurumu.Planlandi)
        {
            gorusme.Durum = GorusmeDurumu.IptalEdildi;
            await db.SaveChangesAsync();
            TempData["Mesaj"] = "Görüşme iptal edildi.";
        }
        return Don(donus, gorusme.OgrenciId);
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id, string? donus)
    {
        var gorusme = await GorusmeBulAsync(id);
        if (gorusme is null)
            return NotFound();

        db.Gorusmeler.Remove(gorusme);
        await db.SaveChangesAsync();

        TempData["Mesaj"] = "Görüşme silindi.";
        return Don(donus, gorusme.OgrenciId);
    }

    private void DurumuDogrula(Gorusme gorusme)
    {
        if (!Enum.IsDefined(gorusme.Durum))
            ModelState.AddModelError(nameof(gorusme.Durum), "Geçersiz durum.");
        if (gorusme.Durum == GorusmeDurumu.Tamamlandi && string.IsNullOrWhiteSpace(gorusme.Not))
            ModelState.AddModelError(nameof(gorusme.Not), "Tamamlanan görüşme için görüşme notu zorunludur.");
    }

    private async Task<IActionResult> FormGosterAsync(Gorusme gorusme, string? donus)
    {
        var danismanId = await DanismanIdAsync();
        var ogrenciler = await db.Ogrenciler
            .Where(o => danismanId != null && o.DanismanId == danismanId)
            .OrderBy(o => o.Ad).ThenBy(o => o.Soyad)
            .Select(o => new { o.Id, Ad = o.Ad + " " + o.Soyad + " (" + o.OgrenciNo + ")" })
            .ToListAsync();
        ViewData["Ogrenciler"] = new SelectList(ogrenciler, "Id", "Ad", gorusme.OgrenciId);
        ViewData["OgrenciAdi"] = ogrenciler.FirstOrDefault(o => o.Id == gorusme.OgrenciId)?.Ad;
        ViewData["Donus"] = donus;
        return View("Form", gorusme);
    }

    // Öğrenci kartından gelindiyse oraya, değilse Görüşmeler sayfasına döner.
    private IActionResult Don(string? donus, int ogrenciId) =>
        donus == "ogrenci"
            ? RedirectToAction("Detay", "Danisman", new { id = ogrenciId }, "gorusmeler")
            : RedirectToAction(nameof(Index));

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
