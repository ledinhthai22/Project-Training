using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class update_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookEnitity_Author_AuthorId",
                table: "BookEnitity");

            migrationBuilder.DropForeignKey(
                name: "FK_BookEnitity_Categories_CategoryId",
                table: "BookEnitity");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowbooksEnitities_BookEnitity_BookId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookEnitity",
                table: "BookEnitity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Author",
                table: "Author");

            migrationBuilder.RenameTable(
                name: "BookEnitity",
                newName: "Books");

            migrationBuilder.RenameTable(
                name: "Author",
                newName: "Authors");

            migrationBuilder.RenameIndex(
                name: "IX_BookEnitity_CategoryId",
                table: "Books",
                newName: "IX_Books_CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_BookEnitity_AuthorId",
                table: "Books",
                newName: "IX_Books_AuthorId");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Authors",
                newName: "AuthorName");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Books",
                table: "Books",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Authors",
                table: "Authors",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Authors_AuthorId",
                table: "Books",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Categories_CategoryId",
                table: "Books",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowbooksEnitities_Books_BookId",
                table: "BorrowbooksEnitities",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Authors_AuthorId",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_Books_Categories_CategoryId",
                table: "Books");

            migrationBuilder.DropForeignKey(
                name: "FK_BorrowbooksEnitities_Books_BookId",
                table: "BorrowbooksEnitities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Books",
                table: "Books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Authors",
                table: "Authors");

            migrationBuilder.RenameTable(
                name: "Books",
                newName: "BookEnitity");

            migrationBuilder.RenameTable(
                name: "Authors",
                newName: "Author");

            migrationBuilder.RenameIndex(
                name: "IX_Books_CategoryId",
                table: "BookEnitity",
                newName: "IX_BookEnitity_CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Books_AuthorId",
                table: "BookEnitity",
                newName: "IX_BookEnitity_AuthorId");

            migrationBuilder.RenameColumn(
                name: "AuthorName",
                table: "Author",
                newName: "Name");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookEnitity",
                table: "BookEnitity",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Author",
                table: "Author",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookEnitity_Author_AuthorId",
                table: "BookEnitity",
                column: "AuthorId",
                principalTable: "Author",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BookEnitity_Categories_CategoryId",
                table: "BookEnitity",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowbooksEnitities_BookEnitity_BookId",
                table: "BorrowbooksEnitities",
                column: "BookId",
                principalTable: "BookEnitity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
