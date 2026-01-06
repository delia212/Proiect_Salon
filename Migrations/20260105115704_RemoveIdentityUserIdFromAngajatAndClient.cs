using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proiect_Salon.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIdentityUserIdFromAngajatAndClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "Clienti");

            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "Angajati");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "Clienti",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "Angajati",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
