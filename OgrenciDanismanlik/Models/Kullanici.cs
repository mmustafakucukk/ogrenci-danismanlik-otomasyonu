using Microsoft.AspNetCore.Identity;

namespace OgrenciDanismanlik.Models;

public class Kullanici : IdentityUser
{
    public string AdSoyad { get; set; } = "";
}
