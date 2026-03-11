using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppOrase.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tari",
                columns: table => new
                {
                    CodTara = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Denumire = table.Column<string>(type: "TEXT", nullable: false),
                    Continent = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tari", x => x.CodTara);
                });

            migrationBuilder.CreateTable(
                name: "Orase",
                columns: table => new
                {
                    CodOras = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Denumire = table.Column<string>(type: "TEXT", nullable: false),
                    NumarulLocuitori = table.Column<int>(type: "INTEGER", nullable: false),
                    CodTara = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orase", x => x.CodOras);
                    table.ForeignKey(
                        name: "FK_Orase_Tari_CodTara",
                        column: x => x.CodTara,
                        principalTable: "Tari",
                        principalColumn: "CodTara",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orase_CodTara",
                table: "Orase",
                column: "CodTara");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orase");

            migrationBuilder.DropTable(
                name: "Tari");
        }
    }
}
