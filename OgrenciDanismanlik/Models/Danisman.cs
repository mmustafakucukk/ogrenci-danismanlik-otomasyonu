using System.ComponentModel.DataAnnotations;

namespace OgrenciDanismanlik.Models;

public class Danisman
{
    public int Id { get; set; }

    public string KullaniciId { get; set; } = "";
    public Kullanici? Kullanici { get; set; }

    [MaxLength(50)]
    public string? Unvan { get; set; }

    [MaxLength(100)]
    public string Bolum { get; set; } = "";

    [MaxLength(20)]
    public string? Telefon { get; set; }

    public List<Ogrenci> Ogrenciler { get; set; } = [];

    public string GorunenAd => $"{Unvan} {Kullanici?.AdSoyad}".Trim();
}
