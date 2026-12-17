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
