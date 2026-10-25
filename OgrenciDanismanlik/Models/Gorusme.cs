using System.ComponentModel.DataAnnotations;

namespace OgrenciDanismanlik.Models;

public enum GorusmeDurumu
{
    [Display(Name = "Planlandı")]
    Planlandi = 0,

    [Display(Name = "Tamamlandı")]
    Tamamlandi = 1,

    [Display(Name = "İptal edildi")]
    IptalEdildi = 2,
}

public class Gorusme
{
    public int Id { get; set; }

    [Display(Name = "Öğrenci")]
    public int OgrenciId { get; set; }
    public Ogrenci? Ogrenci { get; set; }

    // Danışman silinirse görüşme kaydı korunur, bu alan boşalır.
    public int? DanismanId { get; set; }
    public Danisman? Danisman { get; set; }

    [Display(Name = "Tarih ve saat")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    public DateTime Tarih { get; set; }

    [Display(Name = "Durum")]
    public GorusmeDurumu Durum { get; set; } = GorusmeDurumu.Planlandi;

    // Oda numarası ya da çevrim içi toplantı linki.
    [Display(Name = "Yer")]
    [MaxLength(200, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string? Yer { get; set; }

    [Display(Name = "Konu")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(200, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Konu { get; set; } = "";

    // Planlı görüşmede boş olabilir; görüşme tamamlanırken zorunlu.
    [Display(Name = "Görüşme notu")]
    public string Not { get; set; } = "";

    public bool YerLinkMi => Uri.TryCreate(Yer, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
}
