using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Sanad.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddWordsSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Words",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WordText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Words", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Words",
                columns: new[] { "Id", "ImageUrl", "WordText" },
                values: new object[,]
                {
                    { 1, "/images/Words/beautiful.jpg", "جميل" },
                    { 2, "/images/Words/love.jpg", "حب" },
                    { 3, "/images/Words/peace.jpg", "سلام" },
                    { 4, "/images/Words/cry.jpg", "يبكي" },
                    { 5, "/images/Words/home.jpg", "بيت" },
                    { 6, "/images/Words/i_love_you.jpg", "أحبك" },
                    { 7, "/images/Words/left.jpg", "شمال" },
                    { 8, "/images/Words/hear.jpg", "يسمع" },
                    { 9, "/images/Words/silent.jpg", "يسكت" },
                    { 10, "/images/Words/yes.jpg", "نعم" },
                    { 11, "/images/Words/no.jpg", "لا" },
                    { 12, "/images/Words/sleep.jpg", "ينام" },
                    { 13, "/images/Words/thanks.jpg", "شكرا" },
                    { 14, "/images/Words/tall.jpg", "طويل" },
                    { 15, "/images/Words/brave.jpg", "شجاع" },
                    { 16, "/images/Words/friend.jpg", "صديق" },
                    { 17, "/images/Words/short.jpg", "قصير" },
                    { 18, "/images/Words/right.jpg", "يمين" },
                    { 19, "/images/Words/me.jpg", "أنا" },
                    { 20, "/images/Words/you.jpg", "أنت/أنتي" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Words");
        }
    }
}
