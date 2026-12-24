using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntegracaoDadosSaude.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddImportHistoryExecutionAndDuration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "DurationMs",
                table: "ImportHistory",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExecutionId",
                table: "ImportHistory",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ImportHistory_ExecutionId",
                table: "ImportHistory",
                column: "ExecutionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ImportHistory_ExecutionId",
                table: "ImportHistory");

            migrationBuilder.DropColumn(
                name: "DurationMs",
                table: "ImportHistory");

            migrationBuilder.DropColumn(
                name: "ExecutionId",
                table: "ImportHistory");
        }
    }
}
