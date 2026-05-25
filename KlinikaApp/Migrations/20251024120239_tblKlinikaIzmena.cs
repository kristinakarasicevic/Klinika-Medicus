using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KlinikaApp.Migrations
{
    /// <inheritdoc />
    public partial class tblKlinikaIzmena : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TblKlinike",
                table: "TblKlinike");

            migrationBuilder.RenameTable(
                name: "TblKlinike",
                newName: "tblKlinika");

            migrationBuilder.RenameColumn(
                name: "KartonID",
                table: "tblKlinika",
                newName: "KlinikaID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblKlinika",
                table: "tblKlinika",
                column: "KlinikaID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_tblKlinika",
                table: "tblKlinika");

            migrationBuilder.RenameTable(
                name: "tblKlinika",
                newName: "TblKlinike");

            migrationBuilder.RenameColumn(
                name: "KlinikaID",
                table: "TblKlinike",
                newName: "KartonID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TblKlinike",
                table: "TblKlinike",
                column: "KartonID");
        }
    }
}
