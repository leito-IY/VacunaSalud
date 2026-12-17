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
