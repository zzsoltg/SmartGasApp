using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartGasApp.Blazor.Migrations
{
    /// <inheritdoc />
    public partial class UserNameInitalization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "Readings");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "Readings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
