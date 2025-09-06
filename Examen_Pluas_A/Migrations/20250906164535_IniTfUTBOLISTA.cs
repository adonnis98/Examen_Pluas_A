using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen_Pluas_A.Migrations
{
    public partial class IniTfUTBOLISTA : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Futbolistas",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRES = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    APELLIDOS = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    POSICIÓN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GOLES_ANOTADOS = table.Column<int>(type: "int", maxLength: 100, nullable: false),
                    VALOR_MERCADO = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    NUMERO_CAMISA = table.Column<int>(type: "int", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Futbolistas", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Futbolistas");
        }
    }
}
