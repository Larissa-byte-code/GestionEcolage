using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionEcolage.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPaiementsEtAffectations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Paiements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroRecu = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    InscriptionId = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    MontantTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DatePaiement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EstAnnule = table.Column<bool>(type: "bit", nullable: false),
                    MotifAnnulation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DateAnnulation = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paiements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paiements_Inscriptions_InscriptionId",
                        column: x => x.InscriptionId,
                        principalTable: "Inscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Paiements_Parents_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Parents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AffectationsPaiement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaiementId = table.Column<int>(type: "int", nullable: false),
                    EcheanceId = table.Column<int>(type: "int", nullable: false),
                    MontantAffecte = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AffectationsPaiement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AffectationsPaiement_Echeances_EcheanceId",
                        column: x => x.EcheanceId,
                        principalTable: "Echeances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AffectationsPaiement_Paiements_PaiementId",
                        column: x => x.PaiementId,
                        principalTable: "Paiements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AffectationsPaiement_EcheanceId",
                table: "AffectationsPaiement",
                column: "EcheanceId");

            migrationBuilder.CreateIndex(
                name: "IX_AffectationsPaiement_PaiementId",
                table: "AffectationsPaiement",
                column: "PaiementId");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_InscriptionId",
                table: "Paiements",
                column: "InscriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_NumeroRecu",
                table: "Paiements",
                column: "NumeroRecu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_ParentId",
                table: "Paiements",
                column: "ParentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AffectationsPaiement");

            migrationBuilder.DropTable(
                name: "Paiements");
        }
    }
}
