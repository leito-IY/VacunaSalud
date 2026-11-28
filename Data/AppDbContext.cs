using VacunaSalud.Models;
using Microsoft.EntityFrameworkCore;

namespace VacunaSalud.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Paciente> Pacientes { get; set; } = default!;
    }
}