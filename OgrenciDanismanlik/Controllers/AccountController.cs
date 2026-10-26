using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OgrenciDanismanlik.Models;
using OgrenciDanismanlik.Services;

namespace OgrenciDanismanlik.Controllers;

[Authorize]
public class AccountController(SignInManager<Kullanici> girisYoneticisi, UserManager<Kullanici> kullaniciYoneticisi) : Controller
{
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(GirisModel model, string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        // Öğrencinin giriş adı numarasıdır; e-postayla gelinirse hesabın giriş adını bul.
        var kullaniciAdi = model.KullaniciAdi.Trim();
        if (kullaniciAdi.Contains('@'))
            kullaniciAdi = (await kullaniciYoneticisi.FindByEmailAsync(kullaniciAdi))?.UserName ?? kullaniciAdi;

        var sonuc = await girisYoneticisi.PasswordSignInAsync(kullaniciAdi, model.Sifre, model.BeniHatirla, lockoutOnFailure: true);
        if (sonuc.Succeeded)
            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");

        ModelState.AddModelError(string.Empty, sonuc.IsLockedOut
            ? "Çok fazla hatalı deneme yapıldı. Lütfen birkaç dakika sonra tekrar deneyin."
            : "Öğrenci no / e-posta veya şifre hatalı.");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await girisYoneticisi.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult SifreDegistir() => View();

    [HttpPost]
    public async Task<IActionResult> SifreDegistir(SifreDegistirModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var kullanici = await kullaniciYoneticisi.GetUserAsync(User);
        if (kullanici is null)
            return RedirectToAction(nameof(Login));

        var sonuc = await kullaniciYoneticisi.ChangePasswordAsync(kullanici, model.MevcutSifre, model.YeniSifre);
        if (!sonuc.Succeeded)
        {
            ModelState.IdentityHatalariniEkle(sonuc);
            return View(model);
        }

        await girisYoneticisi.RefreshSignInAsync(kullanici);
        TempData["Mesaj"] = "Şifreniz değiştirildi.";
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult ErisimEngellendi() => View();
}
