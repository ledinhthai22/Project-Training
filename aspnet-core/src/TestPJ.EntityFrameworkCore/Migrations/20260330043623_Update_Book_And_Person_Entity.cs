using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPJ.Migrations
{
    /// <inheritdoc />
    public partial class Update_Book_And_Person_Entity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Borrowbooks_Persons_BorrowerId",
                table: "Borrowbooks");

            migrationBuilder.DropForeignKey(
                name: "FK_PbPhones_Persons_PersonId",
                table: "PbPhones");

            migrationBuilder.DropTable(
                name: "PbPersonChangeRequests");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Persons",
                table: "Persons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BorrowApprovalRequests",
                table: "BorrowApprovalRequests");

            migrationBuilder.RenameTable(
                name: "Persons",
                newName: "Person");

            migrationBuilder.RenameTable(
                name: "BorrowApprovalRequests",
                newName: "BorrowBooksApprovalRequest");

            migrationBuilder.RenameColumn(
                name: "age",
                table: "Authors",
                newName: "Age");

            migrationBuilder.AddColumn<int>(
                name: "AuthorId",
                table: "Borrowbooks",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Person",
                table: "Person",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BorrowBooksApprovalRequest",
                table: "BorrowBooksApprovalRequest",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Borrowbooks_AuthorId",
                table: "Borrowbooks",
                column: "AuthorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Borrowbooks_Authors_AuthorId",
                table: "Borrowbooks",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Borrowbooks_Person_BorrowerId",
                table: "Borrowbooks",
                column: "BorrowerId",
                principalTable: "Person",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PbPhones_Person_PersonId",
                table: "PbPhones",
                column: "PersonId",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Borrowbooks_Authors_AuthorId",
                table: "Borrowbooks");

            migrationBuilder.DropForeignKey(
                name: "FK_Borrowbooks_Person_BorrowerId",
                table: "Borrowbooks");

            migrationBuilder.DropForeignKey(
                name: "FK_PbPhones_Person_PersonId",
                table: "PbPhones");

            migrationBuilder.DropIndex(
                name: "IX_Borrowbooks_AuthorId",
                table: "Borrowbooks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Person",
                table: "Person");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BorrowBooksApprovalRequest",
                table: "BorrowBooksApprovalRequest");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "Borrowbooks");

            migrationBuilder.RenameTable(
                name: "Person",
                newName: "Persons");

            migrationBuilder.RenameTable(
                name: "BorrowBooksApprovalRequest",
                newName: "BorrowApprovalRequests");

            migrationBuilder.RenameColumn(
                name: "Age",
                table: "Authors",
                newName: "age");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Persons",
                table: "Persons",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BorrowApprovalRequests",
                table: "BorrowApprovalRequests",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "PbPersonChangeRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    ProposedJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PbPersonChangeRequests", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Borrowbooks_Persons_BorrowerId",
                table: "Borrowbooks",
                column: "BorrowerId",
                principalTable: "Persons",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PbPhones_Persons_PersonId",
                table: "PbPhones",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
