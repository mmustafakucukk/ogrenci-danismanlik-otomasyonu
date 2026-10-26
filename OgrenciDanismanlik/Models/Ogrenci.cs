using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OgrenciDanismanlik.Models;

public class Ogrenci
{
    public int Id { get; set; }

    public string KullaniciId { get; set; } = "";
    public Kullanici? Kullanici { get; set; }

    [MaxLength(20)]
    public string OgrenciNo { get; set; } = "";

    [MaxLength(50)]
    public string Ad { get; set; } = "";

    [MaxLength(50)]
    public string Soyad { get; set; } = "";

    // Veritabanında boş olabilir (eski kayıtlar); formlarda zorunlu.
    public int? FakulteId { get; set; }
    public Fakulte? Fakulte { get; set; }

    [MaxLength(100)]
    public string Bolum { get; set; } = "";

    public int Sinif { get; set; }

    [MaxLength(20)]
    public string? Telefon { get; set; }

    // Veritabanında tutulmaz; her zaman öğrenci numarasından oluşur.
    [NotMapped]
    public string Eposta => Epostalar.Ogrenci(OgrenciNo);

    public int? DanismanId { get; set; }
    public Danisman? Danisman { get; set; }

    public List<OgrenciDers> Dersler { get; set; } = [];
    public List<Gorusme> Gorusmeler { get; set; } = [];

    public string AdSoyad => $"{Ad} {Soyad}";
}
