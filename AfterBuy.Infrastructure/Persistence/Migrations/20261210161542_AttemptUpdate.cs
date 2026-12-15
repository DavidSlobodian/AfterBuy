using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfterBuy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AttemptUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ProcessingAttemptId",
                table: "Receipts",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProcessingAttemptId",
                table: "Receipts");
        }
    }
}
