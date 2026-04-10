using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class Changed_V3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BorrowbooksEnitityId",
                table: "AbpUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AbpUsers_BorrowbooksEnitityId",
                table: "AbpUsers",
                column: "BorrowbooksEnitityId");

            migrationBuilder.AddForeignKey(
                name: "FK_AbpUsers_BorrowbooksEnitities_BorrowbooksEnitityId",
                table: "AbpUsers",
                column: "BorrowbooksEnitityId",
                principalTable: "BorrowbooksEnitities",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AbpUsers_BorrowbooksEnitities_BorrowbooksEnitityId",
                table: "AbpUsers");

            migrationBuilder.DropIndex(
                name: "IX_AbpUsers_BorrowbooksEnitityId",
                table: "AbpUsers");

            migrationBuilder.DropColumn(
                name: "BorrowbooksEnitityId",
                table: "AbpUsers");
        }
    }
}
