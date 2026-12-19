using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyFinancesInfo.Migrations
{
    /// <inheritdoc />
    public partial class RenameTablesInDataBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_dbo.Transactions_dbo.Categories_CategoryId",
                table: "dbo.Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_dbo.Transactions",
                table: "dbo.Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_dbo.Categories",
                table: "dbo.Categories");

            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.RenameTable(
                name: "dbo.Transactions",
                newName: "Transactions",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "dbo.Categories",
                newName: "Categories",
                newSchema: "dbo");

            migrationBuilder.RenameIndex(
                name: "IX_dbo.Transactions_CategoryId",
                schema: "dbo",
                table: "Transactions",
                newName: "IX_Transactions_CategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transactions",
                schema: "dbo",
                table: "Transactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                schema: "dbo",
                table: "Categories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Categories_CategoryId",
                schema: "dbo",
                table: "Transactions",
                column: "CategoryId",
                principalSchema: "dbo",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Categories_CategoryId",
                schema: "dbo",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transactions",
                schema: "dbo",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                schema: "dbo",
                table: "Categories");

            migrationBuilder.RenameTable(
                name: "Transactions",
                schema: "dbo",
                newName: "dbo.Transactions");

            migrationBuilder.RenameTable(
                name: "Categories",
                schema: "dbo",
                newName: "dbo.Categories");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_CategoryId",
                table: "dbo.Transactions",
                newName: "IX_dbo.Transactions_CategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_dbo.Transactions",
                table: "dbo.Transactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_dbo.Categories",
                table: "dbo.Categories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_dbo.Transactions_dbo.Categories_CategoryId",
                table: "dbo.Transactions",
                column: "CategoryId",
                principalTable: "dbo.Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
