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
