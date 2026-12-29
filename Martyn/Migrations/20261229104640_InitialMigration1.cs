using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Martyn.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Families",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Families", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Systems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Systems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Zamki",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zamki", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WindowConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SystemItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    FamilyItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    ZamekItemId = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WindowConfigs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WindowConfigs_Families_FamilyItemId",
                        column: x => x.FamilyItemId,
                        principalTable: "Families",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WindowConfigs_Systems_SystemItemId",
                        column: x => x.SystemItemId,
                        principalTable: "Systems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WindowConfigs_Zamki_ZamekItemId",
                        column: x => x.ZamekItemId,
                        principalTable: "Zamki",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Colors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    WindowConfigId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Colors_WindowConfigs_WindowConfigId",
                        column: x => x.WindowConfigId,
                        principalTable: "WindowConfigs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Colors_WindowConfigId",
                table: "Colors",
                column: "WindowConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_WindowConfigs_FamilyItemId",
                table: "WindowConfigs",
                column: "FamilyItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WindowConfigs_SystemItemId",
                table: "WindowConfigs",
                column: "SystemItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WindowConfigs_ZamekItemId",
                table: "WindowConfigs",
                column: "ZamekItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Colors");

            migrationBuilder.DropTable(
                name: "WindowConfigs");

            migrationBuilder.DropTable(
                name: "Families");

            migrationBuilder.DropTable(
                name: "Systems");

            migrationBuilder.DropTable(
                name: "Zamki");
        }
    }
}
