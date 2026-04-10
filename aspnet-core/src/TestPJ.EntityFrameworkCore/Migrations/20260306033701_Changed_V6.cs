using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class Changed_V6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowbooksEnitities_Books_BookId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowbooksEnitities_Persons_BorrowerId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropColumn(
                name: "BorrowStatus",
                table: "BorrowbooksEnitities");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "BorrowbooksEnitities",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<int>(
                name: "BorrowerId",
                table: "BorrowbooksEnitities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BookId",
                table: "BorrowbooksEnitities",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowbooksEnitities_Books_BookId",
                table: "BorrowbooksEnitities",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowbooksEnitities_Persons_BorrowerId",
                table: "BorrowbooksEnitities",
                column: "BorrowerId",
                principalTable: "Persons",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowbooksEnitities_Books_BookId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowbooksEnitities_Persons_BorrowerId",
                table: "BorrowbooksEnitities");

            migrationBuilder.AlterColumn<bool>(
                name: "Status",
                table: "BorrowbooksEnitities",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BorrowerId",
                table: "BorrowbooksEnitities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BookId",
                table: "BorrowbooksEnitities",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "BorrowStatus",
                table: "BorrowbooksEnitities",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowbooksEnitities_Books_BookId",
                table: "BorrowbooksEnitities",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowbooksEnitities_Persons_BorrowerId",
                table: "BorrowbooksEnitities",
                column: "BorrowerId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
