using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class Rename_Staus_To_Status : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "category",
                table: "BorrowbooksEnitities",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "Staus",
                table: "BorrowbooksEnitities",
                newName: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Category",
                table: "BorrowbooksEnitities",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "BorrowbooksEnitities",
                newName: "Staus");
        }
    }
}
