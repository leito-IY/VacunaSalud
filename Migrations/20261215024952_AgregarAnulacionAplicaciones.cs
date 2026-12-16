using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VacunaSalud.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAnulacionAplicaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Anulada",
                table: "AplicacionesVacunas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaHoraAnulacion",
                table: "AplicacionesVacunas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoAnulacion",
                table: "AplicacionesVacunas",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Anulada",
                table: "AplicacionesVacunas");

            migrationBuilder.DropColumn(
                name: "FechaHoraAnulacion",
                table: "AplicacionesVacunas");

            migrationBuilder.DropColumn(
                name: "MotivoAnulacion",
                table: "AplicacionesVacunas");
        }
    }
}
