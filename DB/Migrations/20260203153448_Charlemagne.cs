using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExampleWork.Migrations
{
    /// <inheritdoc />
    public partial class Charlemagne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "People",
                columns: new[] { "Id", "FatherId", "MotherId", "Name", "Sex" },
                values: new object[] { 1, null, null, "Charlemagne", 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
