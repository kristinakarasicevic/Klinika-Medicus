using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KlinikaApp.Migrations
{
    /// <inheritdoc />
    public partial class PacijentImePrez : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ConcurrencyStamp",
                table: "tblUloga",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Ime",
                table: "tblPacijent",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Prezime",
                table: "tblPacijent",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ime",
                table: "tblPacijent");

            migrationBuilder.DropColumn(
                name: "Prezime",
                table: "tblPacijent");

            migrationBuilder.AlterColumn<string>(
                name: "ConcurrencyStamp",
                table: "tblUloga",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
