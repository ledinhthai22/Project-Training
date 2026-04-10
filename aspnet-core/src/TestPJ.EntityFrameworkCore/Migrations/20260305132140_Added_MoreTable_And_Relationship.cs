using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class Added_MoreTable_And_Relationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<int>(
                name: "BookId",
                table: "BorrowbooksEnitities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BorrowerId",
                table: "BorrowbooksEnitities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Author",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    age = table.Column<int>(type: "int", nullable: false),
                    Sex = table.Column<bool>(type: "bit", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Author", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BookEnitity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quanlity = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<bool>(type: "bit", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_BookEnitity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookEnitity_Author_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Author",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookEnitity_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BorrowbooksEnitities_BookId",
                table: "BorrowbooksEnitities",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowbooksEnitities_BorrowerId",
                table: "BorrowbooksEnitities",
                column: "BorrowerId");

            migrationBuilder.CreateIndex(
                name: "IX_BookEnitity_AuthorId",
                table: "BookEnitity",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_BookEnitity_CategoryId",
                table: "BookEnitity",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowbooksEnitities_BookEnitity_BookId",
                table: "BorrowbooksEnitities",
                column: "BookId",
                principalTable: "BookEnitity",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowbooksEnitities_BookEnitity_BookId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowbooksEnitities_Persons_BorrowerId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropTable(
                name: "BookEnitity");

            migrationBuilder.DropTable(
                name: "Author");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_BorrowbooksEnitities_BookId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropIndex(
                name: "IX_BorrowbooksEnitities_BorrowerId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropColumn(
                name: "BookId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropColumn(
                name: "BorrowerId",
                table: "BorrowbooksEnitities");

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
    }
}
