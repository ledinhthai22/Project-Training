using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class Added_Collumn_Balance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "Persons",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Balance",
                table: "Persons");
        }
    }
}
