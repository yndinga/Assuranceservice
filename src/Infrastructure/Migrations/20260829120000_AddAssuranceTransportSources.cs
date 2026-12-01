using AssuranceService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssuranceService.Infrastructure.Migrations;

[DbContext(typeof(AssuranceDbContext))]
[Migration("20260829120000_AddAssuranceTransportSources")]
public partial class AddAssuranceTransportSources : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AssuranceTransportSources",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AssuranceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DeclarationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SourceCommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Incoterm = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                Devise = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                PaysDebarquement = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                PaysDestination = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                DestinationFinale = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                BureauDouane = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                UniteDeChargement = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                FretDevise = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                FretFCFA = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                AssuranceDevise = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                AssuranceFCFA = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                AutresChargesDevise = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                AutresChargesFCFA = table.Column<decimal>(type: "decimal(18,5)", precision: 18, scale: 5, nullable: true),
                CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreerLe = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifierLe = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AssuranceTransportSources", x => x.Id);
                table.ForeignKey(
                    name: "FK_AssuranceTransportSources_Assurances_AssuranceId",
                    column: x => x.AssuranceId,
                    principalTable: "Assurances",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AssuranceTransportSources_DeclarationId",
            table: "AssuranceTransportSources",
            column: "DeclarationId");

        migrationBuilder.CreateIndex(
            name: "IX_AssuranceTransportSources_SourceCommandeId",
            table: "AssuranceTransportSources",
            column: "SourceCommandeId");

        migrationBuilder.CreateIndex(
            name: "IX_AssuranceTransportSources_AssuranceId_SourceCommandeId",
            table: "AssuranceTransportSources",
            columns: new[] { "AssuranceId", "SourceCommandeId" },
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "AssuranceTransportSources");
    }
}
