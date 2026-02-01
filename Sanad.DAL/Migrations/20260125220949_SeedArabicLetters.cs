using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Sanad.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SeedArabicLetters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Letters",
                columns: new[] { "Id", "ImageUrl", "LetterChar" },
                values: new object[,]
                {
                    { 1, "/images/letters/أ.png", "أ" },
                    { 2, "/images/letters/ب.png", "ب" },
                    { 3, "/images/letters/ت.png", "ت" },
                    { 4, "/images/letters/ث.png", "ث" },
                    { 5, "/images/letters/ج.png", "ج" },
                    { 6, "/images/letters/ح.png", "ح" },
                    { 7, "/images/letters/خ.png", "خ" },
                    { 8, "/images/letters/د.png", "د" },
                    { 9, "/images/letters/ذ.png", "ذ" },
                    { 10, "/images/letters/ر.png", "ر" },
                    { 11, "/images/letters/ز.png", "ز" },
                    { 12, "/images/letters/س.png", "س" },
                    { 13, "/images/letters/ش.png", "ش" },
                    { 14, "/images/letters/ص.png", "ص" },
                    { 15, "/images/letters/ض.png", "ض" },
                    { 16, "/images/letters/ط.png", "ط" },
                    { 17, "/images/letters/ظ.png", "ظ" },
                    { 18, "/images/letters/ع.png", "ع" },
                    { 19, "/images/letters/غ.png", "غ" },
                    { 20, "/images/letters/ف.png", "ف" },
                    { 21, "/images/letters/ق.png", "ق" },
                    { 22, "/images/letters/ك.png", "ك" },
                    { 23, "/images/letters/ل.png", "ل" },
                    { 24, "/images/letters/م.png", "م" },
                    { 25, "/images/letters/ن.png", "ن" },
                    { 26, "/images/letters/ه.png", "ه" },
                    { 27, "/images/letters/و.png", "و" },
                    { 28, "/images/letters/ي.png", "ي" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Letters",
                keyColumn: "Id",
                keyValue: 28);
        }
    }
}
