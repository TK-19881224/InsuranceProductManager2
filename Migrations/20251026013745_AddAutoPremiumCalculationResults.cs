using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuranceProductManager2.Migrations
{
    /// <inheritdoc />
    public partial class AddAutoPremiumCalculationResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AutoInsurancePolicies",
                columns: table => new
                {
                    PolicyId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AutoModel = table.Column<string>(type: "TEXT", nullable: false),
                    DriverAgeCategory = table.Column<string>(type: "TEXT", nullable: false),
                    AccidentHistoryCount = table.Column<int>(type: "INTEGER", nullable: false),
                    CarYear = table.Column<int>(type: "INTEGER", nullable: false),
                    AutoAge = table.Column<int>(type: "INTEGER", nullable: false),
                    InsuredAmount = table.Column<double>(type: "REAL", nullable: false),
                    InsuredValue = table.Column<double>(type: "REAL", nullable: false),
                    UsageType = table.Column<string>(type: "TEXT", nullable: false),
                    HasAccidentHistory = table.Column<bool>(type: "INTEGER", nullable: false),
                    GradeLevel = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutoInsurancePolicies", x => x.PolicyId);
                });

            migrationBuilder.CreateTable(
                name: "AutoPremiumCalculationResults",
                columns: table => new
                {
                    ResultId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    AnnualPremium = table.Column<decimal>(type: "TEXT", nullable: false),
                    BaseRate = table.Column<decimal>(type: "TEXT", nullable: false),
                    VehicleFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    AgeFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    DriverAgeFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    AutoAgeFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    UsageFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    AccidentFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    TermFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    GradeFactor = table.Column<decimal>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CalculatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    InsuredAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    InsuredValue = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutoPremiumCalculationResults", x => x.ResultId);
                    table.ForeignKey(
                        name: "FK_AutoPremiumCalculationResults_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AutoPremiumCalculationResults_CustomerId",
                table: "AutoPremiumCalculationResults",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AutoInsurancePolicies");

            migrationBuilder.DropTable(
                name: "AutoPremiumCalculationResults");
        }
    }
}
