using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OgrenciDanismanlik.Models;

namespace OgrenciDanismanlik.Controllers;

public class HomeController : Controller
{
    // Giriş yapan kullanıcıyı rolüne göre kendi ana sayfasına yönlendirir.
    [Authorize]
    public IActionResult Index()
    {
        if (User.IsInRole(Roller.Admin))
            return RedirectToAction("Index", "Admin");
        if (User.IsInRole(Roller.Danisman))
            return RedirectToAction("Index", "Danisman");
        if (User.IsInRole(Roller.Ogrenci))
            return RedirectToAction("Index", "OgrenciPanel");

        return RedirectToAction("ErisimEngellendi", "Account");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
