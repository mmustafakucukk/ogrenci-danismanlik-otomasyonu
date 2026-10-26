using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OgrenciDanismanlik.Models;

public class GirisModel
{
    // Öğrenciler numarasıyla, personel e-postasıyla girer.
    [Display(Name = "Öğrenci no veya e-posta")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    public string KullaniciAdi { get; set; } = "";

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = "";

    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }
}

public class SifreDegistirModel
{
    [Display(Name = "Mevcut şifre")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Password)]
    public string MevcutSifre { get; set; } = "";

    [Display(Name = "Yeni şifre")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Password)]
    public string YeniSifre { get; set; } = "";

    [Display(Name = "Yeni şifre (tekrar)")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Password)]
    [Compare(nameof(YeniSifre), ErrorMessage = "Şifreler eşleşmiyor.")]
    public string YeniSifreTekrar { get; set; } = "";
}

public class DanismanFormModel
{
    public int Id { get; set; }

    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "Unvan")]
    [MaxLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string? Unvan { get; set; }

    [Display(Name = "Bölüm")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Bolum { get; set; } = "";

    [Display(Name = "Telefon")]
    [MaxLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string? Telefon { get; set; }

    [Display(Name = "E-posta (giriş adı)")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
    [RegularExpression(@"^[^@\s]+@selcuk\.edu\.tr$", ErrorMessage = "E-posta @selcuk.edu.tr uzantılı olmalıdır.")]
    public string Eposta { get; set; } = "";

    // Eklerken zorunlu, düzenlerken boş bırakılırsa şifre değişmez.
    [Display(Name = "Şifre")]
    [DataType(DataType.Password)]
    public string? Sifre { get; set; }
}

public class DanismanAktarmaModel
{
    // Şifre kuralı Program.cs'teki Identity ayarlarıyla aynı.
    [Display(Name = "Başlangıç şifresi")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-zçğıöşü])(?=.*\d).{6,}$", ErrorMessage = "Şifre en az 6 karakter olmalı, en az bir küçük harf ve bir rakam içermelidir.")]
    public string BaslangicSifresi { get; set; } = "";

    // Yalnızca gösterim için.
    public int Toplam { get; set; }
    public int ZatenKayitli { get; set; }
    public List<(string Bolum, int Sayi)> Bolumler { get; set; } = [];
}

public class OgrenciFormModel
{
    public int Id { get; set; }

    [Display(Name = "Öğrenci No")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [RegularExpression(@"^\s*\d+\s*$", ErrorMessage = "{0} yalnızca rakamlardan oluşmalıdır.")]
    public string OgrenciNo { get; set; } = "";

    [Display(Name = "Ad")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Ad { get; set; } = "";

    [Display(Name = "Soyad")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Soyad { get; set; } = "";

    [Display(Name = "Fakülte")]
    [Required(ErrorMessage = "{0} seçin.")]
    public int? FakulteId { get; set; }

    [Display(Name = "Bölüm")]
    [Required(ErrorMessage = "{0} zorunludur.")]
    [MaxLength(100, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string Bolum { get; set; } = "";

    [Display(Name = "Sınıf")]
    [Range(1, 7, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public int Sinif { get; set; } = 1;

    [Display(Name = "Telefon")]
    [MaxLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string? Telefon { get; set; }

    // Formdan gelmez; numaradan türetilip salt okunur gösterilir.
    [Display(Name = "E-posta")]
    public string Eposta => Epostalar.Ogrenci(OgrenciNo);

    [Display(Name = "Şifre")]
    [DataType(DataType.Password)]
    public string? Sifre { get; set; }

    [Display(Name = "Danışman")]
    public int? DanismanId { get; set; }
}

// Öğrencinin kendi değiştirebildiği alanlar.
public class OgrenciIletisimModel
{
    [Display(Name = "Telefon")]
    [MaxLength(20, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    public string? Telefon { get; set; }
}

public class OgrenciDetayModel
{
    public required Ogrenci Ogrenci { get; init; }
    public decimal? Gano { get; init; }
    public bool BilgiDuzenlenebilir { get; init; }
    // Öğrenci kendi panelinde yalnızca iletişim bilgilerini düzenler.
    public bool IletisimDuzenlenebilir { get; init; }
    public bool DersDuzenlenebilir { get; init; }
    public bool GorusmeDuzenlenebilir { get; init; }
    // Öğrenci panelinde dersler ve görüşmeler ayrı sayfalarda (sol menü) gösterildiği için sekmeler gizlenir.
    public bool DersSekmesi { get; init; } = true;
    public bool GorusmeSekmesi { get; init; } = true;
    public SelectList? DersSecenekleri { get; init; }
}

// Öğrencinin not ekranı: her yarıyıl ayrı tablo.
public class NotlarModel
{
    public required Ogrenci Ogrenci { get; init; }
    public decimal? Gano { get; init; }
    public List<YariyilNotlari> Yariyillar { get; init; } = [];
}

public record YariyilNotlari(string Donem, List<OgrenciDers> Dersler, decimal? Ortalama);

// Danışmanın tek bir ders kaydının notlarını düzenlediği form.
public class NotFormModel
{
    public int KayitId { get; set; }

    // Yalnızca gösterim için.
    public string OgrenciAdi { get; set; } = "";
    public int OgrenciId { get; set; }
    public string DersBilgisi { get; set; } = "";
    public string Donem { get; set; } = "";

    [Display(Name = "Ara Sınav 1")]
    [Range(0, 100, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public int? AraSinav1 { get; set; }

    [Display(Name = "Ara Sınav 2")]
    [Range(0, 100, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public int? AraSinav2 { get; set; }

    [Display(Name = "Genel Sınav")]
    [Range(0, 100, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public int? GenelSinav { get; set; }

    [Display(Name = "Bütünleme")]
    [Range(0, 100, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public int? Butunleme { get; set; }

    [Display(Name = "Tek Ders")]
    [Range(0, 100, ErrorMessage = "{0} {1} ile {2} arasında olmalıdır.")]
    public int? TekDers { get; set; }

    [Display(Name = "Muaf")]
    public bool Muaf { get; set; }

    [Display(Name = "Harf notu")]
    public string? HarfNotu { get; set; }
}

public class GorusmeListeModel
{
    public List<Gorusme> Yaklasan { get; init; } = [];
    public List<Gorusme> Gecmis { get; init; } = [];
}

public class AdminPanoModel
{
    public int PlanliGorusmeSayisi { get; init; }
    public int DanismanSayisi { get; init; }
    public int OgrenciSayisi { get; init; }
    public int DanismansizOgrenciSayisi { get; init; }
    public int DersSayisi { get; init; }
    public int GorusmeSayisi { get; init; }
    public List<Gorusme> SonGorusmeler { get; init; } = [];

    // Grafikler
    public List<string> DanismanAdlari { get; init; } = [];
    public List<int> DanismanOgrenciSayilari { get; init; } = [];
    public int[] GanoDagilimi { get; init; } = new int[5];
    public int NotuOlmayanOgrenciSayisi { get; init; }
}
