using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ali14.Migrations
{
    /// <inheritdoc />
    public partial class AddBookNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BookNumber",
                table: "Items",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookNumber",
                table: "Items");
        }
    }
}
