using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KlinikaApp.Migrations
{
    /// <inheritdoc />
    public partial class Baseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblPacijent",
                columns: table => new
                {
                    PacijentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JMBG = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    DatumRodjenja = table.Column<DateOnly>(type: "date", nullable: false),
                    Adresa = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblPacij__7471C17D9B8335CF", x => x.PacijentID);
                });

            migrationBuilder.CreateTable(
                name: "tblUloga",
                columns: table => new
                {
                    UlogaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblUloga__DCAB23EB238AC3FC", x => x.UlogaID);
                });

            migrationBuilder.CreateTable(
                name: "tblKarton",
                columns: table => new
                {
                    KartonID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacijentID = table.Column<int>(type: "int", nullable: false),
                    DatumKreiranja = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    HronicneBolesti = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Alergije = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Napomena = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblKarto__BC89931D95635912", x => x.KartonID);
                    table.ForeignKey(
                        name: "FK_tblKarton_Pacijent",
                        column: x => x.PacijentID,
                        principalTable: "tblPacijent",
                        principalColumn: "PacijentID");
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_tblUloga_RoleId",
                        column: x => x.RoleId,
                        principalTable: "tblUloga",
                        principalColumn: "UlogaID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblKorisnik",
                columns: table => new
                {
                    KorisnikID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    UlogaID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblKoris__80B06D61A922EC58", x => x.KorisnikID);
                    table.ForeignKey(
                        name: "FK__tblKorisn__Uloga__3A81B327",
                        column: x => x.UlogaID,
                        principalTable: "tblUloga",
                        principalColumn: "UlogaID");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_tblKorisnik_UserId",
                        column: x => x.UserId,
                        principalTable: "tblKorisnik",
                        principalColumn: "KorisnikID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_tblKorisnik_UserId",
                        column: x => x.UserId,
                        principalTable: "tblKorisnik",
                        principalColumn: "KorisnikID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_tblUloga_RoleId",
                        column: x => x.RoleId,
                        principalTable: "tblUloga",
                        principalColumn: "UlogaID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblKorisnikLogin",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblKorisnikLogin", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_tblKorisnikLogin_tblKorisnik_UserId",
                        column: x => x.UserId,
                        principalTable: "tblKorisnik",
                        principalColumn: "KorisnikID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblKorisnikToken",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblKorisnikToken", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_tblKorisnikToken_tblKorisnik_UserId",
                        column: x => x.UserId,
                        principalTable: "tblKorisnik",
                        principalColumn: "KorisnikID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblTermin",
                columns: table => new
                {
                    TerminID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacijentID = table.Column<int>(type: "int", nullable: false),
                    DoktorID = table.Column<int>(type: "int", nullable: false),
                    VremePocetka = table.Column<DateTime>(type: "datetime", nullable: false),
                    TrajanjeMinuta = table.Column<int>(type: "int", nullable: false, defaultValue: 30),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValue: "Zakazan")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblTermi__42126CB5DA25B662", x => x.TerminID);
                    table.ForeignKey(
                        name: "FK__tblTermin__Dokto__44FF419A",
                        column: x => x.DoktorID,
                        principalTable: "tblKorisnik",
                        principalColumn: "KorisnikID");
                    table.ForeignKey(
                        name: "FK_tblTermin_Pacijent",
                        column: x => x.PacijentID,
                        principalTable: "tblPacijent",
                        principalColumn: "PacijentID");
                });

            migrationBuilder.CreateTable(
                name: "tblIzvestaj",
                columns: table => new
                {
                    IzvestajID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerminID = table.Column<int>(type: "int", nullable: false),
                    DoktorID = table.Column<int>(type: "int", nullable: false),
                    Datum = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    Dijagnoza = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Terapija = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Napomena = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    KartonID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__tblIzves__E97E0337F4757BB3", x => x.IzvestajID);
                    table.ForeignKey(
                        name: "FK__tblIzvest__Dokto__4AB81AF0",
                        column: x => x.DoktorID,
                        principalTable: "tblKorisnik",
                        principalColumn: "KorisnikID");
                    table.ForeignKey(
                        name: "FK__tblIzvest__Termi__49C3F6B7",
                        column: x => x.TerminID,
                        principalTable: "tblTermin",
                        principalColumn: "TerminID");
                    table.ForeignKey(
                        name: "FK_tblIzvestaj_Karton",
                        column: x => x.KartonID,
                        principalTable: "tblKarton",
                        principalColumn: "KartonID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblIzvestaj_DoktorID",
                table: "tblIzvestaj",
                column: "DoktorID");

            migrationBuilder.CreateIndex(
                name: "IX_tblIzvestaj_KartonID",
                table: "tblIzvestaj",
                column: "KartonID");

            migrationBuilder.CreateIndex(
                name: "UQ__tblIzves__42126CB462A5166F",
                table: "tblIzvestaj",
                column: "TerminID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__tblKarto__7471C17C925DB266",
                table: "tblKarton",
                column: "PacijentID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblKorisnik_UlogaID",
                table: "tblKorisnik",
                column: "UlogaID");

            migrationBuilder.CreateIndex(
                name: "UQ__tblKoris__A9D105346F3A3743",
                table: "tblKorisnik",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblKorisnikLogin_UserId",
                table: "tblKorisnikLogin",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UQ__tblPacij__07FF7DCCB5F6E4B9",
                table: "tblPacijent",
                column: "JMBG",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblTermin_DoktorID",
                table: "tblTermin",
                column: "DoktorID");

            migrationBuilder.CreateIndex(
                name: "IX_tblTermin_PacijentID",
                table: "tblTermin",
                column: "PacijentID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "tblIzvestaj");

            migrationBuilder.DropTable(
                name: "tblKorisnikLogin");

            migrationBuilder.DropTable(
                name: "tblKorisnikToken");

            migrationBuilder.DropTable(
                name: "tblTermin");

            migrationBuilder.DropTable(
                name: "tblKarton");

            migrationBuilder.DropTable(
                name: "tblKorisnik");

            migrationBuilder.DropTable(
                name: "tblPacijent");

            migrationBuilder.DropTable(
                name: "tblUloga");
        }
    }
}
