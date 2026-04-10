using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class Changed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BorrowbooksEnitities");
            migrationBuilder.DropPrimaryKey(
               name: "PK_PbPersonChangeRequests",
               table: "PbPersonChangeRequests"
            );
            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "PbPersonChangeRequests",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "PbPersonChangeRequests",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "PbPersonChangeRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "PbPersonChangeRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "PbPersonChangeRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "PbPersonChangeRequests",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Borrowbooks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookName = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BorrowName = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    Version = table.Column<bool>(type: "bit", nullable: false),
                    Quanlity = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    BorrowerId = table.Column<int>(type: "int", nullable: true),
                    BookId = table.Column<int>(type: "int", nullable: true),
                    RequestStatus = table.Column<bool>(type: "bit", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Borrowbooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Borrowbooks_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Borrowbooks_Persons_BorrowerId",
                        column: x => x.BorrowerId,
                        principalTable: "Persons",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Borrowbooks_BookId",
                table: "Borrowbooks",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowbooks_BorrowerId",
                table: "Borrowbooks",
                column: "BorrowerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Borrowbooks");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "PbPersonChangeRequests");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "PbPersonChangeRequests");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "PbPersonChangeRequests");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "PbPersonChangeRequests");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "PbPersonChangeRequests");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "PbPersonChangeRequests",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.CreateTable(
                name: "BorrowbooksEnitities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookId = table.Column<int>(type: "int", nullable: true),
                    BorrowerId = table.Column<int>(type: "int", nullable: true),
                    Author = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    BookName = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BorrowName = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    Quanlity = table.Column<int>(type: "int", nullable: false),
                    RequestStatus = table.Column<bool>(type: "bit", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    Version = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowbooksEnitities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BorrowbooksEnitities_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BorrowbooksEnitities_Persons_BorrowerId",
                        column: x => x.BorrowerId,
                        principalTable: "Persons",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BorrowbooksEnitities_BookId",
                table: "BorrowbooksEnitities",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowbooksEnitities_BorrowerId",
                table: "BorrowbooksEnitities",
                column: "BorrowerId");
        }
    }
}
