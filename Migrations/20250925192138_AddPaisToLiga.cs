using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiFut.Migrations
{
    /// <inheritdoc />
    public partial class AddPaisToLiga : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Pais",
                table: "Ligas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Pais",
                table: "Ligas");
        }
    }
}
