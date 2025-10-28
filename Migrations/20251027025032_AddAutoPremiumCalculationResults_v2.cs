using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InsuranceProductManager2.Migrations
{
    /// <inheritdoc />
    public partial class AddAutoPremiumCalculationResults_v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CarYear",
                table: "AutoInsurancePolicies");

            migrationBuilder.DropColumn(
                name: "HasAccidentHistory",
                table: "AutoInsurancePolicies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CarYear",
                table: "AutoInsurancePolicies",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "HasAccidentHistory",
                table: "AutoInsurancePolicies",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
