using System.ComponentModel.DataAnnotations;

namespace OgrenciDanismanlik.Models;

public class Gorusme
{
    public int Id { get; set; }

    public int OgrenciId { get; set; }
    public Ogrenci? Ogrenci { get; set; }

    // Danışman silinirse görüşme kaydı korunur, bu alan boşalır.
    public int? DanismanId { get; set; }
    public Danisman? Danisman { get; set; }

    [Display(Name = "Tarih")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    public DateTime Tarih { get; set; }

    [Display(Name = "Konu")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(200, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Konu { get; set; } = "";

    [Display(Name = "Görüşme Notu")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    public string Not { get; set; } = "";
}
