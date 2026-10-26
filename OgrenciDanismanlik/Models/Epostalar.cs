namespace OgrenciDanismanlik.Models;

// Öğrenci e-postası numaradan türetilir; personel e-postaları Selçuk uzantılı olmalıdır.
public static class Epostalar
{
    public const string OgrenciUzantisi = "@ogr.selcuk.edu.tr";
    public const string PersonelUzantisi = "@selcuk.edu.tr";

    public static string Ogrenci(string ogrenciNo) => ogrenciNo.Trim() + OgrenciUzantisi;
}
