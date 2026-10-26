using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDanismanlik.Migrations
{
    /// <inheritdoc />
    public partial class SelcukEpostalari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Öğrenci hesapları: giriş adı öğrenci no, e-posta no@ogr.selcuk.edu.tr.
            migrationBuilder.Sql("""
                UPDATE u SET
                    UserName = o.OgrenciNo,
                    NormalizedUserName = UPPER(o.OgrenciNo COLLATE Latin1_General_100_CI_AS),
                    Email = o.OgrenciNo + '@ogr.selcuk.edu.tr',
                    NormalizedEmail = UPPER(o.OgrenciNo + '@ogr.selcuk.edu.tr' COLLATE Latin1_General_100_CI_AS)
                FROM AspNetUsers u
                JOIN Ogrenciler o ON o.KullaniciId = u.Id;
                """);

            // Admin / danışman hesapları: @ öncesi korunur, uzantı @selcuk.edu.tr olur.
            // Aynı adres zaten varsa o hesaba dokunulmaz (benzersiz giriş adı çakışmasın).
            migrationBuilder.Sql("""
                UPDATE u SET
                    UserName = y.Yeni,
                    NormalizedUserName = UPPER(y.Yeni COLLATE Latin1_General_100_CI_AS),
                    Email = y.Yeni,
                    NormalizedEmail = UPPER(y.Yeni COLLATE Latin1_General_100_CI_AS)
                FROM AspNetUsers u
                CROSS APPLY (SELECT LEFT(u.Email, CHARINDEX('@', u.Email) - 1) + '@selcuk.edu.tr' AS Yeni) y
                WHERE CHARINDEX('@', u.Email) > 1
                  AND u.Email NOT LIKE '%@selcuk.edu.tr'
                  AND NOT EXISTS (SELECT 1 FROM Ogrenciler o WHERE o.KullaniciId = u.Id)
                  AND NOT EXISTS (SELECT 1 FROM AspNetUsers d WHERE d.NormalizedUserName = UPPER(y.Yeni COLLATE Latin1_General_100_CI_AS));
                """);

            migrationBuilder.DropColumn(
                name: "Eposta",
                table: "Ogrenciler");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Eposta",
                table: "Ogrenciler",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            // Eski adresler geri gelmez; kolon hesaptaki e-postayla doldurulur.
            migrationBuilder.Sql("""
                UPDATE o SET Eposta = ISNULL(u.Email, '')
                FROM Ogrenciler o
                JOIN AspNetUsers u ON u.Id = o.KullaniciId;
                """);
        }
    }
}
