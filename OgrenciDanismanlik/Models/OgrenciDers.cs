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
}
