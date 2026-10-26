using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciDanismanlik.Migrations
{
    /// <inheritdoc />
    public partial class SinavNotlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AraSinav1",
                table: "OgrenciDersler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AraSinav2",
                table: "OgrenciDersler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Butunleme",
                table: "OgrenciDersler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GenelSinav",
                table: "OgrenciDersler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Muaf",
                table: "OgrenciDersler",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TekDers",
                table: "OgrenciDersler",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AraSinav1",
                table: "OgrenciDersler");

            migrationBuilder.DropColumn(
                name: "AraSinav2",
                table: "OgrenciDersler");

            migrationBuilder.DropColumn(
                name: "Butunleme",
                table: "OgrenciDersler");

            migrationBuilder.DropColumn(
                name: "GenelSinav",
                table: "OgrenciDersler");

            migrationBuilder.DropColumn(
                name: "Muaf",
                table: "OgrenciDersler");

            migrationBuilder.DropColumn(
                name: "TekDers",
                table: "OgrenciDersler");
        }
    }
}
