using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class Added_Collumns_RequestStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RequestStatus",
                table: "BorrowbooksEnitities",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestStatus",
                table: "BorrowbooksEnitities");
        }
    }
}
