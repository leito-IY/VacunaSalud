using Microsoft.Data.SqlClient;
using VacunaSalud.Models;

namespace VacunaSalud.Data
{
    public class PacienteRepository
    {
        private readonly string _connectionString;

        public PacienteRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection")!;
        }

        // Función para insertar usando procedimiento almacenado
        public async Task AgregarPacienteSP(Paciente paciente)
        {
            var sql = "dbo.sp_agregar_paciente";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", paciente.nombre.Trim());
                cmd.Parameters.AddWithValue("@apellido", paciente.apellido.Trim());
                cmd.Parameters.AddWithValue("@dni", paciente.dni);
                cmd.Parameters.AddWithValue("@fechaNacimiento", paciente.fechaNacimiento);
                cmd.Parameters.AddWithValue("@sexo", paciente.sexo);
                cmd.Parameters.AddWithValue("@telefono", paciente.telefono);
                cmd.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(paciente.correo) ? DBNull.Value : paciente.correo.Trim());
                cmd.Parameters.AddWithValue("@direccion", paciente.direccion.Trim());
                cmd.Parameters.AddWithValue("@estado", paciente.estado);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // Función para listar los pacientes paginados (y filtrados) con procedimiento almacenado
        public async Task<(List<Paciente> pacientes, int totalRegistros)> ObtenerPacientesPaginadosSP(int page, int pageSize, string? buscar = null)
        {
            var lista = new List<Paciente>();
            var sql = "dbo.sp_listar_pacientes_paginados";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);
                cmd.Parameters.AddWithValue("@buscar", buscar ?? "");
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new Paciente
                        {
                            Id = reader.GetInt32(0),
                            nombre = reader.GetString(1),
                            apellido = reader.GetString(2),
                            dni = reader.GetString(3),
                            fechaNacimiento = reader.GetDateTime(4),
                            sexo = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            telefono = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            correo = reader.IsDBNull(7) ? null : reader.GetString(7),
                            direccion = reader.IsDBNull(8) ? "" : reader.GetString(8),
                            estado = reader.GetBoolean(9)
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
