using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GemFlow.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureGemstoneRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Gemstones",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Gemstones_Code",
                table: "Gemstones",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GemstoneOperations_GemstoneId",
                table: "GemstoneOperations",
                column: "GemstoneId");

            migrationBuilder.AddForeignKey(
                name: "FK_GemstoneOperations_Gemstones_GemstoneId",
                table: "GemstoneOperations",
                column: "GemstoneId",
                principalTable: "Gemstones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GemstoneOperations_Gemstones_GemstoneId",
                table: "GemstoneOperations");

            migrationBuilder.DropIndex(
                name: "IX_Gemstones_Code",
                table: "Gemstones");

            migrationBuilder.DropIndex(
                name: "IX_GemstoneOperations_GemstoneId",
                table: "GemstoneOperations");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Gemstones",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
