using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuranceProductManager2.Migrations
{
    /// <inheritdoc />
    public partial class AddPremiumCalculationResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "PremiumCalculationResults",
                newName: "ResultId");

            migrationBuilder.AlterColumn<decimal>(
                name: "TermFactor",
                table: "PremiumCalculationResults",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "GenderFactor",
                table: "PremiumCalculationResults",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "CoverageAmount",
                table: "PremiumCalculationResults",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "BaseRate",
                table: "PremiumCalculationResults",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualPremium",
                table: "PremiumCalculationResults",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AgeFactor",
                table: "PremiumCalculationResults",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateIndex(
                name: "IX_PremiumCalculationResults_CustomerId",
                table: "PremiumCalculationResults",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_PremiumCalculationResults_Customers_CustomerId",
                table: "PremiumCalculationResults",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PremiumCalculationResults_Customers_CustomerId",
                table: "PremiumCalculationResults");

            migrationBuilder.DropIndex(
                name: "IX_PremiumCalculationResults_CustomerId",
                table: "PremiumCalculationResults");

            migrationBuilder.RenameColumn(
                name: "ResultId",
                table: "PremiumCalculationResults",
                newName: "Id");

            migrationBuilder.AlterColumn<decimal>(
                name: "TermFactor",
                table: "PremiumCalculationResults",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<decimal>(
                name: "GenderFactor",
                table: "PremiumCalculationResults",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<decimal>(
                name: "CoverageAmount",
                table: "PremiumCalculationResults",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<decimal>(
                name: "BaseRate",
                table: "PremiumCalculationResults",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<decimal>(
                name: "AnnualPremium",
                table: "PremiumCalculationResults",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<decimal>(
                name: "AgeFactor",
                table: "PremiumCalculationResults",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");
        }
    }
}
