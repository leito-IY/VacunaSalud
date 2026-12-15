using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VacunaSalud.Data;
using VacunaSalud.Models;

namespace VacunaSalud.Controllers
{
    public class AplicacionesController : Controller
    {
        private readonly AppDbContext _context;

        public AplicacionesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Aplicaciones
        public async Task<IActionResult> Index()
        {
            var aplicaciones = await _context.AplicacionesVacunas
                .Include(a => a.Paciente)
                .Include(a => a.Vacuna)
                .Include(a => a.Usuario)
                .OrderByDescending(a => a.FechaAplicacion)
                .ThenByDescending(a => a.FechaHoraRegistro)
                .ToListAsync();

            return View(aplicaciones);
        }

        // GET: Aplicaciones/Create
        public async Task<IActionResult> Create()
        {
            await CargarListas();
            return View();
        }

        // POST: Aplicaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("PacienteId,VacunaId,NumeroDosis,FechaAplicacion,FechaProximaDosis,Observaciones,UsuarioId")]
            AplicacionVacuna aplicacion)
        {
            // Evitar registrar aplicaciones con fechas futuras
            if (aplicacion.FechaAplicacion.Date > DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(aplicacion.FechaAplicacion),
                    "La fecha de aplicación no puede ser futura."
                );
            }

            if (ModelState.IsValid)
            {
                bool pacienteExiste = await _context.Pacientes
                    .AnyAsync(p => p.Id == aplicacion.PacienteId);

                bool vacunaExiste = await _context.Vacunas
                    .AnyAsync(v => v.Id == aplicacion.VacunaId && v.Activo);

                bool usuarioExiste = await _context.Usuarios
                    .AnyAsync(u => u.Id == aplicacion.UsuarioId && u.Activo);

                if (!pacienteExiste || !vacunaExiste || !usuarioExiste)
                {
                    ModelState.AddModelError("",
                        "Seleccione un paciente, vacuna y usuario válidos.");
                }
                else
                {
                    // Detectar vacunaciones duplicadas
                    bool duplicado = await _context.AplicacionesVacunas
                        .AnyAsync(a =>
                            a.PacienteId == aplicacion.PacienteId &&
                            a.VacunaId == aplicacion.VacunaId &&
                            a.NumeroDosis == aplicacion.NumeroDosis &&
                            a.FechaAplicacion.Date == aplicacion.FechaAplicacion.Date
                        );

                    if (duplicado)
                    {
                        ModelState.AddModelError("",
                            "Ya existe una vacunación registrada para este paciente, vacuna, dosis y fecha.");
                    }
                    else
                    {
                        // Guardar automáticamente la fecha y hora del registro
                        aplicacion.FechaHoraRegistro = DateTime.Now;

                        _context.AplicacionesVacunas.Add(aplicacion);
                        await _context.SaveChangesAsync();

                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            await CargarListas();
            return View(aplicacion);
        }

        // GET: Aplicaciones/Historial/5
        public async Task<IActionResult> Historial(int? id)
        {
            if (id == null)
                return NotFound();

            var paciente = await _context.Pacientes
                .FirstOrDefaultAsync(p => p.Id == id);

            if (paciente == null)
                return NotFound();

            var historial = await _context.AplicacionesVacunas
                .Include(a => a.Paciente)
                .Include(a => a.Vacuna)
                .Include(a => a.Usuario)
                .Where(a => a.PacienteId == id)
                .OrderByDescending(a => a.FechaAplicacion)
                .ThenByDescending(a => a.FechaHoraRegistro)
                .ToListAsync();

            ViewBag.Paciente = paciente;

            return View(historial);
        }

        // Cargar listas para los formularios
        private async Task CargarListas()
        {
            ViewBag.PacienteId = new SelectList(
                await _context.Pacientes
                    .OrderBy(p => p.apellido)
                    .ThenBy(p => p.nombre)
                    .ToListAsync(),
                "Id",
                "dni");

            ViewBag.VacunaId = new SelectList(
                await _context.Vacunas
                    .Where(v => v.Activo)
                    .OrderBy(v => v.Nombre)
                    .ToListAsync(),
                "Id",
                "Nombre");

            ViewBag.UsuarioId = new SelectList(
                await _context.Usuarios
                    .Where(u => u.Activo)
                    .OrderBy(u => u.NombreCompleto)
                    .ToListAsync(),
                "Id",
                "NombreCompleto");
        }
    }
}
