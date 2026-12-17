using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VacunaSalud.Data;
using VacunaSalud.Models;

namespace VacunaSalud.Controllers
{
    public class VacunasController : Controller
    {
        private readonly AppDbContext _context;
        private readonly VacunaRepository _vacunaRepository;

        public VacunasController(AppDbContext context, VacunaRepository vacunaRepository)
        {
            _context = context;
            _vacunaRepository = vacunaRepository;
        }

        // GET: Vacunas
        public async Task<IActionResult> Index(int page = 1, string? buscar = null)
        {
            int pageSize = 5;
            if (page < 1) page = 1;

            var (vacunas, totalRegistros) = await _vacunaRepository.ObtenerVacunasPaginadasSP(page, pageSize, buscar);

            // Si se borró el último registro de la última página, volvemos a la primera
            if (vacunas.Count == 0 && page > 1)
            {
                return RedirectToAction(nameof(Index), new { page = 1, buscar });
            }

            ViewBag.PaginaActual = page;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
            ViewBag.Buscar = buscar;
            return View(vacunas);
        }

        // GET: Vacunas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vacuna = await _context.Vacunas.FirstOrDefaultAsync(v => v.Id == id);
            if (vacuna == null) return NotFound();

            return View(vacuna);
        }

        // GET: Vacunas/Create
        public IActionResult Create()
        {
            return View(new Vacuna());
        }

        // POST: Vacunas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Descripcion,Activo")] Vacuna vacuna)
        {
            if (!ModelState.IsValid) return View(vacuna);

            try
            {
                await _vacunaRepository.AgregarVacunaSP(vacuna);
                TempData["Exito"] = "Vacuna registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex) when (ex.Number == 50001)
            {
                // Error lanzado por el procedimiento: nombre repetido
                ModelState.AddModelError(nameof(Vacuna.Nombre), ex.Message);
                return View(vacuna);
            }
        }

        // GET: Vacunas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var vacuna = await _context.Vacunas.FindAsync(id);
            if (vacuna == null) return NotFound();

            return View(vacuna);
        }

        // POST: Vacunas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,Activo")] Vacuna vacuna)
        {
            if (id != vacuna.Id) return NotFound();

            if (await _context.Vacunas.AnyAsync(v => v.Nombre == vacuna.Nombre && v.Id != vacuna.Id))
            {
                ModelState.AddModelError(nameof(Vacuna.Nombre), "Ya existe una vacuna con ese nombre.");
            }

            if (!ModelState.IsValid) return View(vacuna);

            try
            {
                _context.Update(vacuna);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VacunaExists(vacuna.Id)) return NotFound();
                throw;
            }

            TempData["Exito"] = "Vacuna actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Vacunas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var vacuna = await _context.Vacunas.FirstOrDefaultAsync(v => v.Id == id);
            if (vacuna == null) return NotFound();

            return View(vacuna);
        }

        // POST: Vacunas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vacuna = await _context.Vacunas.FindAsync(id);
            if (vacuna != null)
            {
                try
                {
                    _context.Vacunas.Remove(vacuna);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Vacuna eliminada correctamente.";
                }
                catch (DbUpdateException)
                {
                    // La vacuna ya tiene vacunaciones registradas
                    TempData["Error"] = "No se puede eliminar: la vacuna tiene vacunaciones registradas. Puedes desactivarla en su lugar.";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        private bool VacunaExists(int id)
        {
            return _context.Vacunas.Any(e => e.Id == id);
        }
    }
}
