using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuranceProductManager2.Migrations
{
    /// <inheritdoc />
    public partial class AddPremiumCalculationResultTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PremiumCalculationResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BaseRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AgeFactor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GenderFactor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TermFactor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AnnualPremium = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PremiumCalculationResults", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PremiumCalculationResults");
        }
    }
}
