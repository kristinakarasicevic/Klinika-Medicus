using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KlinikaApp.Migrations
{
    /// <inheritdoc />
    public partial class UlogaIzmena : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConcurrencyStamp",
                table: "tblUloga",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedName",
                table: "tblUloga",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);
            /*
            migrationBuilder.CreateIndex(
    name: "RoleNameIndex",
    table: "tblUloga",
    column: "NormalizedName",
    unique: true);*/
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "tblUloga");

            migrationBuilder.DropColumn(
                name: "ConcurrencyStamp",
                table: "tblUloga");

            migrationBuilder.DropColumn(
                name: "NormalizedName",
                table: "tblUloga");
        }
    }
}
