using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Martyn.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BarylkaId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CzujRygielId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CzujZakluczId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EKasetaId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EZaczepId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KierunekItemId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ListwaItemId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PrzedluzkaId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RodzajItemId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SztywnyDokrecanyId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SztywnyLancuchId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TypItemId",
                table: "WindowConfigs",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WindowConfigs_KierunekItemId",
                table: "WindowConfigs",
                column: "KierunekItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WindowConfigs_ListwaItemId",
                table: "WindowConfigs",
                column: "ListwaItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WindowConfigs_RodzajItemId",
                table: "WindowConfigs",
                column: "RodzajItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WindowConfigs_TypItemId",
                table: "WindowConfigs",
                column: "TypItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_WindowConfigs_Kierunk_KierunekItemId",
                table: "WindowConfigs",
                column: "KierunekItemId",
                principalTable: "Kierunk",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WindowConfigs_Listwa_ListwaItemId",
                table: "WindowConfigs",
                column: "ListwaItemId",
                principalTable: "Listwa",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WindowConfigs_Rodzaj_RodzajItemId",
                table: "WindowConfigs",
                column: "RodzajItemId",
                principalTable: "Rodzaj",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WindowConfigs_Typ_TypItemId",
                table: "WindowConfigs",
                column: "TypItemId",
                principalTable: "Typ",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WindowConfigs_Kierunk_KierunekItemId",
                table: "WindowConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_WindowConfigs_Listwa_ListwaItemId",
                table: "WindowConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_WindowConfigs_Rodzaj_RodzajItemId",
                table: "WindowConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_WindowConfigs_Typ_TypItemId",
                table: "WindowConfigs");

            migrationBuilder.DropIndex(
                name: "IX_WindowConfigs_KierunekItemId",
                table: "WindowConfigs");

            migrationBuilder.DropIndex(
                name: "IX_WindowConfigs_ListwaItemId",
                table: "WindowConfigs");

            migrationBuilder.DropIndex(
                name: "IX_WindowConfigs_RodzajItemId",
                table: "WindowConfigs");

            migrationBuilder.DropIndex(
                name: "IX_WindowConfigs_TypItemId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "BarylkaId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "CzujRygielId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "CzujZakluczId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "EKasetaId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "EZaczepId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "KierunekItemId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "ListwaItemId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "PrzedluzkaId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "RodzajItemId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "SztywnyDokrecanyId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "SztywnyLancuchId",
                table: "WindowConfigs");

            migrationBuilder.DropColumn(
                name: "TypItemId",
                table: "WindowConfigs");
        }
    }
}
