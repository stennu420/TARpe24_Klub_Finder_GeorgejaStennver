using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Klub_Finder.Migrations
{
    /// <inheritdoc />
    public partial class AddImagePathJook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Jook",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Jook");
        }
    }
}
