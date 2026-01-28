using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BudgetManagement.Migrations
{
    /// <inheritdoc />
    public partial class IniitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BudgetCategories",
                columns: new[] { "Id", "AllocatedBudget", "Name" },
                values: new object[,]
                {
                    { 1, 10000m, "IT" },
                    { 2, 15000m, "Marketing" },
                    { 3, 8000m, "HR" },
                    { 4, 20000m, "Development" },
                    { 5, 12000m, "Finance" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BudgetCategories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "BudgetCategories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "BudgetCategories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "BudgetCategories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "BudgetCategories",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
