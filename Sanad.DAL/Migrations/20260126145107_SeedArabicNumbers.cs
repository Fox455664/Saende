using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Sanad.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SeedArabicNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Numbers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Value = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Numbers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Numbers",
                columns: new[] { "Id", "ImageUrl", "Value" },
                values: new object[,]
                {
                    { 1, "/images/numbers/0.png", 0 },
                    { 2, "/images/numbers/1.png", 1 },
                    { 3, "/images/numbers/2.png", 2 },
                    { 4, "/images/numbers/3.png", 3 },
                    { 5, "/images/numbers/4.png", 4 },
                    { 6, "/images/numbers/5.png", 5 },
                    { 7, "/images/numbers/6.png", 6 },
                    { 8, "/images/numbers/7.png", 7 },
                    { 9, "/images/numbers/8.png", 8 },
                    { 10, "/images/numbers/9.png", 9 },
                    { 11, "/images/numbers/10.png", 10 },
                    { 12, "/images/numbers/11.png", 11 },
                    { 13, "/images/numbers/12.png", 12 },
                    { 14, "/images/numbers/13.png", 13 },
                    { 15, "/images/numbers/14.png", 14 },
                    { 16, "/images/numbers/15.png", 15 },
                    { 17, "/images/numbers/16.png", 16 },
                    { 18, "/images/numbers/17.png", 17 },
                    { 19, "/images/numbers/18.png", 18 },
                    { 20, "/images/numbers/19.png", 19 },
                    { 21, "/images/numbers/20.png", 20 },
                    { 22, "/images/numbers/21.png", 21 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Numbers");
        }
    }
}
