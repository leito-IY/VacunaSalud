namespace VacunaSalud.Data.Sp
{
    // Mismo contenido que los archivos .sql de esta carpeta.
    // La migration los usa para crear los procedimientos en la base de datos.
    public static class PacienteSp
    {
        public const string Agregar = @"
CREATE OR ALTER PROCEDURE dbo.sp_agregar_paciente
(
	@nombre NVARCHAR(50),
	@apellido NVARCHAR(50),
	@dni NVARCHAR(8),
	@fechaNacimiento DATETIME2,
	@sexo NVARCHAR(20),
	@telefono NVARCHAR(9),
	@correo NVARCHAR(MAX) = NULL,
	@direccion NVARCHAR(MAX),
	@estado BIT = 1
)
AS
BEGIN
	SET NOCOUNT ON;

	/* No permite dos pacientes con el mismo DNI */
	IF EXISTS (SELECT 1 FROM Pacientes WHERE dni = @dni)
		THROW 50002, 'Ya existe un paciente con ese DNI.', 1;

	INSERT INTO Pacientes(
		nombre,
		apellido,
		dni,
		fechaNacimiento,
		sexo,
		telefono,
		correo,
		direccion,
		estado
	)
	VALUES
	(
		@nombre,
		@apellido,
		@dni,
		@fechaNacimiento,
		@sexo,
		@telefono,
		@correo,
		@direccion,
		@estado
	);
END
";

        public const string Listar = @"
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
";
    }
}
