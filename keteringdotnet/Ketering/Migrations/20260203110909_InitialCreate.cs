using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ketering.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Paketi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Opis = table.Column<string>(type: "TEXT", nullable: false),
                    BrojMenija = table.Column<int>(type: "INTEGER", nullable: false),
                    DodatneUsluge = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paketi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Meniji",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Opis = table.Column<string>(type: "TEXT", nullable: false),
                    CijenaPoOsobi = table.Column<decimal>(type: "TEXT", nullable: false),
                    MinimalniBrojOsoba = table.Column<int>(type: "INTEGER", nullable: false),
                    Predjelo = table.Column<string>(type: "TEXT", nullable: false),
                    GlavnoJelo = table.Column<string>(type: "TEXT", nullable: false),
                    Desert = table.Column<string>(type: "TEXT", nullable: false),
                    Pice = table.Column<string>(type: "TEXT", nullable: false),
                    PaketId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meniji", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Meniji_Paketi_PaketId",
                        column: x => x.PaketId,
                        principalTable: "Paketi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Meniji_PaketId",
                table: "Meniji",
                column: "PaketId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Meniji");

            migrationBuilder.DropTable(
                name: "Paketi");
        }
    }
}
