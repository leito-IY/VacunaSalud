using Microsoft.Data.SqlClient;
using VacunaSalud.Models;

namespace VacunaSalud.Data
{
    public class VacunaRepository
    {
        private readonly string _connectionString;

        public VacunaRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection")!;
        }

        // Función para insertar usando procedimiento almacenado
        public async Task AgregarVacunaSP(Vacuna vacuna)
        {
            var sql = "dbo.sp_agregar_vacuna";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", vacuna.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", (object?)vacuna.Descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Activo", vacuna.Activo);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // Función para listar las vacunas paginadas (y filtradas por nombre) con procedimiento almacenado
        public async Task<(List<Vacuna> vacunas, int totalRegistros)> ObtenerVacunasPaginadasSP(int page, int pageSize, string? nombre = null)
        {
            var lista = new List<Vacuna>();
            var sql = "dbo.sp_listar_vacunas_paginadas";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);
                cmd.Parameters.AddWithValue("@nombre", nombre ?? "");
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Vacuna
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                            Activo = reader.GetBoolean(3)
                        });
                    }
                    await reader.NextResultAsync();
                    int total = 0;
                    if (await reader.ReadAsync())
                    {
                        total = reader.GetInt32(0);
                    }
                    return (lista, total);
                }
            }
        }
    }
}
