using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_Salon.Migrations
{
    /// <inheritdoc />
    public partial class LinkServiciuToAngajat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nume",
                table: "Servicii",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(80)",
                oldMaxLength: 80);

            migrationBuilder.AddColumn<int>(
                name: "AngajatId",
                table: "Servicii",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Servicii_AngajatId",
                table: "Servicii",
                column: "AngajatId");

            migrationBuilder.AddForeignKey(
                name: "FK_Servicii_Angajati_AngajatId",
                table: "Servicii",
                column: "AngajatId",
                principalTable: "Angajati",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Servicii_Angajati_AngajatId",
                table: "Servicii");

            migrationBuilder.DropIndex(
                name: "IX_Servicii_AngajatId",
                table: "Servicii");

            migrationBuilder.DropColumn(
                name: "AngajatId",
                table: "Servicii");

            migrationBuilder.AlterColumn<string>(
                name: "Nume",
                table: "Servicii",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
