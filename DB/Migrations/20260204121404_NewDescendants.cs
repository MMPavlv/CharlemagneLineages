using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExampleWork.Migrations
{
    /// <inheritdoc />
    public partial class NewDescendants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "People",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "People",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Charlemagne was King of the Franks from 768, King of the Lombards from 774, and Emperor of what is now known as the Carolingian Empire from 800.");

            migrationBuilder.InsertData(
                table: "People",
                columns: new[] { "Id", "Description", "FatherId", "MotherId", "Name", "Sex" },
                values: new object[,]
                {
                    { 2, "Hildegard was a Frankish queen and the wife of Charlemagne from c. 771 until her death. Hildegard was a noblewoman of Frankish and Alemannian heritage.", null, null, "Hildegard ", "Female" },
                    { 3, "Fastrada was the third wife of Charles the Great.", null, null, "Fastrada ", "Female" },
                    { 7, "She was Queen of the Franks and Holy Roman Empress as the wife of Emperor Louis I.", null, null, "Ermengarde of Hesbaye", "Female" },
                    { 8, "Judith of Bavaria was the Carolingian empress as the second wife of Louis the Pious.", null, null, "Judith of Bavaria", "Female" },
                    { 22, "Hemma of Altdorf was the Queen of East Francia with Louis the German.", null, null, "Emma of Altdorf", "Female" },
                    { 4, "Charles the Younger was the second son of Charlemagne and the first by his second wife, Hildegard of Swabia.", 1, 2, "Charles the Younger", "Male" },
                    { 5, "King of the Franks and co-emperor with his father, Charlemagne, from 813. He was also King of Aquitaine from 781.", 1, 2, "Louis the Pious", "Male" },
                    { 6, "Theodrada was a daughter of Charlemagne from his marriage to Fastrada. She became Abbess of the monastery of Argenteuil.", 1, 3, "Theodrada", "Female" },
                    { 15, "Pippin (also called Carloman) was king of Italy (781–810) and the second son of Charlemagne and Hildegard.", 1, 2, "Pippin of Italy", "Male" },
                    { 16, "Bertha was a daughter of Charlemagne by his second wife, Hildegard.", 1, 2, "Bertha (daughter of Charlemagne)", "Female" },
                    { 9, "Lothair I was the eldest son of the Carolingian emperor Louis I and his wife Ermengarde of Hesbaye, daughter of Ingerman the duke of Hesbaye", 5, 7, "Lothair I", "Male" },
                    { 10, "Pepin I or Pepin I of Aquitaine was King of Aquitaine and Duke of Maine.", 5, 7, "Pepin I of Aquitaine", "Male" },
                    { 11, "Louis the German, also known as Louis II of Germany, was the first king of East Francia.", 5, 7, "Louis the German", "Male" },
                    { 12, "Gisela was the only daughter of Louis the Pious and his second wife, Judith of Bavaria.", 5, 8, "Gisela", "Female" },
                    { 13, "Charles the Bald was a king of West Francia, king of Italy and emperor of the Carolingian Empire.", 5, 8, "Charles the Bald", "Male" },
                    { 17, "Bernard succeeded his father Pippin as king of Italy.", 15, null, "Bernard of Italy", "Male" },
                    { 18, "Nithard was a Frankish historian and a son of Charlemagne’s daughter Bertha.", null, 16, "Nithard", "Male" },
                    { 14, "Son of Lothair I and Ermengarde of Tours.", 9, 22, "Carloman", "Male" },
                    { 19, "Carloman was the eldest son of Louis the German and later king of Bavaria.", 11, 22, "Carloman of Bavaria", "Male" },
                    { 20, "Louis the Younger (Louis III) was a son of Louis the German and king in East Francia.", 11, 22, "Louis the Younger", "Male" },
                    { 21, "Charles the Fat (Charles III) was the youngest son of Louis the German and later emperor.", 11, 22, "Charles the Fat", "Male" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "Description",
                table: "People");
        }
    }
}
