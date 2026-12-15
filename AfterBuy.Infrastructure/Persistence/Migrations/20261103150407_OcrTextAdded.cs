using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfterBuy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OcrTextAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RawOcrText",
                table: "ReceiptFiles",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens");

            migrationBuilder.DropColumn(
                name: "RawOcrText",
                table: "ReceiptFiles");

        }
    }
}
