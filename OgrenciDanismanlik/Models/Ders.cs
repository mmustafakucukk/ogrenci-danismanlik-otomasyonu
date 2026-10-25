using System.ComponentModel.DataAnnotations;

namespace OgrenciDanismanlik.Models;

public class Ders
{
    public int Id { get; set; }

    [Display(Name = "Ders Kodu")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string DersKodu { get; set; } = "";

    [Display(Name = "Ders Adı")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(150, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string DersAdi { get; set; } = "";

    [Display(Name = "Kredi (AKTS)")]
    [Range(1, 30, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public int Kredi { get; set; } = 5;
}
