using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookora.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddImageUrlToResource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Resources",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Resources");
        }
    }
}
