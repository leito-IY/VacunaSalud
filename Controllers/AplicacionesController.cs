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
        public async Task<IActionResult> Index(
            string? dni,
            string? paciente,
            int? vacunaId,
            int? usuarioId,
            DateTime? fechaDesde,
            DateTime? fechaHasta)
        {
            var consulta = _context.AplicacionesVacunas
                .Include(a => a.Paciente)
                .Include(a => a.Vacuna)
                .Include(a => a.Usuario)
                .AsQueryable();

            // Filtro por DNI
            if (!string.IsNullOrWhiteSpace(dni))
            {
                consulta = consulta.Where(a =>
                    a.Paciente != null &&
                    a.Paciente.dni.Contains(dni));
            }

            // Filtro por nombre o apellido
            if (!string.IsNullOrWhiteSpace(paciente))
            {
                consulta = consulta.Where(a =>
                    a.Paciente != null &&
                    (a.Paciente.nombre.Contains(paciente) ||
                     a.Paciente.apellido.Contains(paciente)));
            }

            // Filtro por vacuna
            if (vacunaId.HasValue)
            {
                consulta = consulta.Where(a =>
                    a.VacunaId == vacunaId.Value);
            }

            // Filtro por responsable
            if (usuarioId.HasValue)
            {
                consulta = consulta.Where(a =>
                    a.UsuarioId == usuarioId.Value);
            }

            // Filtro por fecha inicial
            if (fechaDesde.HasValue)
            {
                consulta = consulta.Where(a =>
                    a.FechaAplicacion >= fechaDesde.Value.Date);
            }

            // Filtro por fecha final
            if (fechaHasta.HasValue)
            {
                var fechaFinal = fechaHasta.Value.Date.AddDays(1);

                consulta = consulta.Where(a =>
                    a.FechaAplicacion < fechaFinal);
            }

            var aplicaciones = await consulta
                .OrderByDescending(a => a.FechaAplicacion)
                .ThenByDescending(a => a.FechaHoraRegistro)
                .ToListAsync();

            // Conservar los filtros seleccionados
            ViewBag.Dni = dni;
            ViewBag.PacienteFiltro = paciente;
            ViewBag.VacunaId = vacunaId;
            ViewBag.UsuarioId = usuarioId;
            ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
            ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");

            // Cargar opciones de los filtros
            ViewBag.Vacunas = await _context.Vacunas
                .Where(v => v.Activo)
                .OrderBy(v => v.Nombre)
                .ToListAsync();

            ViewBag.Usuarios = await _context.Usuarios
                .Where(u => u.Activo)
                .OrderBy(u => u.NombreCompleto)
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
                    "La fecha de aplicación no puede ser futura.");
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
                    // Ignorar registros anulados al detectar duplicados
                    bool duplicado = await _context.AplicacionesVacunas
                        .AnyAsync(a =>
                            !a.Anulada &&
                            a.PacienteId == aplicacion.PacienteId &&
                            a.VacunaId == aplicacion.VacunaId &&
                            a.NumeroDosis == aplicacion.NumeroDosis &&
                            a.FechaAplicacion.Date == aplicacion.FechaAplicacion.Date);

                    if (duplicado)
                    {
                        ModelState.AddModelError("",
                            "Ya existe una vacunación registrada para este paciente, vacuna, dosis y fecha.");
                    }
                    else
                    {
                        aplicacion.FechaHoraRegistro = DateTime.Now;
                        aplicacion.Anulada = false;

                        _context.AplicacionesVacunas.Add(aplicacion);
                        await _context.SaveChangesAsync();

                        TempData["Mensaje"] =
                            "La vacunación fue registrada correctamente.";

                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            await CargarListas();
            return View(aplicacion);
        }

        // GET: Aplicaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var aplicacion = await _context.AplicacionesVacunas
                .FindAsync(id);

            if (aplicacion == null || aplicacion.Anulada)
                return NotFound();

            await CargarListas();

            return View(aplicacion);
        }

        // POST: Aplicaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,PacienteId,VacunaId,NumeroDosis,FechaAplicacion,FechaProximaDosis,Observaciones,UsuarioId")]
            AplicacionVacuna datos)
        {
            if (id != datos.Id)
                return NotFound();

            var aplicacion = await _context.AplicacionesVacunas
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aplicacion == null || aplicacion.Anulada)
                return NotFound();

            // Validar fecha
            if (datos.FechaAplicacion.Date > DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(datos.FechaAplicacion),
                    "La fecha de aplicación no puede ser futura.");
            }

            if (ModelState.IsValid)
            {
                bool pacienteExiste = await _context.Pacientes
                    .AnyAsync(p => p.Id == datos.PacienteId);

                bool vacunaExiste = await _context.Vacunas
                    .AnyAsync(v => v.Id == datos.VacunaId && v.Activo);

                bool usuarioExiste = await _context.Usuarios
                    .AnyAsync(u => u.Id == datos.UsuarioId && u.Activo);

                if (!pacienteExiste || !vacunaExiste || !usuarioExiste)
                {
                    ModelState.AddModelError("",
                        "Seleccione un paciente, vacuna y usuario válidos.");
                }
                else
                {
                    // Comprobar duplicados excluyendo el registro actual
                    bool duplicado = await _context.AplicacionesVacunas
                        .AnyAsync(a =>
                            !a.Anulada &&
                            a.Id != id &&
                            a.PacienteId == datos.PacienteId &&
                            a.VacunaId == datos.VacunaId &&
                            a.NumeroDosis == datos.NumeroDosis &&
                            a.FechaAplicacion.Date == datos.FechaAplicacion.Date);

                    if (duplicado)
                    {
                        ModelState.AddModelError("",
                            "Ya existe otra vacunación con el mismo paciente, vacuna, dosis y fecha.");
                    }
                    else
                    {
                        // Actualizar únicamente los campos permitidos
                        aplicacion.PacienteId = datos.PacienteId;
                        aplicacion.VacunaId = datos.VacunaId;
                        aplicacion.NumeroDosis = datos.NumeroDosis;
                        aplicacion.FechaAplicacion = datos.FechaAplicacion;
                        aplicacion.FechaProximaDosis = datos.FechaProximaDosis;
                        aplicacion.Observaciones = datos.Observaciones;
                        aplicacion.UsuarioId = datos.UsuarioId;

                        // Conservar la fecha original de registro
                        await _context.SaveChangesAsync();

                        TempData["Mensaje"] =
                            "La vacunación fue actualizada correctamente.";

                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            await CargarListas();
            return View(datos);
        }

        // GET: Aplicaciones/Anular/5
        public async Task<IActionResult> Anular(int? id)
        {
            if (id == null)
                return NotFound();

            var aplicacion = await _context.AplicacionesVacunas
                .Include(a => a.Paciente)
                .Include(a => a.Vacuna)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aplicacion == null || aplicacion.Anulada)
                return NotFound();

            return View(aplicacion);
        }

        // POST: Aplicaciones/Anular/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(
            int id,
            [Bind("MotivoAnulacion")] AplicacionVacuna datos)
        {
            var aplicacion = await _context.AplicacionesVacunas
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aplicacion == null || aplicacion.Anulada)
                return NotFound();

            if (string.IsNullOrWhiteSpace(datos.MotivoAnulacion))
            {
                ModelState.AddModelError(
                    nameof(datos.MotivoAnulacion),
                    "Debe indicar el motivo de anulación.");

                await CargarDatosAnulacion(id);
                return View(aplicacion);
            }

            if (datos.MotivoAnulacion.Length > 250)
            {
                ModelState.AddModelError(
                    nameof(datos.MotivoAnulacion),
                    "El motivo no puede superar los 250 caracteres.");

                await CargarDatosAnulacion(id);
                return View(aplicacion);
            }

            // Anular sin eliminar físicamente el registro
            aplicacion.Anulada = true;
            aplicacion.MotivoAnulacion = datos.MotivoAnulacion.Trim();
            aplicacion.FechaHoraAnulacion = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "La vacunación fue anulada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        // POST: Aplicaciones/Restaurar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restaurar(int id)
        {
            var aplicacion = await _context.AplicacionesVacunas
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aplicacion == null || !aplicacion.Anulada)
                return NotFound();

            // Verificar que no exista otra vacunación activa duplicada
            bool duplicado = await _context.AplicacionesVacunas
                .AnyAsync(a =>
                    !a.Anulada &&
                    a.Id != id &&
                    a.PacienteId == aplicacion.PacienteId &&
                    a.VacunaId == aplicacion.VacunaId &&
                    a.NumeroDosis == aplicacion.NumeroDosis &&
                    a.FechaAplicacion.Date == aplicacion.FechaAplicacion.Date);

            if (duplicado)
            {
                TempData["Error"] =
                    "No se puede restaurar porque ya existe otra vacunación activa con los mismos datos.";

                return RedirectToAction(nameof(Index));
            }

            // Restaurar sin borrar el motivo ni la fecha de anulación
            aplicacion.Anulada = false;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "La vacunación fue restaurada correctamente.";

            return RedirectToAction(nameof(Index));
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

        // Cargar datos para mostrar el formulario de anulación
        private async Task CargarDatosAnulacion(int id)
        {
            var aplicacion = await _context.AplicacionesVacunas
                .Include(a => a.Paciente)
                .Include(a => a.Vacuna)
                .FirstOrDefaultAsync(a => a.Id == id);

            ViewBag.Aplicacion = aplicacion;
        }
    }
}
