using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_Salon.Migrations
{
    /// <inheritdoc />
    public partial class SyncModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisponibilitateAngajatId",
                table: "Programari",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Programari_DisponibilitateAngajatId",
                table: "Programari",
                column: "DisponibilitateAngajatId");

            migrationBuilder.AddForeignKey(
                name: "FK_Programari_DisponibilitatiAngajati_DisponibilitateAngajatId",
                table: "Programari",
                column: "DisponibilitateAngajatId",
                principalTable: "DisponibilitatiAngajati",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Programari_DisponibilitatiAngajati_DisponibilitateAngajatId",
                table: "Programari");

            migrationBuilder.DropIndex(
                name: "IX_Programari_DisponibilitateAngajatId",
                table: "Programari");

            migrationBuilder.DropColumn(
                name: "DisponibilitateAngajatId",
                table: "Programari");
        }
    }
}
