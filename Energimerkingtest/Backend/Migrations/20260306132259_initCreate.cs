using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Energimerkingtest.Migrations
{
    /// <inheritdoc />
    public partial class initCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Energikarakter",
                columns: table => new
                {
                    Bokstav = table.Column<string>(type: "TEXT", maxLength: 1, nullable: false),
                    Beskrivelse = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Energikarakter", x => x.Bokstav);
                });

            migrationBuilder.CreateTable(
                name: "Kommune",
                columns: table => new
                {
                    Kommunenummer = table.Column<string>(type: "TEXT", maxLength: 4, nullable: false),
                    Navn = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kommune", x => x.Kommunenummer);
                });

            migrationBuilder.CreateTable(
                name: "Oppvarmingkarakter",
                columns: table => new
                {
                    Kode = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Beskrivelse = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oppvarmingkarakter", x => x.Kode);
                });

            migrationBuilder.CreateTable(
                name: "Eiendom",
                columns: table => new
                {
                    EiendomId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kommunenummer = table.Column<string>(type: "TEXT", maxLength: 4, nullable: false),
                    Gaardsnummer = table.Column<int>(type: "INTEGER", nullable: false),
                    Bruksnummer = table.Column<int>(type: "INTEGER", nullable: false),
                    Festenummer = table.Column<int>(type: "INTEGER", nullable: false),
                    Seksjonsnummer = table.Column<int>(type: "INTEGER", nullable: false),
                    Andelsnummer = table.Column<int>(type: "INTEGER", nullable: false),
                    Adresse = table.Column<string>(type: "TEXT", nullable: true),
                    Postnummer = table.Column<string>(type: "TEXT", nullable: true),
                    Poststed = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Eiendom", x => x.EiendomId);
                    table.ForeignKey(
                        name: "FK_Eiendom_Kommune_Kommunenummer",
                        column: x => x.Kommunenummer,
                        principalTable: "Kommune",
                        principalColumn: "Kommunenummer",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bygning",
                columns: table => new
                {
                    Bygningsnummer = table.Column<string>(type: "TEXT", nullable: false),
                    EiendomId = table.Column<int>(type: "INTEGER", nullable: false),
                    Seksjonsnummer = table.Column<int>(type: "INTEGER", nullable: true),
                    Bygningskategori = table.Column<string>(type: "TEXT", nullable: true),
                    Byggeaar = table.Column<int>(type: "INTEGER", nullable: true),
                    Materialvalg = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bygning", x => x.Bygningsnummer);
                    table.ForeignKey(
                        name: "FK_Bygning_Eiendom_EiendomId",
                        column: x => x.EiendomId,
                        principalTable: "Eiendom",
                        principalColumn: "EiendomId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Energimerke",
                columns: table => new
                {
                    Attestnummer = table.Column<string>(type: "TEXT", nullable: false),
                    Bygningsnummer = table.Column<string>(type: "TEXT", nullable: false),
                    Utstedelsesdato = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TypeRegistrering = table.Column<string>(type: "TEXT", nullable: true),
                    Energikarakter = table.Column<string>(type: "TEXT", nullable: false),
                    Oppvarmingskarakter = table.Column<string>(type: "TEXT", nullable: false),
                    BeregnetLevertEnergiTotaltKwhM2 = table.Column<decimal>(type: "TEXT", nullable: false),
                    BeregnetFossilandel = table.Column<decimal>(type: "TEXT", nullable: true),
                    HarEnergiVurdering = table.Column<bool>(type: "INTEGER", nullable: false),
                    EnergiVurderingDato = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Energimerke", x => x.Attestnummer);
                    table.ForeignKey(
                        name: "FK_Energimerke_Bygning_Bygningsnummer",
                        column: x => x.Bygningsnummer,
                        principalTable: "Bygning",
                        principalColumn: "Bygningsnummer",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Energimerke_Energikarakter_Energikarakter",
                        column: x => x.Energikarakter,
                        principalTable: "Energikarakter",
                        principalColumn: "Bokstav",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Energimerke_Oppvarmingkarakter_Oppvarmingskarakter",
                        column: x => x.Oppvarmingskarakter,
                        principalTable: "Oppvarmingkarakter",
                        principalColumn: "Kode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bygning_EiendomId",
                table: "Bygning",
                column: "EiendomId");

            migrationBuilder.CreateIndex(
                name: "uq_matrikkel",
                table: "Eiendom",
                columns: new[] { "Kommunenummer", "Gaardsnummer", "Bruksnummer", "Festenummer", "Seksjonsnummer", "Andelsnummer" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Energimerke_Bygningsnummer",
                table: "Energimerke",
                column: "Bygningsnummer");

            migrationBuilder.CreateIndex(
                name: "IX_Energimerke_Energikarakter",
                table: "Energimerke",
                column: "Energikarakter");

            migrationBuilder.CreateIndex(
                name: "IX_Energimerke_Oppvarmingskarakter",
                table: "Energimerke",
                column: "Oppvarmingskarakter");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Energimerke");

            migrationBuilder.DropTable(
                name: "Bygning");

            migrationBuilder.DropTable(
                name: "Energikarakter");

            migrationBuilder.DropTable(
                name: "Oppvarmingkarakter");

            migrationBuilder.DropTable(
                name: "Eiendom");

            migrationBuilder.DropTable(
                name: "Kommune");
        }
    }
}
