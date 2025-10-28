using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuranceProductManager2.Migrations
{
    /// <inheritdoc />
    public partial class AddFirePremiumCalculationResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FireInsurancePolicies",
                columns: table => new
                {
                    PolicyId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BuildingType = table.Column<string>(type: "TEXT", nullable: true),
                    RiskZone = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FireInsurancePolicies", x => x.PolicyId);
                });

            migrationBuilder.CreateTable(
                name: "FirePremiumCalculationResults",
                columns: table => new
                {
                    ResultId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    PolicyId = table.Column<int>(type: "INTEGER", nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    AnnualPremium = table.Column<decimal>(type: "TEXT", nullable: false),
                    PropertyFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    AreaFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    BaseRate = table.Column<decimal>(type: "TEXT", nullable: false),
                    BuildingFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    RiskZoneFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    TermFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CalculatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FirePremiumCalculationResults", x => x.ResultId);
                    table.ForeignKey(
                        name: "FK_FirePremiumCalculationResults_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FirePremiumCalculationResults_CustomerId",
                table: "FirePremiumCalculationResults",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FireInsurancePolicies");

            migrationBuilder.DropTable(
                name: "FirePremiumCalculationResults");
        }
    }
}
