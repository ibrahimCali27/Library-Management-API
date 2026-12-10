using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagement.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class FixMembershipRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Membership",
                columns: new[] { "Id", "BorrowLimit", "IsUnlimited", "Price", "Type" },
                values: new object[,]
                {
                    { 1, 3, false, 0m, 1 },
                    { 2, 10, false, 99m, 2 },
                    { 3, 0, true, 199m, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Membership",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Membership",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Membership",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
