using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KlinikaApp.Migrations
{
    /// <inheritdoc />
    public partial class tblKorisnikIzmena : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Biografija",
                table: "tblKorisnik",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Slika",
                table: "tblKorisnik",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Biografija",
                table: "tblKorisnik");

            migrationBuilder.DropColumn(
                name: "Slika",
                table: "tblKorisnik");
        }
    }
}
