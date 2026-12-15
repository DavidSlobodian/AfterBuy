using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfterBuy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ProcessingStartedAtAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ProcessingStartedAt",
                table: "Receipts",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProcessingStartedAt",
                table: "Receipts");
        }
    }
}
