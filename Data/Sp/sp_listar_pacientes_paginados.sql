CREATE OR ALTER PROCEDURE dbo.sp_listar_pacientes_paginados
(
	@page INT = 1, /* Índice de la página */
	@pageSize INT = 5, /* Cantidad de elementos por página */
	@buscar NVARCHAR(100) = '' /* Texto a buscar en nombre, apellido o DNI (vacío = todos) */
)
AS
BEGIN
	SET NOCOUNT ON; /* Desactiva el conteo de filas AFECTADAS */
	DECLARE @inicio INT = (@page - 1) * @pageSize; /* Variable inicio de página */

	SELECT Id, nombre, apellido, dni, fechaNacimiento, sexo, telefono, correo, direccion, estado
	FROM Pacientes
	WHERE nombre LIKE '%' + @buscar + '%'
	   OR apellido LIKE '%' + @buscar + '%'
	   OR dni LIKE '%' + @buscar + '%'
	ORDER BY apellido, nombre
	OFFSET @inicio ROWS /* Inicio de la paginación */
	FETCH NEXT @pageSize ROWS ONLY; /* Elementos paginados */

	SELECT COUNT(*) FROM Pacientes
	WHERE nombre LIKE '%' + @buscar + '%'
	   OR apellido LIKE '%' + @buscar + '%'
	   OR dni LIKE '%' + @buscar + '%';
END
