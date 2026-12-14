using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Semoctom.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CommunauteCommunes",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nom = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunauteCommunes", x => x.Code);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Dechetterie",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Adresse = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Telephone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Horaires = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Responsable = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dechetterie", x => x.Code);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TypePAV",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Libelle = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Couleur = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypePAV", x => x.Code);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Commune",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nom = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Population = table.Column<int>(type: "int", nullable: false),
                    NbFoyers = table.Column<int>(type: "int", nullable: false),
                    CodeCommunaute = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commune", x => x.Code);
                    table.ForeignKey(
                        name: "FK_Commune_CommunauteCommunes_CodeCommunaute",
                        column: x => x.CodeCommunaute,
                        principalTable: "CommunauteCommunes",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "TypeDechet",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Libelle = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CodeTypePav = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeDechet", x => x.Code);
                    table.ForeignKey(
                        name: "FK_TypeDechet_TypePAV_CodeTypePav",
                        column: x => x.CodeTypePav,
                        principalTable: "TypePAV",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Socle",
                columns: table => new
                {
                    Code = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Localisation = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CodeCommune = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Socle", x => x.Code);
                    table.ForeignKey(
                        name: "FK_Socle_Commune_CodeCommune",
                        column: x => x.CodeCommune,
                        principalTable: "Commune",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LeveeDechetterie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    DateLevee = table.Column<DateOnly>(type: "date", nullable: false),
                    Quantite = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    CodeDechetterie = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CodeTypeDechet = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeveeDechetterie", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeveeDechetterie_Dechetterie_CodeDechetterie",
                        column: x => x.CodeDechetterie,
                        principalTable: "Dechetterie",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeveeDechetterie_TypeDechet_CodeTypeDechet",
                        column: x => x.CodeTypeDechet,
                        principalTable: "TypeDechet",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Emplacement",
                columns: table => new
                {
                    CodeSocle = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Frequence = table.Column<int>(type: "int", nullable: false),
                    DateProchaineLevee = table.Column<DateOnly>(type: "date", nullable: true),
                    CodeTypePav = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emplacement", x => new { x.CodeSocle, x.Numero });
                    table.ForeignKey(
                        name: "FK_Emplacement_Socle_CodeSocle",
                        column: x => x.CodeSocle,
                        principalTable: "Socle",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Emplacement_TypePAV_CodeTypePav",
                        column: x => x.CodeTypePav,
                        principalTable: "TypePAV",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LeveePAV",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    DateLevee = table.Column<DateOnly>(type: "date", nullable: false),
                    PoidsNet = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    CodeSocle = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NumeroEmplacement = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeveePAV", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeveePAV_Emplacement_CodeSocle_NumeroEmplacement",
                        columns: x => new { x.CodeSocle, x.NumeroEmplacement },
                        principalTable: "Emplacement",
                        principalColumns: new[] { "CodeSocle", "Numero" },
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Commune_CodeCommunaute",
                table: "Commune",
                column: "CodeCommunaute");

            migrationBuilder.CreateIndex(
                name: "IX_Emplacement_CodeTypePav",
                table: "Emplacement",
                column: "CodeTypePav");

            migrationBuilder.CreateIndex(
                name: "IX_LeveeDechetterie_CodeDechetterie",
                table: "LeveeDechetterie",
                column: "CodeDechetterie");

            migrationBuilder.CreateIndex(
                name: "IX_LeveeDechetterie_CodeTypeDechet",
                table: "LeveeDechetterie",
                column: "CodeTypeDechet");

            migrationBuilder.CreateIndex(
                name: "IX_LeveePAV_CodeSocle_NumeroEmplacement",
                table: "LeveePAV",
                columns: new[] { "CodeSocle", "NumeroEmplacement" });

            migrationBuilder.CreateIndex(
                name: "IX_Socle_CodeCommune",
                table: "Socle",
                column: "CodeCommune");

            migrationBuilder.CreateIndex(
                name: "IX_TypeDechet_CodeTypePav",
                table: "TypeDechet",
                column: "CodeTypePav");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeveeDechetterie");

            migrationBuilder.DropTable(
                name: "LeveePAV");

            migrationBuilder.DropTable(
                name: "Dechetterie");

            migrationBuilder.DropTable(
                name: "TypeDechet");

            migrationBuilder.DropTable(
                name: "Emplacement");

            migrationBuilder.DropTable(
                name: "Socle");

            migrationBuilder.DropTable(
                name: "TypePAV");

            migrationBuilder.DropTable(
                name: "Commune");

            migrationBuilder.DropTable(
                name: "CommunauteCommunes");
        }
    }
}
