using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OgrenciDanismanlik.Migrations
{
    /// <inheritdoc />
    public partial class Fakulteler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FakulteId",
                table: "Ogrenciler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Fakulteler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fakulteler", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Fakulteler",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Akşehir İktisadi ve İdari Bilimler Fakültesi" },
                    { 2, "Akşehir Mühendislik ve Mimarlık Fakültesi" },
                    { 3, "Beyşehir Ali Akkanat İşletme Fakültesi" },
                    { 4, "Beyşehir Ali Akkanat Turizm Fakültesi" },
                    { 5, "Eczacılık Fakültesi" },
                    { 6, "Edebiyat Fakültesi" },
                    { 7, "Eğitim Fakültesi" },
                    { 8, "Fen Fakültesi" },
                    { 9, "Güzel Sanatlar Fakültesi" },
                    { 10, "Hemşirelik Fakültesi" },
                    { 11, "Hukuk Fakültesi" },
                    { 12, "İktisadi ve İdari Bilimler Fakültesi" },
                    { 13, "İlahiyat Fakültesi" },
                    { 14, "İletişim Fakültesi" },
                    { 15, "Kulu Sağlık Bilimleri Fakültesi" },
                    { 16, "Mimarlık ve Tasarım Fakültesi" },
                    { 17, "Nezahat Keleşoğlu Diş Hekimliği Fakültesi" },
                    { 18, "Sağlık Bilimleri Fakültesi" },
                    { 19, "Spor Bilimleri Fakültesi" },
                    { 20, "Teknoloji Fakültesi" },
                    { 21, "Tıp Fakültesi" },
                    { 22, "Turizm Fakültesi" },
                    { 23, "Veteriner Fakültesi" },
                    { 24, "Ziraat Fakültesi" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ogrenciler_FakulteId",
                table: "Ogrenciler",
                column: "FakulteId");

            migrationBuilder.CreateIndex(
                name: "IX_Fakulteler_Ad",
                table: "Fakulteler",
                column: "Ad",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Ogrenciler_Fakulteler_FakulteId",
                table: "Ogrenciler",
                column: "FakulteId",
                principalTable: "Fakulteler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Selçuk'ta Bilgisayar Mühendisliği Teknoloji Fakültesi'nde (Id 20).
            migrationBuilder.Sql(
                "UPDATE Ogrenciler SET FakulteId = 20 WHERE FakulteId IS NULL AND Bolum LIKE N'Bilgisayar%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ogrenciler_Fakulteler_FakulteId",
                table: "Ogrenciler");

            migrationBuilder.DropTable(
                name: "Fakulteler");

            migrationBuilder.DropIndex(
                name: "IX_Ogrenciler_FakulteId",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "FakulteId",
                table: "Ogrenciler");
        }
    }
}
