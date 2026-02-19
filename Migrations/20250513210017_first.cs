using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetExam.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Medicaments",
                columns: table => new
                {
                    IdMedicament = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomCommercial = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    QuantiteDispo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicaments", x => x.IdMedicament);
                });

            migrationBuilder.CreateTable(
                name: "Ordonnances",
                columns: table => new
                {
                    IdOrdonnance = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ordonnances", x => x.IdOrdonnance);
                });

            migrationBuilder.CreateTable(
                name: "OrdonnanceMedicaments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuantitePrescrite = table.Column<int>(type: "int", nullable: false),
                    IdOrdonnance = table.Column<int>(type: "int", nullable: false),
                    IdMedicament = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdonnanceMedicaments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrdonnanceMedicaments_Medicaments_IdMedicament",
                        column: x => x.IdMedicament,
                        principalTable: "Medicaments",
                        principalColumn: "IdMedicament",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdonnanceMedicaments_Ordonnances_IdOrdonnance",
                        column: x => x.IdOrdonnance,
                        principalTable: "Ordonnances",
                        principalColumn: "IdOrdonnance",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    IdPatient = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdOrdonnance = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.IdPatient);
                    table.ForeignKey(
                        name: "FK_Patients_Ordonnances_IdOrdonnance",
                        column: x => x.IdOrdonnance,
                        principalTable: "Ordonnances",
                        principalColumn: "IdOrdonnance",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pharmaciens",
                columns: table => new
                {
                    IdPharmacien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdOrdonnance = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pharmaciens", x => x.IdPharmacien);
                    table.ForeignKey(
                        name: "FK_Pharmaciens_Ordonnances_IdOrdonnance",
                        column: x => x.IdOrdonnance,
                        principalTable: "Ordonnances",
                        principalColumn: "IdOrdonnance",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrdonnanceMedicaments_IdMedicament",
                table: "OrdonnanceMedicaments",
                column: "IdMedicament");

            migrationBuilder.CreateIndex(
                name: "IX_OrdonnanceMedicaments_IdOrdonnance",
                table: "OrdonnanceMedicaments",
                column: "IdOrdonnance");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_IdOrdonnance",
                table: "Patients",
                column: "IdOrdonnance");

            migrationBuilder.CreateIndex(
                name: "IX_Pharmaciens_IdOrdonnance",
                table: "Pharmaciens",
                column: "IdOrdonnance");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrdonnanceMedicaments");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Pharmaciens");

            migrationBuilder.DropTable(
                name: "Medicaments");

            migrationBuilder.DropTable(
                name: "Ordonnances");
        }
    }
}
