using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VacunaSalud.Migrations
{
    /// <inheritdoc />
    public partial class AgregarRespuestaSoporte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AtendidoPor",
                table: "MensajesSoporte",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Respuesta",
                table: "MensajesSoporte",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AtendidoPor",
                table: "MensajesSoporte");

            migrationBuilder.DropColumn(
                name: "Respuesta",
                table: "MensajesSoporte");
        }
    }
}
