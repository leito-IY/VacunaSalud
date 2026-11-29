using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VacunaSalud.Data;
using VacunaSalud.Models;

namespace VacunaSalud.Controllers
{
    public class ReportesController : Controller
    {
        private readonly AppDbContext _context;

        public ReportesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Reportes?desde=2026-11-01&hasta=2026-11-30&vacunaId=1
        public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta, int? vacunaId)
        {
            // Set<AplicacionVacuna>() funciona sin importar cómo se llame el DbSet
            var aplicaciones = _context.Set<AplicacionVacuna>().AsNoTracking();

            // Filtros opcionales
            var filtradas = aplicaciones;
            if (desde.HasValue)
                filtradas = filtradas.Where(a => a.FechaAplicacion >= desde.Value.Date);
            if (hasta.HasValue)
                filtradas = filtradas.Where(a => a.FechaAplicacion < hasta.Value.Date.AddDays(1));
            if (vacunaId.HasValue)
                filtradas = filtradas.Where(a => a.VacunaId == vacunaId.Value);

            // Resumen: total de vacunaciones y pacientes distintos atendidos
            var total = await filtradas.CountAsync();
            var pacientes = await filtradas.Select(a => a.PacienteId).Distinct().CountAsync();

            // Cantidad por tipo de vacuna
            var porVacuna = await filtradas
                .GroupBy(a => a.Vacuna!.Nombre)
                .Select(g => new ResumenVacuna { Vacuna = g.Key, Cantidad = g.Count() })
                .OrderByDescending(r => r.Cantidad)
                .ToListAsync();

            // Próximas dosis referenciales (de hoy en adelante)
            var hoy = DateTime.Today;
            var proximas = await aplicaciones
                .Include(a => a.Paciente)
                .Include(a => a.Vacuna)
                .Where(a => a.FechaProximaDosis != null && a.FechaProximaDosis >= hoy)
                .OrderBy(a => a.FechaProximaDosis)
                .Take(10)
                .ToListAsync();

            var modelo = new ReporteVacunacionViewModel
            {
                Desde = desde,
                Hasta = hasta,
                VacunaId = vacunaId,
                Vacunas = await _context.Vacunas.AsNoTracking().OrderBy(v => v.Nombre).ToListAsync(),
                TotalAplicaciones = total,
                PacientesAtendidos = pacientes,
                PorVacuna = porVacuna,
                ProximasDosis = proximas
            };

            return View(modelo);
        }
    }
}