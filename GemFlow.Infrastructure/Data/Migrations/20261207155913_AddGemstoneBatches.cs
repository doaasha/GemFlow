using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GemFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGemstoneBatches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GemstoneBatchId",
                table: "Gemstones",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GemstoneBatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BatchCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GemstoneBatches", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Gemstones_GemstoneBatchId",
                table: "Gemstones",
                column: "GemstoneBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_GemstoneBatches_BatchCode",
                table: "GemstoneBatches",
                column: "BatchCode",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Gemstones_GemstoneBatches_GemstoneBatchId",
                table: "Gemstones",
                column: "GemstoneBatchId",
                principalTable: "GemstoneBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gemstones_GemstoneBatches_GemstoneBatchId",
                table: "Gemstones");

            migrationBuilder.DropTable(
                name: "GemstoneBatches");

            migrationBuilder.DropIndex(
                name: "IX_Gemstones_GemstoneBatchId",
                table: "Gemstones");

            migrationBuilder.DropColumn(
                name: "GemstoneBatchId",
                table: "Gemstones");
        }
    }
}
