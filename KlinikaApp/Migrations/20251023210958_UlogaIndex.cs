using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KlinikaApp.Migrations
{
    /// <inheritdoc />
    public partial class UlogaIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "tblUloga",
            column: "NormalizedName",
            unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
