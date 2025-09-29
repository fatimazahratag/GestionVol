using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionVol.Migrations
{
    /// <inheritdoc />
    public partial class firstMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Avions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacite = table.Column<int>(type: "int", nullable: true),
                    Ville = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avions", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Pilotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ville = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodePostal = table.Column<int>(type: "int", nullable: false),
                    Salaire = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pilotes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vols",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Jour = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HeureDep = table.Column<TimeSpan>(type: "time", nullable: false),
                    HeureArr = table.Column<TimeSpan>(type: "time", nullable: false),
                    VilleDep = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VilleArr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PiloteID = table.Column<int>(type: "int", nullable: false),
                    AvionID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vols", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Vols_Avions_AvionID",
                        column: x => x.AvionID,
                        principalTable: "Avions",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vols_Pilotes_PiloteID",
                        column: x => x.PiloteID,
                        principalTable: "Pilotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vols_AvionID",
                table: "Vols",
                column: "AvionID");

            migrationBuilder.CreateIndex(
                name: "IX_Vols_PiloteID",
                table: "Vols",
                column: "PiloteID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Vols");

            migrationBuilder.DropTable(
                name: "Avions");

            migrationBuilder.DropTable(
                name: "Pilotes");
        }
    }
}
