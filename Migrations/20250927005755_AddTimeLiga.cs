using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiFut.Migrations
{
    /// <inheritdoc />
    public partial class AddTimeLiga : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TimeLigas",
                columns: table => new
                {
                    TimeId = table.Column<int>(type: "int", nullable: false),
                    LigaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeLigas", x => new { x.TimeId, x.LigaId });
                    table.ForeignKey(
                        name: "FK_TimeLigas_Ligas_LigaId",
                        column: x => x.LigaId,
                        principalTable: "Ligas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimeLigas_Times_TimeId",
                        column: x => x.TimeId,
                        principalTable: "Times",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimeLigas_LigaId",
                table: "TimeLigas",
                column: "LigaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TimeLigas");
        }
    }
}
