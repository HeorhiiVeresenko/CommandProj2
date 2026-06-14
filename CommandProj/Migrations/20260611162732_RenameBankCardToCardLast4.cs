using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommandProj.Migrations
{
    /// <inheritdoc />
    public partial class RenameBankCardToCardLast4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BankCard",
                table: "Users",
                newName: "CardLast4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CardLast4",
                table: "Users",
                newName: "BankCard");
        }
    }
}
