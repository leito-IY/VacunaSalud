using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VacunaSalud.Data;
using VacunaSalud.Models;

namespace VacunaSalud.Controllers
{
    public class PacientesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PacienteRepository _pacienteRepository;

        public PacientesController(AppDbContext context, PacienteRepository pacienteRepository)
        {
            _context = context;
            _pacienteRepository = pacienteRepository;
        }

        // GET: Pacientes
        public async Task<IActionResult> Index(int page = 1, string? buscar = null)
        {
            int pageSize = 5;
            if (page < 1) page = 1;

            var (pacientes, totalRegistros) = await _pacienteRepository.ObtenerPacientesPaginadosSP(page, pageSize, buscar);

            if (pacientes.Count == 0 && page > 1)
            {
                return RedirectToAction(nameof(Index), new { page = 1, buscar });
            }

            ViewBag.PaginaActual = page;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
            ViewBag.Buscar = buscar;
            return View(pacientes);
        }

        // GET: Pacientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
            if (paciente == null) return NotFound();

            return View(paciente);
        }

        // GET: Pacientes/Create
        public IActionResult Create()
        {
            return View(new Paciente());
        }

        // POST: Pacientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("nombre,apellido,dni,fechaNacimiento,sexo,telefono,correo,direccion,estado")] Paciente paciente)
        {
            if (!ModelState.IsValid) return View(paciente);

            try
            {
                await _pacienteRepository.AgregarPacienteSP(paciente);
                TempData["Exito"] = "Paciente registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex) when (ex.Number == 50002)
            {
                // Error lanzado por el procedimiento: DNI repetido
                ModelState.AddModelError(nameof(Paciente.dni), ex.Message);
                return View(paciente);
            }
        }

        // GET: Pacientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente == null) return NotFound();

            return View(paciente);
        }

        // POST: Pacientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,nombre,apellido,dni,fechaNacimiento,sexo,telefono,correo,direccion,estado")] Paciente paciente)
        {
            if (id != paciente.Id) return NotFound();

            if (await _context.Pacientes.AnyAsync(p => p.dni == paciente.dni && p.Id != paciente.Id))
            {
                ModelState.AddModelError(nameof(Paciente.dni), "Ya existe un paciente con ese DNI.");
            }

            if (!ModelState.IsValid) return View(paciente);

            try
            {
                _context.Update(paciente);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PacienteExists(paciente.Id)) return NotFound();
                throw;
            }

            TempData["Exito"] = "Datos del paciente actualizados correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Pacientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id);
            if (paciente == null) return NotFound();

            return View(paciente);
        }

        // POST: Pacientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente != null)
            {
                try
                {
                    _context.Pacientes.Remove(paciente);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Paciente eliminado correctamente.";
                }
                catch (DbUpdateException)
                {
                    // El paciente ya tiene vacunaciones registradas
                    TempData["Error"] = "No se puede eliminar: el paciente tiene vacunaciones registradas. Puedes desactivarlo en su lugar.";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PacienteExists(int id)
        {
            return _context.Pacientes.Any(e => e.Id == id);
        }
    }
}
