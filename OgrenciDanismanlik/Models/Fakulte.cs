using System.ComponentModel.DataAnnotations;

namespace OgrenciDanismanlik.Models;

public class Fakulte
{
    public int Id { get; set; }

    [Display(Name = "Fakülte adı")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(150, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Ad { get; set; } = "";

    public List<Ogrenci> Ogrenciler { get; set; } = [];

    // selcuk.edu.tr Akademik > Fakülteler sayfasındaki 24 fakülte (Ekim 2026).
    public static readonly string[] SelcukFakulteleri =
    [
        "Akşehir İktisadi ve İdari Bilimler Fakültesi",
        "Akşehir Mühendislik ve Mimarlık Fakültesi",
        "Beyşehir Ali Akkanat İşletme Fakültesi",
        "Beyşehir Ali Akkanat Turizm Fakültesi",
        "Eczacılık Fakültesi",
        "Edebiyat Fakültesi",
        "Eğitim Fakültesi",
        "Fen Fakültesi",
        "Güzel Sanatlar Fakültesi",
        "Hemşirelik Fakültesi",
        "Hukuk Fakültesi",
        "İktisadi ve İdari Bilimler Fakültesi",
        "İlahiyat Fakültesi",
        "İletişim Fakültesi",
        "Kulu Sağlık Bilimleri Fakültesi",
        "Mimarlık ve Tasarım Fakültesi",
        "Nezahat Keleşoğlu Diş Hekimliği Fakültesi",
        "Sağlık Bilimleri Fakültesi",
        "Spor Bilimleri Fakültesi",
        "Teknoloji Fakültesi",
        "Tıp Fakültesi",
        "Turizm Fakültesi",
        "Veteriner Fakültesi",
        "Ziraat Fakültesi",
    ];
}
