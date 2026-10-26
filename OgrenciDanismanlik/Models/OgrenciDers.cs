using System.ComponentModel.DataAnnotations;

namespace OgrenciDanismanlik.Models;

public class OgrenciDers
{
    public int Id { get; set; }

    public int OgrenciId { get; set; }
    public Ogrenci? Ogrenci { get; set; }

    public int DersId { get; set; }
    public Ders? Ders { get; set; }

    [MaxLength(30)]
    public string Donem { get; set; } = "";

    // Boşsa ders devam ediyor demektir, GANO'ya katılmaz.
    [MaxLength(2)]
    public string? HarfNotu { get; set; }

    // Sınav puanları (0-100); girilmeyenler boş kalır. Harf notu bunlardan hesaplanmaz, danışman girer.
    public int? AraSinav1 { get; set; }
    public int? AraSinav2 { get; set; }
    public int? GenelSinav { get; set; }
    public int? Butunleme { get; set; }
    public int? TekDers { get; set; }

    public bool Muaf { get; set; }
}
