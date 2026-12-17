using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VacunaSalud.Data;

#nullable disable

namespace VacunaSalud.Migrations
{
    /// <summary>
    /// Crea los procedimientos almacenados del módulo Vacunas.
    /// El contenido es el mismo de los archivos de la carpeta Data/Sp.
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20261215120000_ProcedimientosVacuna")]
    public class ProcedimientosVacuna : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_agregar_vacuna
(
	@Nombre NVARCHAR(80),
	@Descripcion NVARCHAR(250) = NULL,
	@Activo BIT = 1
)
AS
BEGIN
	SET NOCOUNT ON;

	/* No permite dos vacunas con el mismo nombre */
	IF EXISTS (SELECT 1 FROM Vacunas WHERE Nombre = @Nombre)
		THROW 50001, 'Ya existe una vacuna con ese nombre.', 1;

	INSERT INTO Vacunas(
		Nombre,
		Descripcion,
		Activo
	)
	VALUES
	(
		@Nombre,
		@Descripcion,
		@Activo
	);
END
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_listar_vacunas_paginadas
(
	@page INT = 1, /* Índice de la página */
	@pageSize INT = 5, /* Cantidad de elementos por página */
	@nombre NVARCHAR(80) = '' /* Texto a buscar en el nombre (vacío = todas) */
)
AS
BEGIN
	SET NOCOUNT ON; /* Desactiva el conteo de filas AFECTADAS */
	DECLARE @inicio INT = (@page - 1) * @pageSize; /* Variable inicio de página */

	SELECT Id, Nombre, Descripcion, Activo
	FROM Vacunas
	WHERE Nombre LIKE '%' + @nombre + '%'
	ORDER BY Nombre
	OFFSET @inicio ROWS /* Inicio de la paginación */
	FETCH NEXT @pageSize ROWS ONLY; /* Elementos paginados */

	SELECT COUNT(*) FROM Vacunas WHERE Nombre LIKE '%' + @nombre + '%';
END
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_agregar_vacuna");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_listar_vacunas_paginadas");
        }
    }
}
