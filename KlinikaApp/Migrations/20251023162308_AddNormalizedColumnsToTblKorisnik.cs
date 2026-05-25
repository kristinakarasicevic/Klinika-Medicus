using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KlinikaApp.Migrations
{
    /// <inheritdoc />
    public partial class AddNormalizedColumnsToTblKorisnik : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NormalizedEmail",
                table: "tblKorisnik",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NormalizedUserName",
                table: "tblKorisnik",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "tblKorisnik",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "tblKorisnik",
                column: "NormalizedUserName",
                unique: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "EmailIndex",
                table: "tblKorisnik");

            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                table: "tblKorisnik");

            migrationBuilder.DropColumn(
                name: "NormalizedEmail",
                table: "tblKorisnik");

            migrationBuilder.DropColumn(
                name: "NormalizedUserName",
                table: "tblKorisnik");
        }
    }
}
