using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sanad.DAL.Migrations
{
    /// <inheritdoc />
    public partial class upda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RevokedAt",
                table: "BlacklistedTokens",
                newName: "Expiration");

            migrationBuilder.RenameColumn(
                name: "Jti",
                table: "BlacklistedTokens",
                newName: "Token");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Token",
                table: "BlacklistedTokens",
                newName: "Jti");

            migrationBuilder.RenameColumn(
                name: "Expiration",
                table: "BlacklistedTokens",
                newName: "RevokedAt");
        }
    }
}
