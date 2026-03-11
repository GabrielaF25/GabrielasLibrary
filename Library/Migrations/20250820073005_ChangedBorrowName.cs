using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GabrielasLibrary.Migrations
{
    /// <inheritdoc />
    public partial class ChangedBorrowName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "borrowed",
                table: "Books",
                newName: "Borrowed");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Borrowed",
                table: "Books",
                newName: "borrowed");
        }
    }
}
