using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiFut.Migrations
{
    /// <inheritdoc />
    public partial class AddPaisToTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Times_Ligas_LigaId",
                table: "Times");

            migrationBuilder.AlterColumn<int>(
                name: "LigaId",
                table: "Times",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Pais",
                table: "Times",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Times_Ligas_LigaId",
                table: "Times",
                column: "LigaId",
                principalTable: "Ligas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Times_Ligas_LigaId",
                table: "Times");

            migrationBuilder.DropColumn(
                name: "Pais",
                table: "Times");

            migrationBuilder.AlterColumn<int>(
                name: "LigaId",
                table: "Times",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Times_Ligas_LigaId",
                table: "Times",
                column: "LigaId",
                principalTable: "Ligas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
